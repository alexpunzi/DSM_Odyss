// Código manual (no generado por HARIA): panel del rol Administrador.
// Solo entra quien tiene el rol "Administrador" (clase Administrador <User> del .tdm).
// Funciones:
//   - Panel: estadísticas globales de la aplicación.
//   - Reseñas: ver todas y borrar las ofensivas.
//   - Usuarios: ver los clientes y borrar cuentas.
//   - Destinos: gestionar el catálogo (crear, corregir y borrar los que no usa ningún viaje).
//   - Viajes públicos: ocultarlos (pasarlos a privados) o borrarlos.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Domain.Enums;
using DSM_Odyss.Web.Utils.Security;
using DSM_Odyss.Web.ViewModels;

namespace DSM_Odyss.Web.Controllers;

// Solo para el rol Administrador. Es como [Authorize(Roles = "Administrador")], pero sin sesión
// lleva al inicio de sesión de administración (no al de clientes) y con sesión de cliente da 403.
[AccesoAdministrador]
public sealed class AdministracionController : Controller
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly AdministradorService _administradorService;
    private readonly ClienteService _clienteService;
    private readonly ViajeService _viajeService;
    private readonly ResenaService _resenaService;
    private readonly DestinoService _destinoService;
    private readonly ILogger<AdministracionController> _logger;

    public AdministracionController(
        IUnitOfWorkFactory unitOfWorkFactory,
        AdministradorService administradorService,
        ClienteService clienteService,
        ViajeService viajeService,
        ResenaService resenaService,
        DestinoService destinoService,
        ILogger<AdministracionController>? logger = null)
    {
        _unitOfWorkFactory = unitOfWorkFactory;
        _administradorService = administradorService;
        _clienteService = clienteService;
        _viajeService = viajeService;
        _resenaService = resenaService;
        _destinoService = destinoService;
        _logger = logger ?? global::Microsoft.Extensions.Logging.Abstractions.NullLogger<AdministracionController>.Instance;
    }

    // ===================== Inicio de sesión del administrador =====================

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.IsInRole(HariaWebAuthentication.RolAdministrador)) return RedirectToAction(nameof(Index));
        return View(new LoginViewModel { UserClass = "Administrador", ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        model.UserClass = "Administrador";
        if (!ModelState.IsValid) return View(model);

        var administrador = await _administradorService.AutenticarAsync(model.User, model.Password);
        if (administrador is null)
        {
            ModelState.AddModelError(string.Empty, "Credenciales de administrador incorrectas.");
            return View(model);
        }

        // Si había un cliente conectado, se cierra su sesión antes de entrar como administrador.
        await Microsoft.AspNetCore.Authentication.AuthenticationHttpContextExtensions.SignOutAsync(
            HttpContext, Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.ClearClasses();

        await HariaWebAuthentication.SignInAsync(HttpContext, "Administrador", administrador.Id, administrador);

        return Url.IsLocalUrl(model.ReturnUrl)
            ? LocalRedirect(model.ReturnUrl!)
            : RedirectToAction(nameof(Index));
    }

    // Cerrar sesión del administrador: vuelve a su propio inicio de sesión (no al de clientes).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await Microsoft.AspNetCore.Authentication.AuthenticationHttpContextExtensions.SignOutAsync(
            HttpContext, Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.ClearClasses();
        return RedirectToAction(nameof(Login));
    }

    // ===================== Panel: estadísticas globales =====================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await using var uow = _unitOfWorkFactory.Create();
        var datos = await CargarDatosAsync(uow);

        var resenas = datos.Resenas;
        var vm = new AdminPanelViewModel
        {
            NombreAdministrador = await NombreAdministradorAsync(uow),
            TotalClientes = datos.Clientes.Count,
            TotalViajes = datos.Viajes.Count,
            ViajesPublicos = datos.Viajes.Count(v => v.EsPublico),
            TotalResenas = resenas.Count,
            PuntuacionMedia = resenas.Count > 0 ? Math.Round(resenas.Average(r => r.Resena.Puntuacion), 1) : 0,
            ResenasNegativas = resenas.Count(r => r.Resena.Puntuacion <= 2),
            TotalDestinos = (await uow.DestinoRepository.ReadAllAsync()).Count,
            ViajesPorTipo = datos.Viajes
                .GroupBy(v => v.TipoViaje)
                .OrderByDescending(g => g.Count())
                .Select(g => new ConteoViewModel(NombreTipo(g.Key), g.Count()))
                .ToList(),
            ViajesPorEstado = datos.Viajes
                .GroupBy(v => v.Estado)
                .OrderBy(g => g.Key)
                .Select(g => new ConteoViewModel(NombreEstado(g.Key), g.Count()))
                .ToList(),
            // Países de viajes ya realizados (fecha de inicio igual o anterior a hoy), contando viajes.
            PaisesMasVisitados = datos.Viajes
                .Where(v => v.FechaInicio.Date <= DateTime.Today)
                .SelectMany(v => v.ParadasDestino
                    .Where(p => p.Destino != null && !string.IsNullOrWhiteSpace(p.Destino.Pais))
                    .Select(p => p.Destino.Pais.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase))
                .GroupBy(pais => pais, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Take(5)
                .Select(g => new ConteoViewModel(g.Key, g.Count()))
                .ToList(),
            UsuariosMasViajeros = datos.Clientes
                .Select(c => new ConteoViewModel("@" + c.User, c.Viajes.Count))
                .OrderByDescending(c => c.Total)
                .ThenBy(c => c.Nombre)
                .Take(5)
                .ToList(),
            UltimasResenasNegativas = resenas
                .Where(r => r.Resena.Puntuacion <= 2)
                .OrderByDescending(r => r.Resena.Fecha)
                .Take(5)
                .Select(ToResenaItem)
                .ToList()
        };
        vm.PaisesDistintos = datos.Viajes
            .SelectMany(v => v.ParadasDestino)
            .Where(p => p.Destino != null && !string.IsNullOrWhiteSpace(p.Destino.Pais))
            .Select(p => p.Destino.Pais.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        return View(vm);
    }

    // ===================== Reseñas =====================

    [HttpGet]
    public async Task<IActionResult> Resenas(int? max, string? q)
    {
        await using var uow = _unitOfWorkFactory.Create();
        var datos = await CargarDatosAsync(uow);

        var items = datos.Resenas.Select(ToResenaItem).ToList();
        var total = items.Count;
        if (max is >= 1 and <= 5) items = items.Where(r => r.Puntuacion <= max).ToList();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var texto = q.Trim();
            items = items.Where(r =>
                    r.Comentario.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    r.Autor.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    r.Viaje.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(new AdminResenasViewModel
        {
            Resenas = items.OrderBy(r => r.Puntuacion).ThenByDescending(r => r.Fecha).ToList(),
            PuntuacionMaxima = max,
            Busqueda = q,
            Total = total
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarResena(int id, int? max, string? q)
    {
        try
        {
            await _resenaService.BorrarResenaAsync(id);
            TempData["Toast"] = "Reseña eliminada.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo borrar la reseña {Id}.", id);
            TempData["AdminError"] = "No se ha podido eliminar la reseña.";
        }
        return RedirectToAction(nameof(Resenas), new { max, q });
    }

    // ===================== Usuarios =====================

    [HttpGet]
    public async Task<IActionResult> Usuarios(string? q)
    {
        await using var uow = _unitOfWorkFactory.Create();
        var clientes = await uow.ClienteRepository.ReadAllAsync();

        var items = clientes
            .Select(c => new AdminUsuarioItemViewModel
            {
                Id = c.Id,
                User = c.User,
                NombreCompleto = $"{c.Nombre} {c.Apellidos}".Trim(),
                Email = c.Email,
                Viajes = c.Viajes.Count,
                ViajesPublicos = c.Viajes.Count(v => v.EsPublico),
                Resenas = c.Resenas.Count
            })
            .ToList();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var texto = q.Trim();
            items = items.Where(u =>
                    u.User.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    u.NombreCompleto.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(new AdminUsuariosViewModel
        {
            Usuarios = items.OrderBy(u => u.User, StringComparer.OrdinalIgnoreCase).ToList(),
            Busqueda = q
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarUsuario(int id)
    {
        // Se borra la cuenta con todos sus datos, igual que cuando el usuario borra su propia cuenta.
        await using var uow = _unitOfWorkFactory.Create();
        var cliente = await uow.ClienteRepository.ReadAsync(id);
        if (cliente is null) return NotFound();
        await uow.BeginTransactionAsync("Admin.BorrarUsuario");
        try
        {
            await BorradoCompleto.BorrarCuentaAsync(uow, cliente);
            await uow.CommitAsync();
            TempData["Toast"] = "Cuenta de usuario eliminada.";
        }
        catch (Exception ex)
        {
            await uow.RollbackAsync();
            _logger.LogError(ex, "No se pudo borrar el cliente {Id}.", id);
            TempData["AdminError"] = "No se ha podido eliminar la cuenta.";
        }
        return RedirectToAction(nameof(Usuarios));
    }

    // ===================== Destinos (catálogo) =====================

    [HttpGet]
    public async Task<IActionResult> Destinos(string? q)
    {
        await using var uow = _unitOfWorkFactory.Create();
        var usos = await UsosDeDestinosAsync(uow);
        var destinos = await uow.DestinoRepository.ReadAllAsync();

        var items = destinos
            .Select(d => new AdminDestinoItemViewModel
            {
                Id = d.Id,
                Pais = d.Pais,
                Ciudad = d.Ciudad,
                Usos = usos.TryGetValue(d.Id, out var n) ? n : 0
            })
            .ToList();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var texto = q.Trim();
            items = items.Where(d =>
                    d.Pais.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    (d.Ciudad ?? string.Empty).Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(new AdminDestinosViewModel
        {
            Destinos = items
                .OrderBy(d => d.Pais, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(d => d.Ciudad, StringComparer.CurrentCultureIgnoreCase)
                .ToList(),
            Busqueda = q
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearDestino(string pais, string? ciudad)
    {
        if (string.IsNullOrWhiteSpace(pais))
        {
            TempData["AdminError"] = "El país es obligatorio.";
            return RedirectToAction(nameof(Destinos));
        }

        await using var uow = _unitOfWorkFactory.Create();
        var existe = (await uow.DestinoRepository.ReadAllAsync()).Any(d =>
            string.Equals(d.Pais.Trim(), pais.Trim(), StringComparison.OrdinalIgnoreCase) &&
            string.Equals((d.Ciudad ?? string.Empty).Trim(), (ciudad ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase));
        if (existe)
        {
            TempData["AdminError"] = "Ese destino ya está en el catálogo.";
            return RedirectToAction(nameof(Destinos));
        }

        // crearDestino solo recibe el país: la ciudad se guarda después.
        var destino = await _destinoService.CrearDestinoAsync(pais.Trim());
        destino.Ciudad = string.IsNullOrWhiteSpace(ciudad) ? null : ciudad.Trim();
        await _destinoService.ModifierDestinoDefaultAsync(destino);

        TempData["Toast"] = "Destino añadido al catálogo.";
        return RedirectToAction(nameof(Destinos));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ModificarDestino(int id, string pais, string? ciudad)
    {
        if (string.IsNullOrWhiteSpace(pais))
        {
            TempData["AdminError"] = "El país es obligatorio.";
            return RedirectToAction(nameof(Destinos));
        }

        var destino = await _destinoService.LeerDestinoOIDAsync(id);
        if (destino is null) return NotFound();

        destino.Pais = pais.Trim();
        destino.Ciudad = string.IsNullOrWhiteSpace(ciudad) ? null : ciudad.Trim();
        await _destinoService.ModifierDestinoDefaultAsync(destino);

        TempData["Toast"] = "Destino corregido.";
        return RedirectToAction(nameof(Destinos));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarDestino(int id)
    {
        await using (var uow = _unitOfWorkFactory.Create())
        {
            var usos = await UsosDeDestinosAsync(uow);
            if (usos.TryGetValue(id, out var n) && n > 0)
            {
                TempData["AdminError"] = "No se puede borrar: hay viajes que usan este destino.";
                return RedirectToAction(nameof(Destinos));
            }
        }

        try
        {
            await _destinoService.BorrarDestinoAsync(id);
            TempData["Toast"] = "Destino eliminado del catálogo.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo borrar el destino {Id}.", id);
            TempData["AdminError"] = "No se ha podido eliminar el destino.";
        }
        return RedirectToAction(nameof(Destinos));
    }

    // ===================== Viajes públicos =====================

    [HttpGet]
    public async Task<IActionResult> Viajes(string? q)
    {
        await using var uow = _unitOfWorkFactory.Create();
        var datos = await CargarDatosAsync(uow);

        var items = datos.Viajes
            .Where(v => v.EsPublico)
            .Select(v => new AdminViajeItemViewModel
            {
                Id = v.Id,
                Titulo = v.Titulo,
                Autor = datos.AutorDe.TryGetValue(v.Id, out var autor) ? "@" + autor.User : "(desconocido)",
                FechaInicio = v.FechaInicio,
                FechaFin = v.FechaFin,
                Tipo = NombreTipo(v.TipoViaje),
                Estado = NombreEstado(v.Estado),
                Destinos = string.Join(", ", v.ParadasDestino
                    .OrderBy(p => p.Orden)
                    .Where(p => p.Destino != null)
                    .Select(p => string.IsNullOrWhiteSpace(p.Destino.Ciudad) ? p.Destino.Pais : p.Destino.Ciudad!)),
                Resenas = v.Resenas.Count,
                PuntuacionMedia = v.Resenas.Count > 0 ? Math.Round(v.Resenas.Average(r => r.Puntuacion), 1) : null
            })
            .ToList();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var texto = q.Trim();
            items = items.Where(v =>
                    v.Titulo.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    v.Autor.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    v.Destinos.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return View(new AdminViajesViewModel
        {
            Viajes = items.OrderByDescending(v => v.FechaInicio).ToList(),
            Busqueda = q
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OcultarViaje(int id, string? q)
    {
        var viaje = await _viajeService.LeerViajeOIDAsync(id);
        if (viaje is null) return NotFound();

        viaje.EsPublico = false;
        await _viajeService.ModifierViajeDefaultAsync(viaje);

        TempData["Toast"] = $"«{viaje.Titulo}» ya no es público.";
        return RedirectToAction(nameof(Viajes), new { q });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarViaje(int id, string? q)
    {
        // Se borra con todo lo que depende de él (actividades, reseñas, carpeta...).
        await using var uow = _unitOfWorkFactory.Create();
        var viaje = await uow.ViajeRepository.ReadAsync(id);
        if (viaje is null) return NotFound();
        var autor = (await uow.ClienteRepository.ReadAllAsync()).FirstOrDefault(c => c.Viajes.Any(v => v.Id == id));
        await uow.BeginTransactionAsync("Admin.BorrarViaje");
        try
        {
            await BorradoCompleto.BorrarViajeAsync(uow, viaje, autor);
            await uow.CommitAsync();
            TempData["Toast"] = "Viaje eliminado.";
        }
        catch (Exception ex)
        {
            await uow.RollbackAsync();
            _logger.LogError(ex, "No se pudo borrar el viaje {Id}.", id);
            TempData["AdminError"] = "No se ha podido eliminar el viaje.";
        }
        return RedirectToAction(nameof(Viajes), new { q });
    }

    // ===================== Utilidades =====================

    private sealed record ResenaConContexto(Resena Resena, Cliente? Autor, Viaje? Viaje);

    private sealed record DatosGlobales(
        IReadOnlyList<Cliente> Clientes,
        List<Viaje> Viajes,
        Dictionary<int, Cliente> AutorDe,
        List<ResenaConContexto> Resenas);

    // Resena no sabe de qué viaje ni de qué autor es: se averigua recorriendo clientes y viajes.
    private static async Task<DatosGlobales> CargarDatosAsync(IUnitOfWork uow)
    {
        var clientes = await uow.ClienteRepository.ReadAllAsync();
        var viajes = (await uow.ViajeRepository.ReadAllAsync()).ToList();

        var autorDe = new Dictionary<int, Cliente>();
        foreach (var cliente in clientes)
            foreach (var viaje in cliente.Viajes)
                autorDe[viaje.Id] = cliente;

        var autorDeResena = new Dictionary<int, Cliente>();
        foreach (var cliente in clientes)
            foreach (var resena in cliente.Resenas)
                autorDeResena[resena.Id] = cliente;

        var resenas = new List<ResenaConContexto>();
        foreach (var viaje in viajes)
            foreach (var resena in viaje.Resenas)
                resenas.Add(new ResenaConContexto(resena, autorDeResena.GetValueOrDefault(resena.Id), viaje));

        return new DatosGlobales(clientes, viajes, autorDe, resenas);
    }

    private static AdminResenaItemViewModel ToResenaItem(ResenaConContexto r) => new()
    {
        Id = r.Resena.Id,
        Puntuacion = r.Resena.Puntuacion,
        Comentario = r.Resena.Comentario,
        Fecha = r.Resena.Fecha,
        Autor = r.Autor is null ? "(desconocido)" : "@" + r.Autor.User,
        ViajeId = r.Viaje?.Id,
        Viaje = r.Viaje?.Titulo ?? "(desconocido)"
    };

    // Cuántas paradas de viaje usan cada destino del catálogo.
    private static async Task<Dictionary<int, int>> UsosDeDestinosAsync(IUnitOfWork uow) =>
        (await uow.ParadaDestinoRepository.ReadAllAsync())
            .Where(p => p.Destino != null)
            .GroupBy(p => p.Destino.Id)
            .ToDictionary(g => g.Key, g => g.Count());

    private async Task<string> NombreAdministradorAsync(IUnitOfWork uow)
    {
        var id = HariaWebAuthentication.AdministradorConectadoId(User);
        var admin = id is null ? null : await uow.AdministradorRepository.ReadAsync(id.Value);
        return admin?.Nombre ?? "Administrador";
    }

    public static string NombreTipo(TipoViaje tipo) => tipo switch
    {
        TipoViaje.ocio => "Ocio",
        TipoViaje.trabajo => "Trabajo",
        TipoViaje.familiar => "Familiar",
        _ => "Otro"
    };

    public static string NombreEstado(EstadoViaje estado) => estado switch
    {
        EstadoViaje.planificado => "Planificado",
        EstadoViaje.enCurso => "En curso",
        _ => "Finalizado"
    };
}

/// <summary>Filtro de autorización del panel de administración (ver comentario del controlador).</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AccesoAdministradorAttribute : Attribute, Microsoft.AspNetCore.Mvc.Filters.IAuthorizationFilter
{
    public void OnAuthorization(Microsoft.AspNetCore.Mvc.Filters.AuthorizationFilterContext context)
    {
        // Las acciones con [AllowAnonymous] (el Login) quedan abiertas.
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any()) return;

        var usuario = context.HttpContext.User;
        if (usuario.IsInRole(HariaWebAuthentication.RolAdministrador)) return;

        if (usuario.Identity?.IsAuthenticated != true)
        {
            var volver = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
            context.Result = new RedirectToActionResult("Login", "Administracion", new { returnUrl = volver.ToString() });
        }
        else
        {
            context.Result = new ForbidResult();
        }
    }
}
