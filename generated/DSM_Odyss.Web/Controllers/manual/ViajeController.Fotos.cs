// Código manual (no generado por HARIA): subir las fotos del viaje desde el formulario de crear.
// Crea la carpeta del viaje y guarda en ella cada archivo, igual que la subida desde la galería.
using DSM_Odyss.Application.Services;
using DSM_Odyss.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DSM_Odyss.Web.Controllers;

public partial class ViajeController
{
    private const int MaxFotosAlCrear = 20;
    private const long MaxBytesPorFoto = 25 * 1024 * 1024;

    private static readonly IReadOnlyDictionary<string, TipoMultimedia> ExtensionesFotos =
        new Dictionary<string, TipoMultimedia>(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = TipoMultimedia.foto,
            [".jpeg"] = TipoMultimedia.foto,
            [".png"] = TipoMultimedia.foto,
            [".gif"] = TipoMultimedia.foto,
            [".webp"] = TipoMultimedia.foto,
            [".mp4"] = TipoMultimedia.video,
            [".webm"] = TipoMultimedia.video,
            [".mov"] = TipoMultimedia.video
        };

    // Devuelve el id de la carpeta creada (o null si no se ha subido ningún archivo válido)
    // y la lista de archivos que se han descartado, para avisar al usuario.
    private async Task<(int? CarpetaId, List<string> Descartados)> GuardarFotosDelViajeAsync(
        int viajeId, string tituloViaje, IReadOnlyList<IFormFile> archivos)
    {
        var descartados = new List<string>();
        var validos = new List<(IFormFile Archivo, TipoMultimedia Tipo, string Extension)>();

        foreach (var archivo in archivos)
        {
            var extension = Path.GetExtension(archivo.FileName);
            if (validos.Count >= MaxFotosAlCrear)
                descartados.Add($"{archivo.FileName} (máximo {MaxFotosAlCrear} archivos)");
            else if (archivo.Length == 0 || archivo.Length > MaxBytesPorFoto)
                descartados.Add($"{archivo.FileName} (vacío o de más de 25 MB)");
            else if (!ExtensionesFotos.TryGetValue(extension, out var tipo))
                descartados.Add($"{archivo.FileName} (formato no admitido)");
            else
                validos.Add((archivo, tipo, extension.ToLowerInvariant()));
        }
        if (validos.Count == 0) return (null, descartados);

        var entorno = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
        var carpetaUploads = Path.Combine(entorno.ContentRootPath, "App_Data", "uploads");
        Directory.CreateDirectory(carpetaUploads);

        await using var unitOfWork = _formUnitOfWorkFactory.Create();

        // Carpeta del viaje (crearCarpeta + enlace con el viaje).
        var carpeta = await new CarpetaService(unitOfWork).CrearCarpetaDeViajeAsync($"Fotos de {tituloViaje}", viajeId);
        var multimediaService = new MultimediaService(unitOfWork);

        foreach (var (archivo, tipo, extension) in validos)
        {
            var nombreFichero = $"{Guid.NewGuid():N}{extension}";
            var ruta = Path.Combine(carpetaUploads, nombreFichero);
            try
            {
                await using (var destino = new FileStream(ruta, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    await archivo.CopyToAsync(destino, HttpContext.RequestAborted);
                }

                await unitOfWork.BeginTransactionAsync("MVC.Viaje.Create.Fotos");
                // Operación custom subirContenidoMultimedia: crea el Multimedia y lo añade a la carpeta.
                var media = await multimediaService.SubirContenidoMultimediaAsync(carpeta.Id, tipo, Path.GetFileName(archivo.FileName));
                media.RutaArchivo = nombreFichero;
                media.FechaSubida = DateTime.Today;
                await unitOfWork.MultimediaRepository.SaveAsync(media);
                await unitOfWork.CommitAsync();
            }
            catch (Exception error)
            {
                await unitOfWork.RollbackAsync();
                if (System.IO.File.Exists(ruta)) System.IO.File.Delete(ruta);
                if (error is OperationCanceledException) throw;
                _logger.LogError(error, "No se pudo guardar la foto {Archivo} del viaje {ViajeId}.", archivo.FileName, viajeId);
                descartados.Add($"{archivo.FileName} (no se pudo guardar)");
            }
        }

        return (carpeta.Id, descartados);
    }
}
