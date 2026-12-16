// Código manual (no generado por HARIA): panel de estadísticas del usuario (CU-19, CU-20, M13).
//
// La página de estadísticas resume TODO lo que el usuario ha viajado hasta hoy.
// El Passport Recap resume UN año concreto, que el usuario elige.
// En los dos casos solo cuentan los viajes realizados: los que ya han empezado
// (fecha de inicio igual o anterior a hoy). Los que aún no han empezado son "próximos viajes".
using Microsoft.AspNetCore.Mvc;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Domain.Enums;
using DSM_Odyss.Web.Utils.Geo;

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

        return RedirectToAction(nameof(Index), new { recap = anyoObjetivo });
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

    /// <summary>Un viaje cuenta como realizado si ya ha empezado (incluye los que están en curso).</summary>
    public static bool EsViajeRealizado(Viaje viaje) => viaje.FechaInicio.Date <= DateTime.Today;

    // Métricas de la página: todo lo realizado hasta hoy.
    public sealed record EstadisticasMetricasCalculadas(
        string NombreUsuario,
        List<int> AnyosDisponibles,
        int TotalViajes,
        int ArchivosAlmacenados,
        List<string> TopDestinos,
        double PuntuacionMediaResenas,
        List<string> PaisesVisitados,
        int FotosSubidas,
        string? DestinoEstrella,
        int ProximosViajes,
        int? SiguienteViajeId,
        string? SiguienteViajeTitulo,
        DateTime? SiguienteViajeFecha);

    // Datos del Passport Recap de un año.
    public sealed record PassportRecapCalculado(
        int Anyo,
        int Viajes,
        List<string> Paises,
        int Fotos,
        string? DestinoEstrella);

    private async Task<(Cliente? cliente, Estadisticas? estadisticas, EstadisticasMetricasCalculadas? metricas)>
    ObtenerOCrearEstadisticasClienteActualAsync(int anyo)
    {
        await using var uow = _useCaseUnitOfWorkFactory.Create();

        // Al iniciar sesión, HARIA guarda el Id del cliente en User.Identity.Name.
        if (!int.TryParse(User.Identity?.Name, out int clienteId))
        {
            return (null, null, null);
        }

        var cliente = await uow.ClienteRepository.ReadAsync(clienteId);
        if (cliente is null)
        {
            return (null, null, null);
        }

        // Las estadísticas guardadas son por año: son las del Passport Recap de ese año.
        var estadisticas = cliente.Estadisticas.FirstOrDefault(e => e.Anyo == anyo);
        if (estadisticas is null)
        {
            estadisticas = new Estadisticas
            {
                Anyo = anyo,
                PaisesVisitados = 0,
                FotosSubidas = 0,
                DestinoMasVisitado = null
            };

            await uow.EstadisticasRepository.SaveAsync(estadisticas);
            cliente.Estadisticas.Add(estadisticas);
            await uow.ClienteRepository.SaveAsync(cliente);
            await uow.CommitAsync();
        }

        var viajes = cliente.Viajes?.ToList() ?? new List<Viaje>();
        var realizados = viajes.Where(EsViajeRealizado).ToList();
        var proximos = viajes
            .Where(v => !EsViajeRealizado(v))
            .OrderBy(v => v.FechaInicio)
            .ToList();

        // Años con viajes realizados (y el actual), para elegir el Passport Recap.
        var anyosDisponibles = realizados
            .Select(v => v.FechaInicio.Year)
            .Append(DateTime.Now.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

        var multimedia = realizados
            .SelectMany(v => v.Carpetas?.Multimedia ?? Enumerable.Empty<Multimedia>())
            .ToList();

        var topDestinos = NombresDeDestinos(realizados)
            .GroupBy(nombre => nombre, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Take(3)
            .Select(g => g.Count() == 1 ? g.Key : $"{g.Key} · {g.Count()} visitas")
            .ToList();

        // Valoración media: solo las reseñas RECIBIDAS en mis viajes.
        var puntuaciones = viajes
            .SelectMany(v => v.Resenas ?? Enumerable.Empty<Resena>())
            .Select(r => (double)r.Puntuacion)
            .ToList();

        double puntuacionMedia = puntuaciones.Count > 0
            ? Math.Round(puntuaciones.Average(), 1)
            : 0.0;

        string nombreUsuario = string.IsNullOrWhiteSpace(cliente.User) ? cliente.Email : cliente.User;
        var siguiente = proximos.FirstOrDefault();

        var metricas = new EstadisticasMetricasCalculadas(
            NombreUsuario: nombreUsuario,
            AnyosDisponibles: anyosDisponibles,
            TotalViajes: realizados.Count,
            ArchivosAlmacenados: multimedia.Count,
            TopDestinos: topDestinos,
            PuntuacionMediaResenas: puntuacionMedia,
            PaisesVisitados: PaisesDe(realizados),
            FotosSubidas: multimedia.Count(m => m.Tipo == TipoMultimedia.foto),
            DestinoEstrella: DestinoEstrellaDe(realizados),
            ProximosViajes: proximos.Count,
            SiguienteViajeId: siguiente?.Id,
            SiguienteViajeTitulo: siguiente?.Titulo,
            SiguienteViajeFecha: siguiente?.FechaInicio);

        return (cliente, estadisticas, metricas);
    }

    /// <summary>Passport Recap del año indicado: solo viajes realizados que empezaron ese año.</summary>
    private async Task<PassportRecapCalculado?> CalcularPassportRecapAsync(int anyo)
    {
        if (!int.TryParse(User.Identity?.Name, out int clienteId)) return null;

        await using var uow = _useCaseUnitOfWorkFactory.Create();
        var cliente = await uow.ClienteRepository.ReadAsync(clienteId);
        if (cliente is null) return null;

        var viajesDelAnyo = cliente.Viajes
            .Where(v => EsViajeRealizado(v) && v.FechaInicio.Year == anyo)
            .ToList();

        int fotos = viajesDelAnyo
            .SelectMany(v => v.Carpetas?.Multimedia ?? Enumerable.Empty<Multimedia>())
            .Count(m => m.Tipo == TipoMultimedia.foto);

        return new PassportRecapCalculado(
            Anyo: anyo,
            Viajes: viajesDelAnyo.Count,
            Paises: PaisesDe(viajesDelAnyo),
            Fotos: fotos,
            DestinoEstrella: DestinoEstrellaDe(viajesDelAnyo));
    }

    private static List<string> PaisesDe(IEnumerable<Viaje> viajes) =>
        viajes
            .SelectMany(v => v.ParadasDestino ?? Enumerable.Empty<ParadaDestino>())
            .Where(p => p.Destino != null && !string.IsNullOrWhiteSpace(p.Destino.Pais))
            .Select(p => p.Destino.Pais.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(pais => pais, StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static IEnumerable<string> NombresDeDestinos(IEnumerable<Viaje> viajes) =>
        viajes
            .SelectMany(v => v.ParadasDestino ?? Enumerable.Empty<ParadaDestino>())
            .Where(p => p.Destino != null)
            .Select(p => string.IsNullOrWhiteSpace(p.Destino.Ciudad)
                ? p.Destino.Pais
                : $"{p.Destino.Ciudad} ({p.Destino.Pais})")
            .Where(nombre => !string.IsNullOrWhiteSpace(nombre));

    private static string? DestinoEstrellaDe(IEnumerable<Viaje> viajes) =>
        NombresDeDestinos(viajes)
            .GroupBy(nombre => nombre, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Key)
            .Select(g => g.Key)
            .FirstOrDefault();
}
