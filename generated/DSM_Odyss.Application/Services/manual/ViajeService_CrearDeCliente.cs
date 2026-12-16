// Código manual (no generado por HARIA): crearViaje genera el viaje pero no lo añade a los viajes del
// autor, porque la asociación ClienteViaje solo es navegable desde Cliente. Este método hace las dos cosas.
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Domain.Enums;

namespace DSM_Odyss.Application.Services;

public sealed partial class ViajeService
{
    public async Task<Viaje> CrearViajeDeClienteAsync(string p_titulo, DateTime p_fechaInicio, DateTime p_fechaFin, bool p_esPublico, float p_presupuesto, TipoViaje p_tipoViaje, EstadoViaje p_estado, int p_autor_oid)
    {
        Cliente autor = await _unitOfWork.ClienteRepository.ReadAsync(p_autor_oid)
            ?? throw new ModelException("Cliente not found.");

        Viaje entity = await CrearViajeAsync(p_titulo, p_fechaInicio, p_fechaFin, p_esPublico, p_presupuesto, p_tipoViaje, p_estado, p_autor_oid);
        autor.Viajes ??= new List<Viaje>();
        if (!autor.Viajes.Contains(entity))
        {
            autor.Viajes.Add(entity);
        }
        await _unitOfWork.ClienteRepository.SaveAsync(autor);
        return entity;
    }
}
