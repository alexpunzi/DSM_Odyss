// Código manual (no generado por HARIA): crearTarea genera la tarea pero no la añade al checklist,
// porque la asociación ChecklistTarea solo es navegable desde Checklist. Este método hace las dos cosas.
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Application.Services;

public sealed partial class TareaService
{
    public async Task<Tarea> CrearTareaEnChecklistAsync(string p_descripcion, bool p_completada, int p_checklist_oid)
    {
        Checklist checklist = await _unitOfWork.ChecklistRepository.ReadAsync(p_checklist_oid)
            ?? throw new ModelException("Checklist not found.");

        await _unitOfWork.BeginTransactionAsync("TareaService.CrearTareaEnChecklistAsync");
        try
        {
            Tarea entity = await CrearTareaAsync(p_descripcion, p_completada, p_checklist_oid);
            checklist.Tareas ??= new List<Tarea>();
            checklist.Tareas.Add(entity);
            await _unitOfWork.ChecklistRepository.SaveAsync(checklist);
            await _unitOfWork.CommitAsync();
            return entity;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
