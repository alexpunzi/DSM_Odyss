// Código manual (no generado por HARIA): RF-09 "Asignación de alias por usuario".
// Página "Mis contactos": buscar a otro usuario, guardarlo como contacto con un alias
// (Novio, Papá, Abuela, Prima...) y cambiar o quitar ese alias.
// Usa la operación del modelo ClienteService.AgregarContactoAsync (crea o actualiza el alias).
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Web.Utils.Contactos;
using DSM_Odyss.Web.ViewModels;

namespace DSM_Odyss.Web.Controllers;

public partial class ClienteController
{
    private IUnitOfWorkFactory FabricaUnidadDeTrabajo =>
        HttpContext.RequestServices.GetRequiredService<IUnitOfWorkFactory>();

    // GET /Cliente/Contactos?q=ali  → mis contactos + buscador de usuarios
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Contactos(string? q)
    {
        if (this.UsuarioConectadoId() is not int miId) return Challenge();

        var contactos = await AliasContactos.DelUsuarioAsync(FabricaUnidadDeTrabajo, User);
        var model = new ContactosViewModel
        {
            Busqueda = q,
            Contactos = contactos.Values.ToList()
        };

        var texto = q?.Trim();
        if (!string.IsNullOrEmpty(texto) && texto.Length >= 2)
        {
            await using var uow = FabricaUnidadDeTrabajo.Create();
            model.Resultados = (await uow.ClienteRepository.ReadAllAsync())
                .Where(c => c.Id != miId)
                .Where(c => c.User.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                            $"{c.Nombre} {c.Apellidos}".Contains(texto, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.User)
                .Take(10)
                .Select(c => new UsuarioCompartirItem
                {
                    Id = c.Id,
                    Usuario = c.User,
                    NombreCompleto = $"{c.Nombre} {c.Apellidos}".Trim(),
                    FotoPerfil = c.FotoPerfil
                })
                .ToList();
        }

        return View(model);
    }

    // POST: guarda (o cambia) el alias de un contacto
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarContacto(int contactoId, string alias, string? volverA)
    {
        if (this.UsuarioConectadoId() is not int miId) return Challenge();

        try
        {
            await _clienteService.AgregarContactoAsync(miId, contactoId, alias);
            TempData["ContactosMsg"] = "Contacto guardado.";
        }
        catch (ModelException)
        {
            TempData["ContactosError"] = string.IsNullOrWhiteSpace(alias)
                ? "Escribe un alias para guardar el contacto (por ejemplo: Mamá, Novio, Prima...)."
                : "No se ha podido guardar el contacto. Comprueba que no seas tú mismo e inténtalo de nuevo.";
        }

        if (!string.IsNullOrEmpty(volverA) && Url.IsLocalUrl(volverA)) return LocalRedirect(volverA);
        return RedirectToAction(nameof(Contactos));
    }

    // POST: quita a una persona de mis contactos (solo borra el alias, no su cuenta)
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuitarContacto(int relacionId)
    {
        if (this.UsuarioConectadoId() is not int miId) return Challenge();

        await using var uow = FabricaUnidadDeTrabajo.Create();
        var relacion = await uow.ClienteContactoRepository.ReadAsync(relacionId);
        if (relacion is null) return NotFound();
        if (relacion.Propietario.Id != miId) return Forbid();   // solo mis contactos

        await uow.ClienteContactoRepository.DeleteAsync(relacion);
        TempData["ContactosMsg"] = "Contacto eliminado.";
        return RedirectToAction(nameof(Contactos));
    }
}
