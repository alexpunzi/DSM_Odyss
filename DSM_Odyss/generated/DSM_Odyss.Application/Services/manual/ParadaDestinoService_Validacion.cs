using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Application.Services;

public sealed partial class ParadaDestinoService
{
    // crearParadaDestino y modificarParadaDestino (generados por HARIA) no validan las fechas ni el orden.
    // La aplicación usa estas dos versiones, que validan antes de llamar a las generadas.
    public async Task<ParadaDestino> CrearParadaDestinoValidadaAsync(int p_orden, DateTime p_fechaLlegada, DateTime p_fechaSalida, int p_viaje_oid, int p_destino_oid)
    {
        Viaje viaje = await _unitOfWork.ViajeRepository.ReadAsync(p_viaje_oid)
            ?? throw new ModelException("Viaje not found for ParadaDestino.Viaje.");
        await ValidarParadaAsync(viaje, p_orden, p_fechaLlegada, p_fechaSalida);
        return await CrearParadaDestinoAsync(p_orden, p_fechaLlegada, p_fechaSalida, p_viaje_oid, p_destino_oid);
    }

    public async Task ModificarParadaDestinoValidadaAsync(int p_oid, int p_orden, DateTime p_fechaLlegada, DateTime p_fechaSalida, int p_viaje_oid, int p_destino_oid)
    {
        ParadaDestino entity = await _repository.ReadAsync(p_oid)
            ?? throw new ModelException("ParadaDestino not found.");
        if (entity.Viaje is not null)
        {
            await ValidarParadaAsync(entity.Viaje, p_orden, p_fechaLlegada, p_fechaSalida, p_oid);
        }
        await ModificarParadaDestinoAsync(p_oid, p_orden, p_fechaLlegada, p_fechaSalida, p_viaje_oid, p_destino_oid);
    }

    private async Task ValidarParadaAsync(
        Viaje viaje,
        int orden,
        DateTime fechaLlegada,
        DateTime fechaSalida,
        int paradaDestinoId = 0)
    {
        if (orden < 1)
        {
            throw new ModelException("El orden de los destinos debe ser un número positivo.");
        }

        if (fechaLlegada.Date > fechaSalida.Date
            || fechaLlegada.Date < viaje.FechaInicio.Date
            || fechaSalida.Date > viaje.FechaFin.Date)
        {
            throw new ModelException("Las fechas de cada destino deben estar dentro de las fechas del viaje (y la llegada no puede ser posterior a la salida).");
        }

        IReadOnlyList<ParadaDestino> paradas = await _repository.PorViajeAsync(viaje.Id);
        if (paradas.Any(parada => parada.Id != paradaDestinoId && parada.Orden == orden))
        {
            throw new ModelException("Dos destinos del mismo viaje no pueden tener el mismo orden.");
        }
    }
}
