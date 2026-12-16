// HARIA-WEB MVC managed controller
/*PROTECTED REGION ID(RecordatorioController_usings) START*/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Web.Assemblers;

using DSM_Odyss.Domain.Enums;
/*PROTECTED REGION END*/

namespace DSM_Odyss.Web.Controllers;

/*PROTECTED REGION ID(RecordatorioController_class_attributes) ENABLED START*/
[Authorize]
/*PROTECTED REGION END*/
public partial class RecordatorioController : Controller
{
    /*PROTECTED REGION ID(RecordatorioController_dependencies) ENABLED START*/
    private readonly RecordatorioService _recordatorioService;
    private readonly ClienteService _clienteService;
    private readonly ILogger<RecordatorioController> _logger;
    private readonly DSM_Odyss.Application.Abstractions.IUnitOfWorkFactory _formUnitOfWorkFactory;
    public RecordatorioController(RecordatorioService recordatorioService, ClienteService clienteService, DSM_Odyss.Application.Abstractions.IUnitOfWorkFactory formUnitOfWorkFactory, ILogger<RecordatorioController>? logger = null)
    {
        _recordatorioService = recordatorioService;
        _clienteService = clienteService;

        _formUnitOfWorkFactory = formUnitOfWorkFactory;

        _logger = logger ?? global::Microsoft.Extensions.Logging.Abstractions.NullLogger<RecordatorioController>.Instance;
    }
    /*PROTECTED REGION END*/
    [HttpGet]
    /*PROTECTED REGION ID(RecordatorioController_Index_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Index()
    {
    /*PROTECTED REGION ID(RecordatorioController_Index_GET_body) ENABLED START*/

        // Solo los recordatorios del usuario conectado, ordenados por fecha y hora.
        if (!int.TryParse(User.Identity?.Name, out var clienteId))
            return RedirectToAction("Login", "Account");

        var cliente = await _clienteService.LeerClienteOIDAsync(clienteId);
        if (cliente is null)
            return RedirectToAction("Login", "Account");

        // CU-15: los recordatorios cuya hora ya ha llegado se envían ahora
        // (solo si el usuario tiene activado "Recibir recordatorios").
        var avisados = await EnviarAvisosVencidosAsync(cliente);
        if (avisados.Count > 0)
        {
            ViewData["AvisosEnviados"] = avisados;
            ViewData["CanalAviso"] = cliente.CanalNotificacion == CanalNotificacion.sms ? "SMS" : "email";
            // Volvemos a leer el cliente para que la lista salga con "Enviado" actualizado
            cliente = await _clienteService.LeerClienteOIDAsync(clienteId) ?? cliente;
        }

        var misRecordatorios = cliente.Recordatorios
            .OrderBy(r => r.Fecha.Date)
            .ThenBy(r => r.Hora.TimeOfDay)
            .Select(RecordatorioAssembler.ToViewModel)
            .ToList();

        return View(misRecordatorios);
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(RecordatorioController_Details_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Details(int id)
    {
    /*PROTECTED REGION ID(RecordatorioController_Details_GET_body) ENABLED START*/
        if (!await EsMiRecordatorioAsync(id)) return NotFound();

        var entity = await _recordatorioService.LeerRecordatorioOIDAsync(id);
        if (entity is null) return NotFound();
        return View(RecordatorioAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(RecordatorioController_Create_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Create()
    {
    /*PROTECTED REGION ID(RecordatorioController_Create_GET_body) ENABLED START*/

        // Valores iniciales: hoy, a la próxima hora en punto, tipo notificación.
        var proximaHora = DateTime.Today.AddHours(DateTime.Now.Hour + 1);
        var model = new DSM_Odyss.Web.ViewModels.RecordatorioViewModel
        {
            Fecha = DateTime.Today,
            Hora = proximaHora,
            TipoAviso = DSM_Odyss.Domain.Enums.TipoAviso.notificacion,
            Enviado = false
        };

        // CU-11: si se llega desde una actividad del viaje (?actividad=ID), el recordatorio
        // ya sale vinculado a ella, con su nombre y el día anterior a la actividad.
        if (int.TryParse(Request.Query["actividad"].ToString(), out var actividadId) && await this.EsMiActividadAsync(actividadId))
        {
            await using var uowActividad = _formUnitOfWorkFactory.Create();
            var actividad = await uowActividad.ParadaActividadRepository.ReadAsync(actividadId);
            if (actividad is not null)
            {
                model.ActividadId = actividad.Id;
                model.Titulo = actividad.Nombre;
                ViewData["VolverViajeId"] = actividad.Viaje?.Id;
                var aviso = actividad.Horario.AddDays(-1);
                if (aviso > DateTime.Now)
                {
                    model.Fecha = aviso.Date;
                    model.Hora = aviso.Date.AddHours(aviso.TimeOfDay == TimeSpan.Zero ? 9 : aviso.Hour).AddMinutes(aviso.Minute);
                }
            }
        }

        await LoadFormOptionsAsync(model);
        return View(model);
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(RecordatorioController_Create_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Create(DSM_Odyss.Web.ViewModels.RecordatorioViewModel model)
    {
    /*PROTECTED REGION ID(RecordatorioController_Create_POST_body) ENABLED START*/
        if (!int.TryParse(User.Identity?.Name, out var clienteId))
            return RedirectToAction("Login", "Account");


        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var service = new RecordatorioService(unitOfWork);



        await LoadFormOptionsAsync(model, unitOfWork);
        if (model.TareaId is int selectedTarea &&
            !model.TareaOptions.Any(option => option.Value == Convert.ToString(selectedTarea, System.Globalization.CultureInfo.InvariantCulture)))
            ModelState.AddModelError("TareaId", "Selecciona un registro existente de Tarea.");
        if (model.ActividadId is int selectedActividad &&
            !model.ActividadOptions.Any(option => option.Value == Convert.ToString(selectedActividad, System.Globalization.CultureInfo.InvariantCulture)))
            ModelState.AddModelError("ActividadId", "Selecciona una actividad de tus viajes.");

        // CU-11: si se vino desde un viaje, al terminar (o al cancelar) se vuelve a él.
        int? volverViajeId = int.TryParse(Request.Form["volverViajeId"].ToString(), out var viajeOrigen) && await this.EsMiViajeAsync(viajeOrigen)
            ? viajeOrigen
            : null;
        ViewData["VolverViajeId"] = volverViajeId;



        if (!ModelState.IsValid) return View(model);

        await unitOfWork.BeginTransactionAsync("MVC.Recordatorio.Create");
        try
        {

            // El recordatorio pertenece al usuario que lo crea.
            var entity = await service.CrearRecordatorioDeClienteAsync(model.Titulo, model.Detalles ?? string.Empty, model.Fecha, model.Hora, model.TipoAviso, model.Enviado, clienteId);
            entity.Tarea = model.TareaId is int referenceTarea
                ? await unitOfWork.TareaRepository.ReadAsync(referenceTarea) ?? throw new InvalidOperationException("El registro seleccionado de Tarea ya no existe.") : null!;
            entity.Actividad = model.ActividadId is int referenceActividad
                ? await unitOfWork.ParadaActividadRepository.ReadAsync(referenceActividad) ?? throw new InvalidOperationException("La actividad seleccionada ya no existe.") : null;

            await service.ModifierRecordatorioDefaultAsync(entity);

            await unitOfWork.CommitAsync();
        }
        catch (Exception error)
        {
            await unitOfWork.RollbackAsync();
            if (error is OperationCanceledException) throw;
            _logger.LogError(error, "Could not save the record and its lines.");
            ModelState.AddModelError(string.Empty, "No se han podido guardar el registro y sus líneas.");
            return View(model);
        }

        TempData["Toast"] = "Recordatorio creado.";
        return volverViajeId is int idViaje
            ? RedirectToAction("Details", "Viaje", new { id = idViaje })
            : RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(RecordatorioController_Edit_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id)
    {
    /*PROTECTED REGION ID(RecordatorioController_Edit_GET_body) ENABLED START*/
        if (!await EsMiRecordatorioAsync(id)) return NotFound();

        var entity = await _recordatorioService.LeerRecordatorioOIDAsync(id);
        if (entity is null) return NotFound();
        var model = RecordatorioAssembler.ToViewModel(entity);
        await LoadFormOptionsAsync(model);
        return View(model);
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(RecordatorioController_Edit_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id, DSM_Odyss.Web.ViewModels.RecordatorioViewModel model)
    {
    /*PROTECTED REGION ID(RecordatorioController_Edit_POST_body) ENABLED START*/
        if (!await EsMiRecordatorioAsync(id)) return NotFound();


        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var service = new RecordatorioService(unitOfWork);
        var entity = await service.ReadOIDRecordatorioDefaultAsync(id);
        if (entity is null) return NotFound();


        await LoadFormOptionsAsync(model, unitOfWork);
        if (model.TareaId is int selectedTarea &&
            !model.TareaOptions.Any(option => option.Value == Convert.ToString(selectedTarea, System.Globalization.CultureInfo.InvariantCulture)))
            ModelState.AddModelError("TareaId", "Selecciona un registro existente de Tarea.");
        if (model.ActividadId is int selectedActividad &&
            !model.ActividadOptions.Any(option => option.Value == Convert.ToString(selectedActividad, System.Globalization.CultureInfo.InvariantCulture)))
            ModelState.AddModelError("ActividadId", "Selecciona una actividad de tus viajes.");



        if (!ModelState.IsValid) return View(model);

        await unitOfWork.BeginTransactionAsync("MVC.Recordatorio.Edit");
        try
        {

            await service.ModificarRecordatorioAsync(id, model.Titulo, model.Detalles ?? string.Empty, model.Fecha, model.Hora, model.TipoAviso, model.Enviado);
            entity.Tarea = model.TareaId is int referenceTarea
                ? await unitOfWork.TareaRepository.ReadAsync(referenceTarea) ?? throw new InvalidOperationException("El registro seleccionado de Tarea ya no existe.") : null!;
            entity.Actividad = model.ActividadId is int referenceActividad
                ? await unitOfWork.ParadaActividadRepository.ReadAsync(referenceActividad) ?? throw new InvalidOperationException("La actividad seleccionada ya no existe.") : null;

            await service.ModifierRecordatorioDefaultAsync(entity);

            await unitOfWork.CommitAsync();
        }
        catch (Exception error)
        {
            await unitOfWork.RollbackAsync();
            if (error is OperationCanceledException) throw;
            _logger.LogError(error, "Could not save the record and its lines.");
            ModelState.AddModelError(string.Empty, "No se han podido guardar el registro y sus líneas.");
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id });
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(RecordatorioController_Delete_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Delete(int id)
    {
    /*PROTECTED REGION ID(RecordatorioController_Delete_GET_body) ENABLED START*/
        if (!await EsMiRecordatorioAsync(id)) return NotFound();

        var entity = await _recordatorioService.LeerRecordatorioOIDAsync(id);
        if (entity is null) return NotFound();
        return View(RecordatorioAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(RecordatorioController_DeleteConfirmed_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
    /*PROTECTED REGION ID(RecordatorioController_DeleteConfirmed_POST_body) ENABLED START*/
        if (!await EsMiRecordatorioAsync(id)) return NotFound();

        if (!ModelState.IsValid) return View("Delete", new DSM_Odyss.Web.ViewModels.RecordatorioViewModel());
        await _recordatorioService.BorrarRecordatorioAsync(id);
        return RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(RecordatorioController_Pendientes_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Pendientes()
    {
    /*PROTECTED REGION ID(RecordatorioController_Pendientes_GET_body) ENABLED START*/

        // Seguridad: solo mis recordatorios pendientes.
        var mios = await this.MisIdsAsync(yo => yo.Recordatorios.Select(r => r.Id));
        var result = await _recordatorioService.PendientesAsync();
        var items = result.Where(e => mios.Contains(e.Id)).Select(RecordatorioAssembler.ToViewModel).ToList();
        if (DSM_Odyss.Web.Utils.ControllerJsonOrViewExtensions.WantsJson(this)) return Ok(items);
        return View(items);
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(RecordatorioController_AsignarTarea_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> AsignarTarea(int p_oid, int p_tarea_oid)
    {
    /*PROTECTED REGION ID(RecordatorioController_AsignarTarea_POST_body) ENABLED START*/
        // Seguridad: el recordatorio y la tarea tienen que ser del usuario.
        if (!await EsMiRecordatorioAsync(p_oid) || !await this.EsMiTareaAsync(p_tarea_oid)) return Forbid();

        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _recordatorioService.AsignarTareaAsync(p_oid, p_tarea_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(RecordatorioController_DesasignarTarea_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DesasignarTarea(int p_oid, int p_tarea_oid)
    {
    /*PROTECTED REGION ID(RecordatorioController_DesasignarTarea_POST_body) ENABLED START*/
        // Seguridad: el recordatorio y la tarea tienen que ser del usuario.
        if (!await EsMiRecordatorioAsync(p_oid) || !await this.EsMiTareaAsync(p_tarea_oid)) return Forbid();

        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _recordatorioService.DesasignarTareaAsync(p_oid, p_tarea_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(RecordatorioController_AsignarActividad_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> AsignarActividad(int p_oid, int p_actividad_oid)
    {
    /*PROTECTED REGION ID(RecordatorioController_AsignarActividad_POST_body) ENABLED START*/
        // Seguridad: el recordatorio y la actividad tienen que ser del usuario.
        if (!await EsMiRecordatorioAsync(p_oid) || !await this.EsMiActividadAsync(p_actividad_oid)) return Forbid();

        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _recordatorioService.AsignarActividadAsync(p_oid, p_actividad_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(RecordatorioController_DesasignarActividad_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DesasignarActividad(int p_oid, int p_actividad_oid)
    {
    /*PROTECTED REGION ID(RecordatorioController_DesasignarActividad_POST_body) ENABLED START*/
        // Seguridad: el recordatorio y la actividad tienen que ser del usuario.
        if (!await EsMiRecordatorioAsync(p_oid) || !await this.EsMiActividadAsync(p_actividad_oid)) return Forbid();

        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _recordatorioService.DesasignarActividadAsync(p_oid, p_actividad_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    /*PROTECTED REGION ID(RecordatorioController_method_LoadFormOptionsAsync_DSMOdyssWebViewModelsRecordatorioViewModel) START*/
    private async Task LoadFormOptionsAsync(DSM_Odyss.Web.ViewModels.RecordatorioViewModel model)
    {
        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        await LoadFormOptionsAsync(model, unitOfWork);
    }
    /*PROTECTED REGION END*/

    /*PROTECTED REGION ID(RecordatorioController_method_LoadFormOptionsAsync_DSMOdyssWebViewModelsRecordatorioViewModel_DSMOdyssApplicationAbstractionsIUnitOfWork) ENABLED START*/
    private async Task LoadFormOptionsAsync(DSM_Odyss.Web.ViewModels.RecordatorioViewModel model, DSM_Odyss.Application.Abstractions.IUnitOfWork unitOfWork)
    {

        // Seguridad: solo se pueden vincular tareas de mis checklists.
        var yo = this.UsuarioConectadoId() is int miId ? await unitOfWork.ClienteRepository.ReadAsync(miId) : null;
        var misTareas = yo?.Checklists.SelectMany(c => c.Tareas).Select(t => t.Id).ToHashSet() ?? new HashSet<int>();
        var options0 = (await unitOfWork.TareaRepository.ReadAllAsync()).Where(item => misTareas.Contains(item.Id)).Select(item => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = Convert.ToString(item.Id, System.Globalization.CultureInfo.InvariantCulture), Text = Convert.ToString(item.Descripcion, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty }).ToList();
        model.TareaOptions = options0.Select(item => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
        {
            Value = item.Value,
            Text = item.Text
        }).ToList();

        // CU-11: solo se pueden vincular actividades de mis viajes, agrupadas por viaje
        // (primero los que no han terminado). "Día N · hora · nombre".
        var gruposViaje = new Dictionary<int, Microsoft.AspNetCore.Mvc.Rendering.SelectListGroup>();
        model.ActividadOptions = (yo?.Viajes ?? new List<DSM_Odyss.Domain.Entities.Viaje>())
            .OrderBy(v => v.FechaFin.Date < DateTime.Today)
            .ThenBy(v => v.FechaInicio)
            .SelectMany(v => v.Paradas
                .OrderBy(a => a.Dia).ThenBy(a => a.Horario)
                .Select(a =>
                {
                    if (!gruposViaje.TryGetValue(v.Id, out var grupo))
                        gruposViaje[v.Id] = grupo = new Microsoft.AspNetCore.Mvc.Rendering.SelectListGroup { Name = v.Titulo };
                    var hora = a.Horario.TimeOfDay == TimeSpan.Zero ? "" : " · " + a.Horario.ToString("HH:mm");
                    return new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                    {
                        Value = Convert.ToString(a.Id, System.Globalization.CultureInfo.InvariantCulture),
                        Text = $"Día {a.Dia}{hora} · {a.Nombre}",
                        Group = grupo
                    };
                }))
            .ToList();

    }
    /*PROTECTED REGION END*/

}