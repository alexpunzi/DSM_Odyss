// Código manual (no generado por HARIA): formulario para crear la carpeta de un viaje.
// La acción generada Create() no recibe el viaje, así que redirige aquí.
using Microsoft.AspNetCore.Mvc;

namespace DSM_Odyss.Web.Controllers;

public partial class CarpetaController
{
    [HttpGet]
    public async Task<IActionResult> Nueva(int viajeId)
    {
        if (!TryGetCurrentClientId(out var clientId)) return Challenge();
        await using var unitOfWork = _unitOfWorkFactory.Create();
        var viaje = await unitOfWork.ViajeRepository.ReadAsync(viajeId);
        if (viaje is null) return NotFound();
        if (!await IsOwnerOfTripAsync(unitOfWork, viajeId, clientId)) return Forbid();
        if (viaje.Carpetas is not null)
            return RedirectToAction(nameof(Details), new { id = viaje.Carpetas.Id });

        return View("Create", new DSM_Odyss.Web.ViewModels.CarpetaViewModel
        {
            ViajeId = viajeId,
            ViajeTitulo = viaje.Titulo,
            Nombre = $"Recuerdos de {viaje.Titulo}"
        });
    }
}
