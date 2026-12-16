// Código manual (no generado por HARIA): RF-09 "Asignación de alias por usuario".
// Lee los contactos del usuario conectado (tabla ClienteContacto) con el alias que les ha puesto
// (por ejemplo "Mamá", "Novio", "Prima Lucía"). Lo usan la página Mis contactos y las pantallas
// de compartir viaje y compartir carpeta, para enseñar el alias junto al @usuario.
using System.Security.Claims;
using DSM_Odyss.Application.Abstractions;

namespace DSM_Odyss.Web.Utils.Contactos;

/// <summary>Un contacto con el alias que le ha puesto el usuario conectado.</summary>
public sealed record ContactoAlias(int RelacionId, int ContactoId, string Usuario, string NombreCompleto, string? FotoPerfil, string Alias);

public static class AliasContactos
{
    /// <summary>Contactos del usuario conectado, ordenados por alias. Clave del diccionario: Id del contacto.</summary>
    public static async Task<Dictionary<int, ContactoAlias>> DelUsuarioAsync(IUnitOfWorkFactory factory, ClaimsPrincipal user)
    {
        // HARIA guarda el Id del cliente conectado en User.Identity.Name
        if (!int.TryParse(user.Identity?.Name, out var miId)) return new();

        await using var uow = factory.Create();
        var relaciones = await uow.ClienteContactoRepository.ReadAllAsync();

        return relaciones
            .Where(r => r.Propietario.Id == miId)
            .Select(r => new ContactoAlias(
                r.Id,
                r.Contacto.Id,
                r.Contacto.User,
                $"{r.Contacto.Nombre} {r.Contacto.Apellidos}".Trim(),
                r.Contacto.FotoPerfil,
                r.Alias))
            .OrderBy(c => c.Alias, StringComparer.CurrentCultureIgnoreCase)
            .ToDictionary(c => c.ContactoId);
    }
}
