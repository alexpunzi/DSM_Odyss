// HARIA-WEB MVC managed controller
/*PROTECTED REGION ID(EstadisticasController_usings) ENABLED START*/
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Web.Assemblers;
using DSM_Odyss.Domain.Enums;
/*PROTECTED REGION END*/

namespace DSM_Odyss.Web.Controllers;

/*PROTECTED REGION ID(EstadisticasController_class_attributes) ENABLED START*/
[Authorize]
/*PROTECTED REGION END*/
public partial class EstadisticasController : Controller
{
    /*PROTECTED REGION ID(EstadisticasController_dependencies) ENABLED START*/
    private readonly IUnitOfWorkFactory _useCaseUnitOfWorkFactory;
    private readonly EstadisticasService _estadisticasService;
    private readonly ILogger<EstadisticasController> _logger;

    public EstadisticasController(
        EstadisticasService estadisticasService,
        IUnitOfWorkFactory useCaseUnitOfWorkFactory,
        ILogger<EstadisticasController>? logger = null)
    {
        _estadisticasService = estadisticasService;
        _useCaseUnitOfWorkFactory = useCaseUnitOfWorkFactory;
        _logger = logger ?? global::Microsoft.Extensions.Logging.Abstractions.NullLogger<EstadisticasController>.Instance;
    }
    /*PROTECTED REGION END*/

    [HttpGet]
    /*PROTECTED REGION ID(EstadisticasController_Index_GET_attributes) START*/
    /*PROTECTED REGION END*/

    public async Task<IActionResult> Index()
    {
    /*PROTECTED REGION ID(EstadisticasController_Index_GET_body) ENABLED START*/
        // La página resume todo lo realizado hasta hoy (sin selector de año).
        // El Passport Recap es de un año: llega por la URL (?recap=2025); por defecto, el actual.
        bool abrirRecap = int.TryParse(Request.Query["recap"].ToString(), out var anyoPedido);
        int anyoRecap = abrirRecap && anyoPedido > 0 ? anyoPedido : DateTime.Now.Year;
        var (cliente, estadisticas, metricas) = await ObtenerOCrearEstadisticasClienteActualAsync(anyoRecap);

        if (cliente is null || estadisticas is null || metricas is null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Recalcula y guarda el Passport Recap del año elegido para que esté siempre al día.
        await _estadisticasService.GenerarPassportRecapAsync(estadisticas.Id, anyoRecap);
        estadisticas = await _estadisticasService.LeerEstadisticasOIDAsync(estadisticas.Id) ?? estadisticas;
        var paisesColoreados = await _estadisticasService.ObtenerPaisesColoreadosAsync(estadisticas.Id);

        var viewModel = EstadisticasAssembler.ToDashboardViewModel(
            estadisticas,
            paisesColoreados,
            metricas);

        // Kilómetros (manual: Controllers/manual/EstadisticasController.Kilometros.cs)
        viewModel.KilometrosRecorridos = await CalcularKilometrosAsync();

        var recap = await CalcularPassportRecapAsync(anyoRecap);
        if (recap is not null)
        {
            EstadisticasAssembler.AplicarPassportRecap(viewModel, recap);
            viewModel.RecapKilometros = await CalcularKilometrosAsync(anyoRecap);
        }
        viewModel.AbrirRecap = abrirRecap;

        if (TempData["PassportRecapMsg"] is string msg)
        {
            viewModel.MensajePassportRecap = msg;
        }

        return View(viewModel);
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(EstadisticasController_Details_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Details(int id)
    {
    /*PROTECTED REGION ID(EstadisticasController_Details_GET_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.SonMisEstadisticasAsync(id)) return Forbid();
        var entity = await _estadisticasService.LeerEstadisticasOIDAsync(id);
        if (entity is null) return NotFound();
        return View(EstadisticasAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(EstadisticasController_Create_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public IActionResult Create()
    {
    /*PROTECTED REGION ID(EstadisticasController_Create_GET_body) ENABLED START*/
        return View(new DSM_Odyss.Web.ViewModels.EstadisticasViewModel());
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(EstadisticasController_Create_POST_attributes) START*/
    /*PROTECTED REGION END*/

    public async Task<IActionResult> Create(DSM_Odyss.Web.ViewModels.EstadisticasViewModel model, int p_cliente_oid)
    {
    /*PROTECTED REGION ID(EstadisticasController_Create_POST_body) ENABLED START*/
        // Seguridad: las estadísticas siempre se crean para el usuario conectado.
        if (this.UsuarioConectadoId() is not int miId) return Challenge();
        p_cliente_oid = miId;
        ModelState.Remove(nameof(model.Anyo));
        ModelState.Remove(nameof(model.PaisesVisitados));
        ModelState.Remove(nameof(model.FotosSubidas));
        ModelState.Remove(nameof(model.DestinoMasVisitado));

        if (!ModelState.IsValid) return View(model);

        try
        {
            await _estadisticasService.CrearEstadisticasAsync(p_cliente_oid);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            _logger.LogError(error, "Could not create the record.");
            ModelState.AddModelError(string.Empty, "No se ha podido guardar el registro. Inténtalo de nuevo.");
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(EstadisticasController_Edit_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id)
    {
    /*PROTECTED REGION ID(EstadisticasController_Edit_GET_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.SonMisEstadisticasAsync(id)) return Forbid();
        var entity = await _estadisticasService.LeerEstadisticasOIDAsync(id);
        if (entity is null) return NotFound();
        return View(EstadisticasAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(EstadisticasController_Edit_POST_attributes) START*/
    /*PROTECTED REGION END*/

    public async Task<IActionResult> Edit(int id, DSM_Odyss.Web.ViewModels.EstadisticasViewModel model, int p_cliente_oid)
    {
    /*PROTECTED REGION ID(EstadisticasController_Edit_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.SonMisEstadisticasAsync(id)) return Forbid();
        ModelState.Remove(nameof(model.Anyo));
        ModelState.Remove(nameof(model.PaisesVisitados));
        ModelState.Remove(nameof(model.FotosSubidas));
        ModelState.Remove(nameof(model.DestinoMasVisitado));
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _estadisticasService.ModificarEstadisticasAsync(id, p_cliente_oid);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            _logger.LogError(error, "Could not update the record.");
            ModelState.AddModelError(string.Empty, "No se ha podido guardar el registro. Inténtalo de nuevo.");
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(EstadisticasController_Delete_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Delete(int id)
    {
    /*PROTECTED REGION ID(EstadisticasController_Delete_GET_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.SonMisEstadisticasAsync(id)) return Forbid();
        var entity = await _estadisticasService.LeerEstadisticasOIDAsync(id);
        if (entity is null) return NotFound();
        return View(EstadisticasAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(EstadisticasController_DeleteConfirmed_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
    /*PROTECTED REGION ID(EstadisticasController_DeleteConfirmed_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.SonMisEstadisticasAsync(id)) return Forbid();
        if (!ModelState.IsValid) return View("Delete", new DSM_Odyss.Web.ViewModels.EstadisticasViewModel());
        await _estadisticasService.BorrarEstadisticasAsync(id);
        return RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(EstadisticasController_DelAnyo_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DelAnyo(int p_anyo)
    {
    /*PROTECTED REGION ID(EstadisticasController_DelAnyo_GET_body) ENABLED START*/
        var anyo = p_anyo > 0 ? p_anyo : DateTime.Now.Year;
        // Seguridad: solo las estadísticas del usuario conectado.
        var mias = await this.MisIdsAsync(yo => yo.Estadisticas.Select(e => e.Id));
        var result = await _estadisticasService.DelAnyoAsync(anyo);
        var items = result.Where(e => mias.Contains(e.Id)).Select(EstadisticasAssembler.ToViewModel).ToList();
        if (DSM_Odyss.Web.Utils.ControllerJsonOrViewExtensions.WantsJson(this)) return Ok(items);
        return View(new DSM_Odyss.Web.ViewModels.ConsultaResultadoViewModel<int, DSM_Odyss.Web.ViewModels.EstadisticasViewModel>
        {
            Parametro = anyo,
            Resultados = items
        });
    /*PROTECTED REGION END*/
    }

}