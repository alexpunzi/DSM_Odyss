// Código manual (no generado por HARIA): panel de estadísticas del usuario (CU-19, CU-20, M13).
// Antes estaba dentro de EstadisticasController.cs con regiones inventadas, que HARIA no conserva.
using Microsoft.AspNetCore.Mvc;
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Web.Controllers;

public partial class EstadisticasController
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PassportRecap(int anyo)
    {
        int anyoObjetivo = anyo > 0 ? anyo : DateTime.Now.Year;
        var (cliente, estadisticas, metricas) = await ObtenerOCrearEstadisticasClienteActualAsync(anyoObjetivo);

        if (cliente is null || estadisticas is null || metricas is null)
        {
            return RedirectToAction("Login", "Account");
        }

        string resumen = await _estadisticasService.GenerarPassportRecapAsync(estadisticas.Id, anyoObjetivo);
        TempData["PassportRecapMsg"] = resumen;

        return RedirectToAction(nameof(Index), new { anyo = anyoObjetivo });
    }

    [HttpGet]
    public async Task<IActionResult> PaisesColoreados()
    {
        var (cliente, estadisticas, metricas) = await ObtenerOCrearEstadisticasClienteActualAsync(DateTime.Now.Year);
        if (cliente is null || estadisticas is null || metricas is null)
        {
            return Unauthorized();
        }

        var paises = await _estadisticasService.ObtenerPaisesColoreadosAsync(estadisticas.Id);
        if (DSM_Odyss.Web.Utils.ControllerJsonOrViewExtensions.WantsJson(this)) return Ok(paises);
        return View(paises.ToList());
    }

    public sealed record EstadisticasMetricasCalculadas(
        string NombreUsuario,
        List<int> AnyosDisponibles,
        int TotalViajes,
        int ArchivosAlmacenados,
        List<string> TopDestinos,
        double PuntuacionMediaResenas);

    private async Task<(Cliente? cliente, Estadisticas? estadisticas, EstadisticasMetricasCalculadas? metricas)>
    ObtenerOCrearEstadisticasClienteActualAsync(int anyo)
    {
        await using var uow = _useCaseUnitOfWorkFactory.Create();
        var clientes = await uow.ClienteRepository.ReadAllAsync();

        // Al iniciar sesión, HARIA guarda el Id del cliente en User.Identity.Name.
        Cliente? cliente = null;
        if (int.TryParse(User.Identity?.Name, out int clienteId))
        {
            cliente = clientes.FirstOrDefault(c => c.Id == clienteId);
        }

        if (cliente is null)
        {
            return (null, null, null);
        }

        var estadisticas = cliente.Estadisticas.FirstOrDefault(e => e.Anyo == anyo)
                           ?? cliente.Estadisticas.FirstOrDefault();

        if (estadisticas is null)
        {
            estadisticas = new Estadisticas
            {
                Anyo = anyo,
                PaisesVisitados = 0,
                FotosSubidas = 0,
                DestinoMasVisitado = "Sin destinos registrados"
            };

            await uow.EstadisticasRepository.SaveAsync(estadisticas);
            cliente.Estadisticas.Add(estadisticas);
            await uow.ClienteRepository.SaveAsync(cliente);
            await uow.CommitAsync();
        }

        var viajesCliente = cliente.Viajes?.ToList() ?? new List<Viaje>();
        var anyosDisponibles = viajesCliente
            .Select(v => v.FechaInicio.Year)
            .Append(DateTime.Now.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

        var viajesFiltrados = viajesCliente
            .Where(v => v.FechaInicio.Year == anyo)
            .ToList();

        int archivosAlmacenados = viajesFiltrados
            .SelectMany(v => v.Carpetas?.Multimedia ?? Enumerable.Empty<Multimedia>())
            .Count();

        var topDestinos = viajesFiltrados
            .SelectMany(v => v.ParadasDestino ?? Enumerable.Empty<ParadaDestino>())
            .Where(pd => pd.Destino != null)
            .Select(pd => string.IsNullOrWhiteSpace(pd.Destino.Ciudad)
                ? pd.Destino.Pais
                : $"{pd.Destino.Ciudad} ({pd.Destino.Pais})")
            .Where(nombre => !string.IsNullOrWhiteSpace(nombre))
            .GroupBy(nombre => nombre, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Take(3)
            .Select(g => g.Key)
            .ToList();

        // Valoración media: solo las reseñas RECIBIDAS en mis viajes.
        var puntuaciones = viajesFiltrados
            .SelectMany(v => v.Resenas ?? Enumerable.Empty<Resena>())
            .Select(r => (double)r.Puntuacion)
            .ToList();

        double puntuacionMedia = puntuaciones.Count > 0
            ? Math.Round(puntuaciones.Average(), 1)
            : 0.0;

        string nombreUsuario = string.IsNullOrWhiteSpace(cliente.User) ? cliente.Email : cliente.User;

        var metricas = new EstadisticasMetricasCalculadas(
            NombreUsuario: nombreUsuario,
            AnyosDisponibles: anyosDisponibles,
            TotalViajes: viajesFiltrados.Count,
            ArchivosAlmacenados: archivosAlmacenados,
            TopDestinos: topDestinos,
            PuntuacionMediaResenas: puntuacionMedia);

        return (cliente, estadisticas, metricas);
    }
}
