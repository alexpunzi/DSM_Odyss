// Código manual (no generado por HARIA): destinos y actividades del viaje
// para la vista de detalle y el formulario de edición.
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Web.ViewModels;

namespace DSM_Odyss.Web.Controllers;

public partial class ViajeController
{
    // El ViajeAssembler no copia destinos ni actividades: lo hacemos aquí.
    private static void CargarDestinosYActividades(Viaje entity, ViajeViewModel model)
    {
        var paradas = entity.ParadasDestino.OrderBy(p => p.Orden).ToList();

        model.Destinos = paradas
            .Select(p => new DestinoParadaItemViewModel
            {
                DestinoId = p.Destino?.Id,
                Ciudad = p.Destino?.Ciudad,
                Pais = p.Destino?.Pais,
                Orden = p.Orden,
                FechaLlegada = p.FechaLlegada,
                FechaSalida = p.FechaSalida
            })
            .ToList();

        int? IndiceDestino(ParadaActividad actividad)
        {
            if (actividad.ParadaDestino is null) return null;
            var indice = paradas.FindIndex(p => p.Id == actividad.ParadaDestino.Id);
            return indice >= 0 ? indice : null;
        }

        model.Paradas = entity.Paradas
            .OrderBy(a => a.Dia)
            .ThenBy(a => a.Horario)
            .Select(a => new ParadaItemViewModel
            {
                Id = a.Id,
                Nombre = a.Nombre,
                Dia = a.Dia,
                // Si la hora es 00:00 es que no se indicó horario.
                Horario = a.Horario.TimeOfDay == TimeSpan.Zero ? null : a.Horario.ToString("HH:mm"),
                Detalles = a.Detalles,
                Completada = a.Completada,
                DestinoIndex = IndiceDestino(a)
            })
            .ToList();
    }

    // El formulario necesita al menos una tarjeta de destino y una de actividad para pintarse bien.
    private static void AsegurarFilasMinimas(ViajeViewModel model)
    {
        if (!model.Destinos.Any())
            model.Destinos.Add(new DestinoParadaItemViewModel { Orden = 1, FechaLlegada = model.FechaInicio, FechaSalida = model.FechaFin });
        if (!model.Paradas.Any())
            model.Paradas.Add(new ParadaItemViewModel { Dia = 1 });
    }

    // Al editar: guarda los destinos y actividades del formulario.
    // - Destinos: se reutilizan las paradas que ya había (en orden) y se crean o borran las que sobren.
    // - Actividades: las que ya existían (mismo Id) se actualizan, conservando si estaban completadas,
    //   su ubicación y sus recordatorios (CU-11); las nuevas se crean y las quitadas se borran.
    // Se llama dentro de la transacción de Edit.
    private static async Task ReemplazarDestinosYActividadesAsync(IUnitOfWork unitOfWork, Viaje entity, ViajeViewModel model)
    {
        var destinoService = new DestinoService(unitOfWork);
        var paradaDestinoService = new ParadaDestinoService(unitOfWork);
        var paradaActividadService = new ParadaActividadService(unitOfWork);

        // 1. Destinos del formulario (sin tarjetas vacías), con su Destino del catálogo.
        var catalogoDestinos = (await unitOfWork.DestinoRepository.ReadAllAsync()).ToList();
        var filas = new List<(int Indice, int DestinoId, DateTime Llegada, DateTime Salida)>();
        for (int i = 0; i < model.Destinos.Count; i++)
        {
            var itemDestino = model.Destinos[i];
            if (string.IsNullOrWhiteSpace(itemDestino.Ciudad) && string.IsNullOrWhiteSpace(itemDestino.Pais)
                && !(itemDestino.DestinoId is int idVacio && idVacio > 0))
                continue; // tarjeta vacía

            // Las fechas de cada destino tienen que estar dentro del viaje (misma regla que al crear).
            if (itemDestino.FechaLlegada.Date > itemDestino.FechaSalida.Date
                || itemDestino.FechaLlegada.Date < model.FechaInicio.Date
                || itemDestino.FechaSalida.Date > model.FechaFin.Date)
            {
                throw new DSM_Odyss.Application.Exceptions.ModelException(
                    "Las fechas de cada destino deben estar dentro de las fechas del viaje (y la llegada no puede ser posterior a la salida).");
            }

            int destinoOid;
            if (itemDestino.DestinoId is int idCatalogo && idCatalogo > 0)
            {
                destinoOid = idCatalogo;
            }
            else
            {
                var ciudad = (itemDestino.Ciudad ?? string.Empty).Trim();
                var pais = string.IsNullOrWhiteSpace(itemDestino.Pais) ? "Sin especificar" : itemDestino.Pais.Trim();

                var existente = catalogoDestinos.FirstOrDefault(d =>
                    string.Equals((d.Ciudad ?? string.Empty).Trim(), ciudad, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(d.Pais.Trim(), pais, StringComparison.OrdinalIgnoreCase));

                if (existente is not null)
                {
                    destinoOid = existente.Id;
                }
                else
                {
                    var nuevo = await destinoService.CrearDestinoAsync(pais);
                    nuevo.Ciudad = string.IsNullOrWhiteSpace(ciudad) ? null : ciudad;
                    await destinoService.ModifierDestinoDefaultAsync(nuevo);
                    catalogoDestinos.Add(nuevo);
                    destinoOid = nuevo.Id;
                }
            }

            filas.Add((i, destinoOid, itemDestino.FechaLlegada, itemDestino.FechaSalida));
        }

        // 2. Paradas: se reutilizan las que había (por orden), se crean las que faltan y se borran las que sobran.
        //    Los órdenes son 1..n por construcción, así que no se pueden repetir.
        var paradasAnteriores = entity.ParadasDestino.OrderBy(p => p.Orden).ToList();
        var paradaPorIndice = new Dictionary<int, ParadaDestino>(); // índice en model.Destinos -> parada
        for (int k = 0; k < filas.Count; k++)
        {
            var fila = filas[k];
            ParadaDestino parada;
            if (k < paradasAnteriores.Count)
            {
                parada = paradasAnteriores[k];
                parada.Orden = k + 1;
                parada.FechaLlegada = fila.Llegada;
                parada.FechaSalida = fila.Salida;
                parada.Destino = await unitOfWork.DestinoRepository.ReadAsync(fila.DestinoId)
                    ?? throw new DSM_Odyss.Application.Exceptions.ModelException("El destino elegido ya no existe.");
                await unitOfWork.ParadaDestinoRepository.SaveAsync(parada);
            }
            else
            {
                parada = await paradaDestinoService.CrearParadaDestinoAsync(k + 1, fila.Llegada, fila.Salida, entity.Id, fila.DestinoId);
            }
            paradaPorIndice[fila.Indice] = parada;
        }
        var paradasSobrantes = paradasAnteriores.Skip(filas.Count).ToList();

        // 3. Actividades.
        var actividadesAnteriores = entity.Paradas.ToDictionary(a => a.Id);
        var idsConservados = new HashSet<int>();
        foreach (var act in model.Paradas.Where(p => !string.IsNullOrWhiteSpace(p.Nombre)))
        {
            var dia = Math.Max(1, act.Dia);
            var horario = model.FechaInicio.Date.AddDays(dia - 1);
            if (!string.IsNullOrWhiteSpace(act.Horario) && TimeSpan.TryParse(act.Horario, out var hora))
                horario = horario.Add(hora);

            ParadaActividad actividad;
            if (act.Id > 0 && actividadesAnteriores.TryGetValue(act.Id, out var existente))
            {
                // Actividad que ya existía: se conserva (completada, ubicación y recordatorios).
                actividad = existente;
                actividad.Nombre = act.Nombre!.Trim();
                actividad.Dia = dia;
                actividad.Horario = horario;
                idsConservados.Add(actividad.Id);
            }
            else
            {
                actividad = await paradaActividadService.CrearParadaActividadAsync(
                    act.Nombre!.Trim(), dia, horario, false, entity.Id);
            }

            // Detalles y destino de la actividad (el servicio de crear no los recibe).
            actividad.Detalles = string.IsNullOrWhiteSpace(act.Detalles) ? null : act.Detalles.Trim();
            actividad.ParadaDestino = act.DestinoIndex is int indice && paradaPorIndice.TryGetValue(indice, out var paradaDeLaActividad)
                ? paradaDeLaActividad
                : null;
            await unitOfWork.ParadaActividadRepository.SaveAsync(actividad);
        }

        // 4. Borrar lo que se ha quitado del formulario.
        var actividadesQuitadas = actividadesAnteriores.Values.Where(a => !idsConservados.Contains(a.Id)).ToList();
        if (actividadesQuitadas.Count > 0)
        {
            // Los recordatorios de esas actividades se quedan, pero sin actividad (CU-11).
            var idsQuitados = actividadesQuitadas.Select(a => a.Id).ToHashSet();
            foreach (var recordatorio in (await unitOfWork.RecordatorioRepository.ReadAllAsync())
                         .Where(r => r.Actividad is not null && idsQuitados.Contains(r.Actividad.Id)))
            {
                recordatorio.Actividad = null;
                await unitOfWork.RecordatorioRepository.SaveAsync(recordatorio);
            }
        }
        foreach (var actividad in actividadesQuitadas)
        {
            entity.Paradas.Remove(actividad);
            await unitOfWork.ParadaActividadRepository.DeleteAsync(actividad);
        }
        foreach (var parada in paradasSobrantes)
        {
            // Ninguna actividad que se conserva apunta ya a una parada sobrante (se han reasignado arriba).
            entity.ParadasDestino.Remove(parada);
            await unitOfWork.ParadaDestinoRepository.DeleteAsync(parada);
        }
    }
}