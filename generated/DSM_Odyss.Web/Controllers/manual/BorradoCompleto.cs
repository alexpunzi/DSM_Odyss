// Código manual (no generado por HARIA): borrado completo de un viaje y de una cuenta de cliente.
// Los mappings generados no borran en cascada, así que hay que quitar a mano todo lo que depende
// del viaje o del cliente para no dejar datos huérfanos (viajes sin autor, reseñas sueltas,
// contactos o carpetas compartidas que apuntan a alguien que ya no existe...).
// Lo usan: el propio usuario (borrar viaje / borrar cuenta) y el administrador.
// Hay que llamarlo dentro de una transacción de la unidad de trabajo.
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Web.Controllers;

public static class BorradoCompleto
{
    /// <summary>Borra un viaje con sus actividades, destinos, reseñas, carpeta (con sus archivos) y collage.</summary>
    public static async Task BorrarViajeAsync(IUnitOfWork unitOfWork, Viaje viaje, Cliente? autor)
    {
        var carpeta = viaje.Carpetas;
        var collage = viaje.Collages;

        // 1. Recordatorios vinculados a sus actividades: se quedan, pero sin actividad (CU-11).
        var idsActividades = viaje.Paradas.Select(a => a.Id).ToHashSet();
        if (idsActividades.Count > 0)
        {
            foreach (var recordatorio in (await unitOfWork.RecordatorioRepository.ReadAllAsync())
                         .Where(r => r.Actividad is not null && idsActividades.Contains(r.Actividad.Id)))
            {
                recordatorio.Actividad = null;
                await unitOfWork.RecordatorioRepository.SaveAsync(recordatorio);
            }
        }

        // 2. Lo que depende del viaje.
        foreach (var actividad in viaje.Paradas.ToList())
            await unitOfWork.ParadaActividadRepository.DeleteAsync(actividad);
        foreach (var parada in viaje.ParadasDestino.ToList())
            await unitOfWork.ParadaDestinoRepository.DeleteAsync(parada);
        foreach (var resena in viaje.Resenas.ToList())
            await unitOfWork.ResenaRepository.DeleteAsync(resena);
        viaje.CompartidoCon.Clear();

        // 3. Quitarlo de la lista de viajes del autor y borrarlo.
        if (autor is not null)
        {
            autor.Viajes.Remove(viaje);
            await unitOfWork.ClienteRepository.SaveAsync(autor);
        }
        await unitOfWork.ViajeRepository.DeleteAsync(viaje);

        // 4. Su carpeta (con sus archivos) y su collage.
        if (carpeta is not null)
        {
            foreach (var archivo in carpeta.Multimedia.ToList())
                await unitOfWork.MultimediaRepository.DeleteAsync(archivo);
            carpeta.Multimedia.Clear();
            carpeta.CompartidoCon.Clear();
            carpeta.CompartidoConEdicion.Clear();
            await unitOfWork.CarpetaRepository.DeleteAsync(carpeta);
        }
        if (collage is not null) await unitOfWork.CollageRepository.DeleteAsync(collage);
    }

    /// <summary>
    /// Borra la cuenta de un cliente con todos sus datos: viajes, reseñas que ha escrito, checklists,
    /// recordatorios, estadísticas, contactos y lo que otros han compartido con él.
    /// </summary>
    public static async Task BorrarCuentaAsync(IUnitOfWork unitOfWork, Cliente cliente)
    {
        // 1. Sus viajes, con todo lo que depende de ellos.
        foreach (var viaje in cliente.Viajes.ToList())
            await BorrarViajeAsync(unitOfWork, viaje, cliente);

        // 2. Las reseñas que ha escrito en viajes de otros.
        var misResenas = cliente.Resenas.ToList();
        if (misResenas.Count > 0)
        {
            var idsResenas = misResenas.Select(r => r.Id).ToHashSet();
            foreach (var viaje in (await unitOfWork.ViajeRepository.ReadAllAsync())
                         .Where(v => v.Resenas.Any(r => idsResenas.Contains(r.Id))))
            {
                foreach (var resena in viaje.Resenas.Where(r => idsResenas.Contains(r.Id)).ToList())
                    viaje.Resenas.Remove(resena);
                await unitOfWork.ViajeRepository.SaveAsync(viaje);
            }
            cliente.Resenas.Clear();
            foreach (var resena in misResenas)
                await unitOfWork.ResenaRepository.DeleteAsync(resena);
        }

        // 3. Recordatorios (antes que las tareas, porque pueden apuntar a una tarea).
        foreach (var recordatorio in cliente.Recordatorios.ToList())
            await unitOfWork.RecordatorioRepository.DeleteAsync(recordatorio);
        cliente.Recordatorios.Clear();

        // 4. Checklists con sus tareas.
        foreach (var checklist in cliente.Checklists.ToList())
        {
            foreach (var tarea in checklist.Tareas.ToList())
                await unitOfWork.TareaRepository.DeleteAsync(tarea);
            checklist.Tareas.Clear();
            await unitOfWork.ChecklistRepository.DeleteAsync(checklist);
        }
        cliente.Checklists.Clear();

        // 5. Estadísticas guardadas (Passport Recap de cada año).
        foreach (var estadisticas in cliente.Estadisticas.ToList())
            await unitOfWork.EstadisticasRepository.DeleteAsync(estadisticas);
        cliente.Estadisticas.Clear();

        // 6. Contactos: los suyos y aquellos en los que aparece en la lista de otros (con su alias).
        foreach (var alias in (await unitOfWork.ClienteContactoRepository.ReadAllAsync())
                     .Where(c => c.Propietario.Id == cliente.Id || c.Contacto.Id == cliente.Id))
            await unitOfWork.ClienteContactoRepository.DeleteAsync(alias);
        cliente.Contactos.Clear();
        foreach (var otro in (await unitOfWork.ClienteRepository.ReadAllAsync())
                     .Where(o => o.Id != cliente.Id && o.Contactos.Any(c => c.Id == cliente.Id)))
        {
            foreach (var contacto in otro.Contactos.Where(c => c.Id == cliente.Id).ToList())
                otro.Contactos.Remove(contacto);
            await unitOfWork.ClienteRepository.SaveAsync(otro);
        }

        // 7. Carpetas y viajes de otros que tenía compartidos.
        foreach (var carpeta in (await unitOfWork.CarpetaRepository.ReadAllAsync())
                     .Where(c => c.CompartidoCon.Any(x => x.Id == cliente.Id) || c.CompartidoConEdicion.Any(x => x.Id == cliente.Id)))
        {
            foreach (var x in carpeta.CompartidoCon.Where(x => x.Id == cliente.Id).ToList()) carpeta.CompartidoCon.Remove(x);
            foreach (var x in carpeta.CompartidoConEdicion.Where(x => x.Id == cliente.Id).ToList()) carpeta.CompartidoConEdicion.Remove(x);
            await unitOfWork.CarpetaRepository.SaveAsync(carpeta);
        }
        cliente.CarpetasCompartidas.Clear();
        foreach (var viaje in (await unitOfWork.ViajeRepository.ReadAllAsync())
                     .Where(v => v.CompartidoCon.Any(x => x.Id == cliente.Id)))
        {
            foreach (var x in viaje.CompartidoCon.Where(x => x.Id == cliente.Id).ToList()) viaje.CompartidoCon.Remove(x);
            await unitOfWork.ViajeRepository.SaveAsync(viaje);
        }

        // 8. Por último, la cuenta.
        await unitOfWork.ClienteRepository.DeleteAsync(cliente);
    }
}
