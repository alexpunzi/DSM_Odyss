// Código manual (no generado por HARIA): borrar un viaje propio y reseñar viajes ajenos.
using Microsoft.AspNetCore.Mvc;
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Web.Controllers;

public partial class ViajeController
{
    // POST /Viaje/Borrar/5 — solo el autor puede borrar su viaje.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrar(int id)
    {
        if (!int.TryParse(User.Identity?.Name, out var clienteId)) return Challenge();

        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var cliente = await unitOfWork.ClienteRepository.ReadAsync(clienteId);
        var viaje = cliente?.Viajes.FirstOrDefault(v => v.Id == id);
        if (cliente is null || viaje is null) return Forbid();   // no existe o no es tuyo

        var eraPublico = viaje.EsPublico;

        await unitOfWork.BeginTransactionAsync("MVC.Viaje.Borrar");
        try
        {
            // Borra el viaje con todo lo que depende de él (manual: BorradoCompleto.cs).
            await BorradoCompleto.BorrarViajeAsync(unitOfWork, viaje, cliente);
            await unitOfWork.CommitAsync();
        }
        catch (Exception error)
        {
            await unitOfWork.RollbackAsync();
            if (error is OperationCanceledException) throw;
            _logger.LogError(error, "No se pudo borrar el viaje {ViajeId}.", id);
            TempData["ViajeError"] = "No se ha podido borrar el viaje. Inténtalo de nuevo.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Vuelve a la lista de donde venía el viaje.
        TempData["Toast"] = "Viaje borrado.";
        return eraPublico
            ? RedirectToAction("Details", "Cliente")
            : RedirectToAction(nameof(Index));
    }

    // POST /Viaje/Resenar/5 — reseñar un viaje público de otra persona.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resenar(int id, int puntuacion, string? comentario)
    {
        if (!int.TryParse(User.Identity?.Name, out var clienteId)) return Challenge();

        if (puntuacion < 1 || puntuacion > 5)
        {
            TempData["ResenaError"] = "Elige una puntuación de 1 a 5 estrellas.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var viaje = await unitOfWork.ViajeRepository.ReadAsync(id);
        var cliente = await unitOfWork.ClienteRepository.ReadAsync(clienteId);
        if (viaje is null || cliente is null || !viaje.EsPublico) return NotFound();

        if (cliente.Viajes.Any(v => v.Id == id))
        {
            TempData["ResenaError"] = "No puedes reseñar tu propio viaje.";
            return RedirectToAction(nameof(Details), new { id });
        }
        if (cliente.Resenas.Any(r => viaje.Resenas.Any(x => x.Id == r.Id)))
        {
            TempData["ResenaError"] = "Ya has reseñado este viaje.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await unitOfWork.BeginTransactionAsync("MVC.Viaje.Resenar");
        try
        {
            var resena = new Resena
            {
                Comentario = (comentario ?? string.Empty).Trim(),
                Fecha = DateTime.Today,
                Puntuacion = puntuacion
            };
            await unitOfWork.ResenaRepository.SaveAsync(resena);

            // CrearResenaAsync no enlaza la reseña, así que lo hacemos aquí:
            viaje.Resenas.Add(resena);     // la reseña pertenece al viaje
            cliente.Resenas.Add(resena);   // y a su autor (sale en "Reseñas recientes" de su perfil)
            await unitOfWork.ViajeRepository.SaveAsync(viaje);
            await unitOfWork.ClienteRepository.SaveAsync(cliente);

            await unitOfWork.CommitAsync();
            TempData["ResenaOk"] = "¡Gracias! Tu reseña se ha publicado.";
        }
        catch (Exception error)
        {
            await unitOfWork.RollbackAsync();
            if (error is OperationCanceledException) throw;
            _logger.LogError(error, "No se pudo guardar la reseña del viaje {ViajeId}.", id);
            TempData["ResenaError"] = "No se ha podido publicar la reseña. Inténtalo de nuevo.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Viaje/BorrarMiResena/5?resenaId=7 — el autor de una reseña la quita desde el detalle del viaje.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BorrarMiResena(int id, int resenaId)
    {
        if (!int.TryParse(User.Identity?.Name, out var clienteId)) return Challenge();

        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var cliente = await unitOfWork.ClienteRepository.ReadAsync(clienteId);
        var viaje = await unitOfWork.ViajeRepository.ReadAsync(id);
        var resena = cliente?.Resenas.FirstOrDefault(r => r.Id == resenaId);
        if (cliente is null || viaje is null || resena is null) return Forbid();   // no existe o no es tuya

        await unitOfWork.BeginTransactionAsync("MVC.Viaje.BorrarMiResena");
        try
        {
            viaje.Resenas.Remove(resena);
            cliente.Resenas.Remove(resena);
            await unitOfWork.ViajeRepository.SaveAsync(viaje);
            await unitOfWork.ClienteRepository.SaveAsync(cliente);
            await unitOfWork.ResenaRepository.DeleteAsync(resena);
            await unitOfWork.CommitAsync();
            TempData["ResenaOk"] = "Has quitado tu reseña.";
        }
        catch (Exception error)
        {
            await unitOfWork.RollbackAsync();
            if (error is OperationCanceledException) throw;
            _logger.LogError(error, "No se pudo borrar la reseña {ResenaId}.", resenaId);
            TempData["ResenaError"] = "No se ha podido quitar la reseña. Inténtalo de nuevo.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
