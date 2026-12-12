// Código manual (no generado por HARIA): borrar un archivo de la galería de una carpeta.
// Estaba en CarpetaController.cs fuera de las regiones protegidas; aquí no se pierde al regenerar.
using DSM_Odyss.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DSM_Odyss.Web.Controllers;

public partial class CarpetaController
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarArchivo(int carpetaId, int archivoId)
    {
        if (!TryGetCurrentClientId(out var clientId)) return Challenge();

        await using var unitOfWork = _unitOfWorkFactory.Create();
        var context = await LoadCarpetaContextAsync(unitOfWork, carpetaId);
        if (context is null) return NotFound();
        if (!CanEdit(context, clientId)) return Forbid();

        var archivo = context.Carpeta.Multimedia.FirstOrDefault(m => m.Id == archivoId);
        if (archivo is null)
        {
            TempData["CarpetaError"] = "No se ha encontrado el archivo en esta carpeta.";
            return RedirectToAction(nameof(Details), new { id = carpetaId });
        }

        var rutaArchivo = archivo.RutaArchivo;
        var eraFoto = archivo.Tipo == TipoMultimedia.foto;

        await unitOfWork.BeginTransactionAsync("MVC.Carpeta.EliminarArchivo");
        try
        {
            context.Carpeta.Multimedia.Remove(archivo);
            await unitOfWork.MultimediaRepository.DeleteAsync(archivo);
            await unitOfWork.CarpetaRepository.SaveAsync(context.Carpeta);
            await unitOfWork.CommitAsync();
        }
        catch
        {
            await unitOfWork.RollbackAsync();
            throw;
        }

        if (!string.IsNullOrWhiteSpace(rutaArchivo))
        {
            TryDeleteUploadedFile(rutaArchivo);
        }

        // Si se borró una foto y aún quedan fotos, marcamos para regenerar el collage
        if (eraFoto && context.Carpeta.Multimedia.Any(m => m.Tipo == TipoMultimedia.foto))
        {
            TempData["GenerarCollage"] = true;
        }

        TempData["CarpetaMensaje"] = "El recuerdo se ha eliminado correctamente.";
        return RedirectToAction(nameof(Details), new { id = carpetaId });
    }
}
