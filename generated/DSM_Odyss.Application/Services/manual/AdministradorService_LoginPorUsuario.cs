// Código manual (no generado por HARIA): inicio de sesión del administrador con usuario o email,
// igual que el de los clientes (CU-02).
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Application.Services;

public sealed partial class AdministradorService
{
    public static bool EsUsuarioOEmail(Administrador administrador, string identificador)
    {
        var valor = identificador.Trim();
        return string.Equals(administrador.User, valor, StringComparison.OrdinalIgnoreCase)
            || string.Equals(administrador.Email, valor, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Devuelve el administrador si el usuario (o email) y la contraseña son correctos; si no, null.</summary>
    public async Task<Administrador?> AutenticarAsync(string p_user, string p_password)
    {
        if (string.IsNullOrWhiteSpace(p_user) || string.IsNullOrEmpty(p_password))
        {
            return null;
        }

        IReadOnlyList<Administrador> administradores = await _repository.ReadAllAsync();
        Administrador? administrador = administradores.FirstOrDefault(item => EsUsuarioOEmail(item, p_user));
        if (administrador is null || !_passwordHasher.VerifyPassword(administrador.Password, p_password))
        {
            return null;
        }

        return administrador;
    }
}
