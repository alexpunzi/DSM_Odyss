// Código manual (no generado por HARIA): roles de la aplicación.
// HARIA deja el método parcial AddTrustedClaims para añadir claims con datos del servidor.
// Aquí cada clase de usuario (<User> en el .tdm) recibe su rol: Cliente o Administrador.
// (También están configurados en appsettings.Haria.json → HariaWeb:Authentication:RolesByUserClass;
//  si ya vienen de ahí, no se duplican.)
using System.Security.Claims;

namespace DSM_Odyss.Web.Utils.Security;

public static partial class HariaWebAuthentication
{
    public const string RolCliente = "Cliente";
    public const string RolAdministrador = "Administrador";

    /// <summary>Prefijo del nombre del administrador conectado (User.Identity.Name = "admin:ID").</summary>
    public const string PrefijoAdministrador = "admin:";

    static partial void AddTrustedClaims(List<Claim> claims, string domainClass, object identifier, object? serverEntity)
    {
        string? rol = domainClass switch
        {
            "Cliente" => RolCliente,
            "Administrador" => RolAdministrador,
            _ => null
        };

        if (rol is not null && !claims.Any(c => c.Type == ClaimTypes.Role && c.Value == rol))
        {
            claims.Add(new Claim(ClaimTypes.Role, rol));
        }

        // Toda la parte de clientes usa User.Identity.Name como Id de CLIENTE.
        // El administrador no es un cliente: su nombre lleva un prefijo para que nunca
        // se confunda con el cliente que tenga su mismo Id.
        if (rol == RolAdministrador)
        {
            claims.RemoveAll(c => c.Type == ClaimTypes.Name);
            var id = Convert.ToString(identifier, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
            claims.Add(new Claim(ClaimTypes.Name, PrefijoAdministrador + id));
        }
    }

    /// <summary>Id del administrador conectado, o null si quien está conectado no es administrador.</summary>
    public static int? AdministradorConectadoId(ClaimsPrincipal? usuario)
    {
        var nombre = usuario?.Identity?.Name;
        if (usuario is null || !usuario.IsInRole(RolAdministrador) || nombre is null
            || !nombre.StartsWith(PrefijoAdministrador, StringComparison.Ordinal))
        {
            return null;
        }
        return int.TryParse(nombre[PrefijoAdministrador.Length..], out var id) ? id : null;
    }
}
