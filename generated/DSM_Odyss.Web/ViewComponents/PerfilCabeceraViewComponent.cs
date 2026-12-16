using Microsoft.AspNetCore.Mvc;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Web.ViewModels;

namespace DSM_Odyss.Web.ViewComponents;

// Cabecera común del perfil. Carga sola los datos del usuario conectado,
// así ningún controlador tiene que preocuparse de ella.
public class PerfilCabeceraViewComponent : ViewComponent
{
    private readonly ClienteService _clienteService;

    public PerfilCabeceraViewComponent(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    // clienteId: si se indica y no es el usuario conectado, se muestra la cabecera del perfil de otro usuario.
    public async Task<IViewComponentResult> InvokeAsync(string? pestana = null, bool compacta = false, int? clienteId = null)
    {
        // Al iniciar sesión, HARIA guarda el Id del cliente en User.Identity.Name.
        if (!int.TryParse(User.Identity?.Name, out var id))
            return Content(string.Empty);

        bool esOtro = clienteId is int otroId && otroId != id;
        var cliente = await _clienteService.LeerClienteOIDAsync(esOtro ? clienteId!.Value : id);
        if (cliente is null)
            return Content(string.Empty);

        if (esOtro)
        {
            // Perfil público de otro usuario: solo foto, nombre y viajes públicos.
            return View(new PerfilCabeceraViewModel
            {
                Id = cliente.Id,
                Username = cliente.User,
                TotalViajes = cliente.Viajes.Count(v => v.EsPublico),
                FotoUrl = string.IsNullOrWhiteSpace(cliente.FotoPerfil)
                    ? null
                    : Url.Action("Foto", "Cliente", new { id = cliente.Id, v = cliente.FotoPerfil }),
                EsOtroUsuario = true
            });
        }

        // Recordatorios del usuario que todavía no se han enviado.
        var misPendientes = cliente.Recordatorios.Count(r => !r.Enviado);

        var model = new PerfilCabeceraViewModel
        {
            Id = cliente.Id,
            Username = cliente.User,
            TotalViajes = cliente.Viajes.Count,
            // "v" cambia con cada foto nueva para que el navegador no muestre la antigua de su caché.
            FotoUrl = string.IsNullOrWhiteSpace(cliente.FotoPerfil)
                ? null
                : Url.Action("Foto", "Cliente", new { id = cliente.Id, v = cliente.FotoPerfil }),
            NotificacionesPendientes = misPendientes,
            PestanaActiva = pestana,
            Compacta = compacta
        };

        return View(model);
    }
}