// Código manual (no generado por HARIA): crearCarpeta genera la carpeta pero no la asigna al viaje,
// porque la asociación ViajeCarpeta solo es navegable desde Viaje. Este método hace las dos cosas
// y comprueba que el viaje no tenga ya una carpeta.
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Application.Services;

public sealed partial class CarpetaService
{
    public async Task<Carpeta> CrearCarpetaDeViajeAsync(string p_nombre, int p_viaje_oid)
    {
        Viaje viaje = await _unitOfWork.ViajeRepository.ReadAsync(p_viaje_oid)
            ?? throw new ModelException("Viaje not found.");
        if (viaje.Carpetas is not null)
        {
            throw new ModelException("El viaje ya tiene una carpeta.");
        }

        await _unitOfWork.BeginTransactionAsync("CarpetaService.CrearCarpetaDeViajeAsync");
        try
        {
            Carpeta entity = await CrearCarpetaAsync(p_nombre, p_viaje_oid);
            viaje.Carpetas = entity;
            await _unitOfWork.ViajeRepository.SaveAsync(viaje);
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
