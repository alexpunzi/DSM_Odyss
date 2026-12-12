// Código manual (no generado por HARIA): crearRecordatorio genera el recordatorio pero no lo añade al
// cliente, porque la asociación ClienteRecordatorio solo es navegable desde Cliente. Este método hace las dos cosas.
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Domain.Enums;

namespace DSM_Odyss.Application.Services;

public sealed partial class RecordatorioService
{
    public async Task<Recordatorio> CrearRecordatorioDeClienteAsync(string p_titulo, string p_detalles, DateTime p_fecha, DateTime p_hora, TipoAviso p_tipoAviso, bool p_enviado, int p_destinatario_oid)
    {
        Cliente destinatario = await _unitOfWork.ClienteRepository.ReadAsync(p_destinatario_oid)
            ?? throw new ModelException("Cliente not found.");

        Recordatorio entity = await CrearRecordatorioAsync(p_titulo, p_detalles, p_fecha, p_hora, p_tipoAviso, p_enviado, p_destinatario_oid);
        destinatario.Recordatorios ??= new List<Recordatorio>();
        if (!destinatario.Recordatorios.Contains(entity))
        {
            destinatario.Recordatorios.Add(entity);
        }
        await _unitOfWork.ClienteRepository.SaveAsync(destinatario);
        return entity;
    }
}
