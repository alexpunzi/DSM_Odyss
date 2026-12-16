// Código manual (no generado por HARIA): comprobaciones de propiedad que comparten
// todos los controladores. Cada acción que lee, edita o borra datos privados
// pregunta aquí si el usuario conectado tiene derecho a hacerlo.
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;

namespace DSM_Odyss.Web.Controllers;

public static class PropiedadUsuario
{
    // HARIA guarda el Id del cliente en User.Identity.Name.
    public static int? UsuarioConectadoId(this ControllerBase controller) =>
        int.TryParse(controller.User?.Identity?.Name, out var id) ? id : null;

    public static bool EsElUsuarioConectado(this ControllerBase controller, int clienteId) =>
        controller.UsuarioConectadoId() == clienteId;

    // ---------- Viajes y lo que cuelga de ellos ----------

    public static Task<bool> EsMiViajeAsync(this ControllerBase controller, int viajeId) =>
        CumpleAsync(controller, (yo, _) => Task.FromResult(yo.Viajes.Any(v => v.Id == viajeId)));

    // Un viaje se puede ver si es público, es mío o me lo han compartido.
    public static Task<bool> PuedoVerViajeAsync(this ControllerBase controller, int viajeId) =>
        CumpleAsync(controller, async (yo, uow) =>
            PuedoVer(yo, await uow.ViajeRepository.ReadAsync(viajeId)));

    public static Task<bool> EsMiParadaDestinoAsync(this ControllerBase controller, int paradaId) =>
        CumpleAsync(controller, (yo, _) =>
            Task.FromResult(yo.Viajes.Any(v => v.ParadasDestino.Any(p => p.Id == paradaId))));

    public static Task<bool> PuedoVerParadaDestinoAsync(this ControllerBase controller, int paradaId) =>
        CumpleAsync(controller, async (yo, uow) =>
            PuedoVer(yo, (await uow.ParadaDestinoRepository.ReadAsync(paradaId))?.Viaje));

    public static Task<bool> EsMiActividadAsync(this ControllerBase controller, int actividadId) =>
        CumpleAsync(controller, (yo, _) =>
            Task.FromResult(yo.Viajes.Any(v => v.Paradas.Any(a => a.Id == actividadId))));

    public static Task<bool> PuedoVerActividadAsync(this ControllerBase controller, int actividadId) =>
        CumpleAsync(controller, async (yo, uow) =>
            PuedoVer(yo, (await uow.ParadaActividadRepository.ReadAsync(actividadId))?.Viaje));

    public static Task<bool> EsMiCollageAsync(this ControllerBase controller, int collageId) =>
        CumpleAsync(controller, (yo, _) =>
            Task.FromResult(yo.Viajes.Any(v => v.Collages?.Id == collageId)));

    // El collage es la portada del viaje: se ve si el viaje se puede ver.
    public static Task<bool> PuedoVerCollageAsync(this ControllerBase controller, int collageId) =>
        CumpleAsync(controller, async (yo, uow) =>
            (await uow.ViajeRepository.ReadAllAsync())
                .Where(v => v.Collages?.Id == collageId)
                .Any(v => PuedoVer(yo, v)));

    // ---------- Carpetas y archivos ----------

    public static Task<bool> EsMiCarpetaAsync(this ControllerBase controller, int carpetaId) =>
        CumpleAsync(controller, (yo, _) =>
            Task.FromResult(yo.Viajes.Any(v => v.Carpetas?.Id == carpetaId)));

    // Puede añadir o quitar archivos el propietario o quien la tenga compartida con edición.
    public static Task<bool> PuedoEditarCarpetaAsync(this ControllerBase controller, int carpetaId) =>
        CumpleAsync(controller, async (yo, uow) =>
            PuedoEditar(yo, await uow.CarpetaRepository.ReadAsync(carpetaId)));

    public static Task<bool> PuedoEditarMultimediaAsync(this ControllerBase controller, int multimediaId) =>
        CumpleAsync(controller, async (yo, uow) =>
            (await uow.CarpetaRepository.ReadAllAsync())
                .Where(c => c.Multimedia.Any(m => m.Id == multimediaId))
                .Any(c => PuedoEditar(yo, c)));

    public static Task<bool> PuedoVerMultimediaAsync(this ControllerBase controller, int multimediaId) =>
        CumpleAsync(controller, async (yo, uow) =>
            (await uow.CarpetaRepository.ReadAllAsync())
                .Where(c => c.Multimedia.Any(m => m.Id == multimediaId))
                .Any(c => PuedoEditar(yo, c) || c.CompartidoCon.Any(x => x.Id == yo.Id)));

    // ---------- Datos que pertenecen directamente al cliente ----------

    public static Task<bool> EsMiResenaAsync(this ControllerBase controller, int resenaId) =>
        CumpleAsync(controller, (yo, _) => Task.FromResult(yo.Resenas.Any(r => r.Id == resenaId)));

    public static Task<bool> EsMiListaAsync(this ControllerBase controller, int checklistId) =>
        CumpleAsync(controller, (yo, _) => Task.FromResult(yo.Checklists.Any(c => c.Id == checklistId)));

    public static Task<bool> EsMiTareaAsync(this ControllerBase controller, int tareaId) =>
        CumpleAsync(controller, (yo, _) =>
            Task.FromResult(yo.Checklists.Any(c => c.Tareas.Any(t => t.Id == tareaId))));

    public static Task<bool> SonMisEstadisticasAsync(this ControllerBase controller, int estadisticasId) =>
        CumpleAsync(controller, (yo, _) => Task.FromResult(yo.Estadisticas.Any(e => e.Id == estadisticasId)));

    // ---------- Catálogos compartidos (Destino y Ubicacion no tienen dueño) ----------
    // Se pueden modificar o borrar solo si ningún viaje de otro usuario los usa,
    // para que nadie estropee los viajes de los demás.

    public static Task<bool> PuedoModificarDestinoAsync(this ControllerBase controller, int destinoId) =>
        CumpleAsync(controller, async (yo, uow) =>
            !(await ViajesDeOtrosAsync(uow, yo.Id))
                .Any(v => v.ParadasDestino.Any(p => p.Destino?.Id == destinoId)));

    public static Task<bool> PuedoModificarUbicacionAsync(this ControllerBase controller, int ubicacionId) =>
        CumpleAsync(controller, async (yo, uow) =>
            !(await ViajesDeOtrosAsync(uow, yo.Id))
                .Any(v => v.Paradas.Any(a => a.Ubicacion?.Id == ubicacionId)));

    // Una reseña se ve si es mía o si es de un viaje que puedo ver.
    public static Task<bool> PuedoVerResenaAsync(this ControllerBase controller, int resenaId) =>
        CumpleAsync(controller, async (yo, uow) =>
            yo.Resenas.Any(r => r.Id == resenaId) ||
            (await uow.ViajeRepository.ReadAllAsync())
                .Where(v => v.Resenas.Any(r => r.Id == resenaId))
                .Any(v => PuedoVer(yo, v)));

    // ---------- Filtros para listados y consultas ----------

    // Ids de los elementos del usuario conectado, para filtrar listados y consultas (readFilter).
    public static async Task<HashSet<int>> MisIdsAsync(this ControllerBase controller, Func<Cliente, IEnumerable<int>> selector)
    {
        var ids = new HashSet<int>();
        await CumpleAsync(controller, (yo, _) =>
        {
            ids.UnionWith(selector(yo));
            return Task.FromResult(true);
        });
        return ids;
    }

    // Ids de las reseñas que el usuario puede ver: las suyas y las de viajes visibles para él.
    public static async Task<HashSet<int>> ResenasVisiblesAsync(this ControllerBase controller)
    {
        var ids = new HashSet<int>();
        await CumpleAsync(controller, async (yo, uow) =>
        {
            ids.UnionWith(yo.Resenas.Select(r => r.Id));
            ids.UnionWith((await uow.ViajeRepository.ReadAllAsync())
                .Where(v => PuedoVer(yo, v))
                .SelectMany(v => v.Resenas)
                .Select(r => r.Id));
            return true;
        });
        return ids;
    }

    // Ubicaciones que usa algún viaje de otro usuario (no se pueden editar ni borrar).
    public static async Task<HashSet<int>> UbicacionesDeOtrosAsync(this ControllerBase controller)
    {
        var ids = new HashSet<int>();
        await CumpleAsync(controller, async (yo, uow) =>
        {
            ids.UnionWith((await ViajesDeOtrosAsync(uow, yo.Id))
                .SelectMany(v => v.Paradas)
                .Where(a => a.Ubicacion is not null)
                .Select(a => a.Ubicacion!.Id));
            return true;
        });
        return ids;
    }

    // ---------- Desplegables de los formularios genéricos ----------

    // Checklists del usuario conectado (para crear una tarea).
    public static async Task<List<SelectListItem>> MisListasOpcionesAsync(this ControllerBase controller)
    {
        var opciones = new List<SelectListItem>();
        await CumpleAsync(controller, (yo, _) =>
        {
            opciones.AddRange(yo.Checklists.OrderBy(c => c.Nombre)
                .Select(c => new SelectListItem(c.Nombre, c.Id.ToString())));
            return Task.FromResult(true);
        });
        return opciones;
    }

    // Se puede reseñar un viaje visible, que no es tuyo y que aún no has reseñado.
    public static Task<bool> PuedoResenarViajeAsync(this ControllerBase controller, int viajeId) =>
        CumpleAsync(controller, async (yo, uow) =>
            PuedoResenar(yo, await uow.ViajeRepository.ReadAsync(viajeId)));

    public static async Task<List<SelectListItem>> ViajesParaResenarOpcionesAsync(this ControllerBase controller)
    {
        var opciones = new List<SelectListItem>();
        await CumpleAsync(controller, async (yo, uow) =>
        {
            opciones.AddRange((await uow.ViajeRepository.ReadAllAsync())
                .Where(v => PuedoResenar(yo, v))
                .OrderBy(v => v.Titulo)
                .Select(v => new SelectListItem(v.Titulo, v.Id.ToString())));
            return true;
        });
        return opciones;
    }

    // ---------- Utilidades internas ----------

    // Lee al usuario conectado y evalúa la condición con la sesión de base de datos abierta
    // (las colecciones se cargan bajo demanda).
    private static async Task<bool> CumpleAsync(ControllerBase controller, Func<Cliente, IUnitOfWork, Task<bool>> condicion)
    {
        if (controller.UsuarioConectadoId() is not int id) return false;
        var factory = controller.HttpContext.RequestServices.GetRequiredService<IUnitOfWorkFactory>();
        await using var unitOfWork = factory.Create();
        var yo = await unitOfWork.ClienteRepository.ReadAsync(id);
        return yo is not null && await condicion(yo, unitOfWork);
    }

    private static bool PuedoVer(Cliente yo, Viaje? viaje) =>
        viaje is not null &&
        (viaje.EsPublico ||
         yo.Viajes.Any(v => v.Id == viaje.Id) ||
         viaje.CompartidoCon.Any(c => c.Id == yo.Id));

    private static bool PuedoResenar(Cliente yo, Viaje? viaje) =>
        PuedoVer(yo, viaje) &&
        !yo.Viajes.Any(v => v.Id == viaje!.Id) &&
        !viaje!.Resenas.Any(r => yo.Resenas.Any(mia => mia.Id == r.Id));

    private static bool PuedoEditar(Cliente yo, Carpeta? carpeta) =>
        carpeta is not null &&
        (yo.Viajes.Any(v => v.Carpetas?.Id == carpeta.Id) ||
         carpeta.CompartidoConEdicion.Any(c => c.Id == yo.Id));

    private static async Task<IEnumerable<Viaje>> ViajesDeOtrosAsync(IUnitOfWork unitOfWork, int miId) =>
        (await unitOfWork.ClienteRepository.ReadAllAsync())
            .Where(c => c.Id != miId)
            .SelectMany(c => c.Viajes)
            .ToList();
}
