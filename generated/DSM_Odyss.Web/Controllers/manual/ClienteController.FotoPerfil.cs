// Código manual (no generado por HARIA): foto de perfil (operación custom cambiarFotoPerfil).
// La imagen se guarda físicamente en App_Data/uploads y en el cliente solo el nombre del archivo.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSM_Odyss.Web.Controllers;

public partial class ClienteController
{
    private const long TamanoMaximoFoto = 5 * 1024 * 1024;   // 5 MB
    private static readonly Dictionary<string, string> TiposFoto = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".webp"] = "image/webp",
        [".gif"] = "image/gif"
    };

    private string CarpetaUploads()
    {
        var entorno = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
        return Path.Combine(entorno.ContentRootPath, "App_Data", "uploads");
    }

    // GET /Cliente/Foto/5 → la imagen de la foto de perfil (la ve cualquiera, como en cualquier red social).
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Foto(int id)
    {
        var cliente = await _clienteService.LeerClienteOIDAsync(id);
        if (string.IsNullOrWhiteSpace(cliente?.FotoPerfil)) return NotFound();

        var nombre = Path.GetFileName(cliente.FotoPerfil);
        var ruta = Path.Combine(CarpetaUploads(), nombre);
        if (!System.IO.File.Exists(ruta)) return NotFound();

        var tipo = TiposFoto.TryGetValue(Path.GetExtension(nombre), out var contentType) ? contentType : "application/octet-stream";
        // Que el navegador compruebe siempre si la foto ha cambiado (si no, responde "sin cambios" y usa la de caché).
        Response.Headers.CacheControl = "no-cache";
        return PhysicalFile(ruta, tipo);
    }

    // GET /Cliente/CambiarFoto → página para subir o quitar la foto de perfil.
    [HttpGet]
    public async Task<IActionResult> CambiarFoto()
    {
        if (!int.TryParse(User.Identity?.Name, out var clienteId)) return Challenge();
        var cliente = await _clienteService.LeerClienteOIDAsync(clienteId);
        if (cliente is null) return NotFound();

        ViewData["ClienteId"] = cliente.Id;
        ViewData["Username"] = cliente.User;
        ViewData["FotoUrl"] = string.IsNullOrWhiteSpace(cliente.FotoPerfil)
            ? null
            : Url.Action(nameof(Foto), new { id = cliente.Id, v = cliente.FotoPerfil });
        return View();
    }

    // POST: sube la imagen y la guarda como foto de perfil.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(TamanoMaximoFoto + 1024 * 1024)]
    public async Task<IActionResult> SubirFotoPerfil(IFormFile? foto)
    {
        if (!int.TryParse(User.Identity?.Name, out var clienteId)) return Challenge();
        var cliente = await _clienteService.LeerClienteOIDAsync(clienteId);
        if (cliente is null) return NotFound();

        var extension = Path.GetExtension(foto?.FileName ?? string.Empty);
        if (foto is null || foto.Length == 0)
        {
            TempData["FotoError"] = "Elige una imagen.";
            return RedirectToAction(nameof(CambiarFoto));
        }
        if (!TiposFoto.ContainsKey(extension) || !foto.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            TempData["FotoError"] = "El archivo debe ser una imagen JPG, PNG, WEBP o GIF.";
            return RedirectToAction(nameof(CambiarFoto));
        }
        if (foto.Length > TamanoMaximoFoto)
        {
            TempData["FotoError"] = "La imagen no puede ocupar más de 5 MB.";
            return RedirectToAction(nameof(CambiarFoto));
        }

        // 1. Guardar el archivo en disco con un nombre único.
        var carpeta = CarpetaUploads();
        Directory.CreateDirectory(carpeta);
        var nombreArchivo = $"perfil-{clienteId}-{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        await using (var destino = System.IO.File.Create(Path.Combine(carpeta, nombreArchivo)))
        {
            await foto.CopyToAsync(destino);
        }

        // 2. Operación custom cambiarFotoPerfil: guarda la ruta en el cliente.
        var fotoAnterior = cliente.FotoPerfil;
        await _clienteService.CambiarFotoPerfilAsync(clienteId, nombreArchivo);

        // 3. Borrar la foto anterior, si la había.
        BorrarFotoAnterior(carpeta, fotoAnterior);

        TempData["FotoOk"] = "Foto de perfil actualizada.";
        return RedirectToAction(nameof(CambiarFoto));
    }

    // POST: quita la foto de perfil (vuelve al icono por defecto).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuitarFotoPerfil()
    {
        if (!int.TryParse(User.Identity?.Name, out var clienteId)) return Challenge();
        var cliente = await _clienteService.LeerClienteOIDAsync(clienteId);
        if (cliente is null) return NotFound();

        var fotoAnterior = cliente.FotoPerfil;
        await _clienteService.CambiarFotoPerfilAsync(clienteId, string.Empty);
        BorrarFotoAnterior(CarpetaUploads(), fotoAnterior);

        TempData["FotoOk"] = "Foto de perfil eliminada.";
        return RedirectToAction(nameof(CambiarFoto));
    }

    // Solo se borran fotos subidas desde esta pantalla (perfil-*), nunca las de los datos de ejemplo.
    private static void BorrarFotoAnterior(string carpeta, string? fotoAnterior)
    {
        if (string.IsNullOrWhiteSpace(fotoAnterior)) return;
        var nombre = Path.GetFileName(fotoAnterior);
        if (!nombre.StartsWith("perfil-", StringComparison.OrdinalIgnoreCase)) return;
        try
        {
            System.IO.File.Delete(Path.Combine(carpeta, nombre));
        }
        catch (IOException)
        {
            // Si no se puede borrar (por ejemplo, está en uso), no pasa nada: la foto nueva ya está guardada.
        }
    }
}
