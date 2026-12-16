using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Web.ViewModels;

namespace DSM_Odyss.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly ViajeService _viajeService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public HomeController(ViajeService viajeService, IUnitOfWorkFactory unitOfWorkFactory)
    {
        _viajeService = viajeService;
        _unitOfWorkFactory = unitOfWorkFactory;
    }

    public async Task<IActionResult> Index(string? q)
    {
        // El administrador no es un cliente: su página de inicio es el panel de administración.
        if (User.IsInRole(DSM_Odyss.Web.Utils.Security.HariaWebAuthentication.RolAdministrador))
            return RedirectToAction("Index", "Administracion");

        await using var unitOfWork = _unitOfWorkFactory.Create();

        var viajesPublicos = (await _viajeService.ViajesPublicosAsync()).ToList();

        var clientes = (await unitOfWork.ClienteRepository.ReadAllAsync()).ToList();

        var busqueda = q?.Trim();
        var viajesFiltrados = string.IsNullOrWhiteSpace(busqueda)
            // Sin búsqueda: los 8 más populares (más reseñas y, si empatan, mejor puntuación media).
            ? viajesPublicos
                .OrderByDescending(v => v.Resenas.Count)
                .ThenByDescending(v => v.Resenas.Any() ? v.Resenas.Average(r => r.Puntuacion) : 0)
                .Take(8)
                .ToList()
            // Con búsqueda: todos los viajes que coinciden con el texto.
            : viajesPublicos
                .Where(v => !string.IsNullOrWhiteSpace(v.Titulo) &&
                            v.Titulo.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                .ToList();

        var viajesVm = viajesFiltrados.Select(v => ToTarjetaViaje(v, clientes)).ToList();

        var destinosCatalogo = (await unitOfWork.DestinoRepository.ReadAllAsync()).ToList();
        var paradasDestino = (await unitOfWork.ParadaDestinoRepository.ReadAllAsync()).ToList();
        var viajeIdsPublicos = viajesPublicos.Select(v => v.Id).ToHashSet();

        var conteoPorDestino = paradasDestino
            .Where(p => p.Destino != null && p.Viaje != null && viajeIdsPublicos.Contains(p.Viaje.Id))
            .GroupBy(p => p.Destino.Id)
            .ToDictionary(g => g.Key, g => g.Select(p => p.Viaje!.Id).Distinct().Count());

        var topDestinosVm = destinosCatalogo
            .Where(d => conteoPorDestino.ContainsKey(d.Id))
            .Select(d =>
            {
                conteoPorDestino.TryGetValue(d.Id, out var numViajes);
                var nombreDestino = !string.IsNullOrWhiteSpace(d.Ciudad) && !string.IsNullOrWhiteSpace(d.Pais)
                    ? $"{d.Ciudad}, {d.Pais}"
                    : (!string.IsNullOrWhiteSpace(d.Ciudad) ? d.Ciudad : (d.Pais ?? "Destino"));

                return new DestinoPopularItemViewModel
                {
                    Id = d.Id,
                    Nombre = nombreDestino,
                    Detalles = !string.IsNullOrWhiteSpace(d.Pais) ? $"Destino en {d.Pais}" : "Lugar del catálogo",
                    TotalViajeros = numViajes
                };
            })
            .OrderByDescending(x => x.TotalViajeros)
            .ThenBy(x => x.Nombre)
            .Take(10)
            .ToList();

        ViewData["BusquedaViajes"] = busqueda;
        var model = new HomeIndexViewModel
        {
            Busqueda = busqueda,
            ViajesPopulares = viajesVm,
            TopDestinosPopulares = topDestinosVm
        };

        return View(model);
    }

    // GET /Home/Destino/5 → viajes públicos que pasan por ese destino (flecha del "Top 10 destinos").
    public async Task<IActionResult> Destino(int id)
    {
        await using var unitOfWork = _unitOfWorkFactory.Create();
        var destino = await unitOfWork.DestinoRepository.ReadAsync(id);
        if (destino is null) return NotFound();

        // Viajes que tienen alguna parada en este destino.
        var viajeIds = (await unitOfWork.ParadaDestinoRepository.ReadAllAsync())
            .Where(p => p.Destino?.Id == id && p.Viaje != null)
            .Select(p => p.Viaje!.Id)
            .ToHashSet();

        // De ellos, solo los públicos, ordenados como en la Home (más reseñas y mejor puntuación primero).
        var viajes = (await _viajeService.ViajesPublicosAsync())
            .Where(v => viajeIds.Contains(v.Id))
            .OrderByDescending(v => v.Resenas.Count)
            .ThenByDescending(v => v.Resenas.Any() ? v.Resenas.Average(r => r.Puntuacion) : 0)
            .ToList();

        var clientes = (await unitOfWork.ClienteRepository.ReadAllAsync()).ToList();
        var model = new DestinoViajesViewModel
        {
            Ciudad = destino.Ciudad,
            Pais = destino.Pais,
            Viajes = viajes.Select(v => ToTarjetaViaje(v, clientes)).ToList()
        };
        return View(model);
    }

    // Tarjeta de viaje de la Home y de la página de un destino: portada, título y autor con su foto.
    private static ViajePopularItemViewModel ToTarjetaViaje(DSM_Odyss.Domain.Entities.Viaje v, List<DSM_Odyss.Domain.Entities.Cliente> clientes)
    {
        var cliente = clientes.FirstOrDefault(c => c.Viajes.Any(viaje => viaje.Id == v.Id));
        var autorNombre = cliente is null
            ? string.Empty
            : $"{cliente.Nombre} {cliente.Apellidos}".Trim();

        return new ViajePopularItemViewModel
        {
            Id = v.Id,
            Titulo = v.Titulo ?? string.Empty,
            AutorNombre = string.IsNullOrWhiteSpace(autorNombre) ? "Viajero" : autorNombre,
            AutorId = cliente?.Id ?? 0,
            AutorFoto = cliente?.FotoPerfil,
            ImagenUrl = v.Collages?.UrlImagen
        };
    }

    public IActionResult Privacy() => View();

    // Página con enlaces a todas las consultas (operaciones readFilter) de la aplicación.
    [Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult Consultas() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}