// Código manual (no generado por HARIA): crearChecklist genera la lista pero no la añade al cliente,
// porque la asociación ClienteChecklist solo es navegable desde Cliente. Este método hace las dos cosas.
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Application.Services;

public sealed partial class ChecklistService
{
    public async Task<Checklist> CrearChecklistDeClienteAsync(string p_nombre, int p_propietario_oid)
    {
        Cliente propietario = await _unitOfWork.ClienteRepository.ReadAsync(p_propietario_oid)
            ?? throw new ModelException("Cliente not found.");

        Checklist entity = await CrearChecklistAsync(p_nombre, p_propietario_oid);
        propietario.Checklists ??= new List<Checklist>();
        if (!propietario.Checklists.Contains(entity))
        {
            propietario.Checklists.Add(entity);
        }
        await _unitOfWork.ClienteRepository.SaveAsync(propietario);
        return entity;
    }
}
