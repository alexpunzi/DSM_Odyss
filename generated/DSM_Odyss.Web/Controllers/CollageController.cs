// HARIA-WEB MVC managed controller
/*PROTECTED REGION ID(CollageController_usings) ENABLED START*/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Web.Assemblers;

using DSM_Odyss.Domain.Enums;
/*PROTECTED REGION END*/

namespace DSM_Odyss.Web.Controllers;

/*PROTECTED REGION ID(CollageController_class_attributes) ENABLED START*/
[Authorize]
/*PROTECTED REGION END*/
public partial class CollageController : Controller
{
    /*PROTECTED REGION ID(CollageController_dependencies) ENABLED START*/
    private readonly CollageService _collageService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly ILogger<CollageController> _logger;
    public CollageController(
        CollageService collageService,
        IUnitOfWorkFactory unitOfWorkFactory,
        ILogger<CollageController>? logger = null)
    {
        _collageService = collageService;
        _unitOfWorkFactory = unitOfWorkFactory;
        _logger = logger ?? global::Microsoft.Extensions.Logging.Abstractions.NullLogger<CollageController>.Instance;
    }
    /*PROTECTED REGION END*/
    [HttpGet]
    /*PROTECTED REGION ID(CollageController_Index_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Index()
    {
    /*PROTECTED REGION ID(CollageController_Index_GET_body) ENABLED START*/

        // Seguridad: solo los collages de mis viajes.
        var mios = await this.MisIdsAsync(yo => yo.Viajes.Where(v => v.Collages is not null).Select(v => v.Collages!.Id));
        var entities = await _collageService.LeerTodasCollagesAsync();
        return View(entities.Where(e => mios.Contains(e.Id)).Select(CollageAssembler.ToViewModel).ToList());
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(CollageController_Details_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Details(int id)
    {
    /*PROTECTED REGION ID(CollageController_Details_GET_body) ENABLED START*/
        // Seguridad: el collage es la portada del viaje, se ve si se puede ver el viaje.
        if (!await this.PuedoVerCollageAsync(id)) return Forbid();
        // El botón "Editar" solo se muestra si se puede editar.
        ViewData["PuedeEditar"] = await this.EsMiCollageAsync(id);

        var entity = await _collageService.LeerCollageOIDAsync(id);
        if (entity is null) return NotFound();
        return View(CollageAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(CollageController_Create_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public IActionResult Create()
    {
    /*PROTECTED REGION ID(CollageController_Create_GET_body) ENABLED START*/
        // Se crea desde la carpeta del viaje (aquí no se podría subir el archivo).
        TempData["CarpetaMensaje"] = "El collage se genera automáticamente con las fotos de la carpeta de cada viaje.";
        return RedirectToAction("Index", "Carpeta");

    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(CollageController_Create_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Create(DSM_Odyss.Web.ViewModels.CollageViewModel model, int p_viaje_oid)
    {
    /*PROTECTED REGION ID(CollageController_Create_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiViajeAsync(p_viaje_oid)) return Forbid();



        if (!ModelState.IsValid) return View(model);

        try
        {
            await _collageService.CrearCollageAsync(model.UrlImagen, model.FechaCreacion, p_viaje_oid);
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
    /*PROTECTED REGION ID(CollageController_Edit_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id)
    {
    /*PROTECTED REGION ID(CollageController_Edit_GET_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiCollageAsync(id)) return Forbid();

        var entity = await _collageService.LeerCollageOIDAsync(id);
        if (entity is null) return NotFound();
        return View(CollageAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(CollageController_Edit_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id, DSM_Odyss.Web.ViewModels.CollageViewModel model, int p_viaje_oid)
    {
    /*PROTECTED REGION ID(CollageController_Edit_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiCollageAsync(id)) return Forbid();


        if (!ModelState.IsValid) return View(model);

        try
        {
            await _collageService.ModificarCollageAsync(id, model.UrlImagen, model.FechaCreacion, p_viaje_oid);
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
    /*PROTECTED REGION ID(CollageController_Delete_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Delete(int id)
    {
    /*PROTECTED REGION ID(CollageController_Delete_GET_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiCollageAsync(id)) return Forbid();

        var entity = await _collageService.LeerCollageOIDAsync(id);
        if (entity is null) return NotFound();
        return View(CollageAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(CollageController_DeleteConfirmed_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
    /*PROTECTED REGION ID(CollageController_DeleteConfirmed_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiCollageAsync(id)) return Forbid();

        if (!ModelState.IsValid) return View("Delete", new DSM_Odyss.Web.ViewModels.CollageViewModel());
        await _collageService.BorrarCollageAsync(id);
        return RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(CollageController_DelAnyo_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DelAnyo(int p_anyo)
    {
    /*PROTECTED REGION ID(CollageController_DelAnyo_GET_body) ENABLED START*/

        var anyo = p_anyo > 0 ? p_anyo : DateTime.Now.Year;
        // Seguridad: solo los collages de mis viajes.
        var mios = await this.MisIdsAsync(yo => yo.Viajes.Where(v => v.Collages is not null).Select(v => v.Collages!.Id));
        var result = await _collageService.DelAnyoAsync(anyo);
        var items = result.Where(e => mios.Contains(e.Id)).Select(CollageAssembler.ToViewModel).ToList();
        if (DSM_Odyss.Web.Utils.ControllerJsonOrViewExtensions.WantsJson(this)) return Ok(items);
        return View(new DSM_Odyss.Web.ViewModels.ConsultaResultadoViewModel<int, DSM_Odyss.Web.ViewModels.CollageViewModel>
        {
            Parametro = anyo,
            Resultados = items
        });
    /*PROTECTED REGION END*/
    }
}
