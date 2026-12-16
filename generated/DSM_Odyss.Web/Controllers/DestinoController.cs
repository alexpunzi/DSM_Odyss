// HARIA-WEB MVC managed controller
/*PROTECTED REGION ID(DestinoController_usings) START*/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Web.Assemblers;

using DSM_Odyss.Domain.Enums;
/*PROTECTED REGION END*/

namespace DSM_Odyss.Web.Controllers;

/*PROTECTED REGION ID(DestinoController_class_attributes) ENABLED START*/
[Authorize]
/*PROTECTED REGION END*/
public partial class DestinoController : Controller
{
    /*PROTECTED REGION ID(DestinoController_dependencies) ENABLED START*/
    private readonly DestinoService _destinoService;
    private readonly DSM_Odyss.Application.Abstractions.IUnitOfWorkFactory _unitOfWorkFactory;
    private readonly ILogger<DestinoController> _logger;
    public DestinoController(DestinoService destinoService, DSM_Odyss.Application.Abstractions.IUnitOfWorkFactory unitOfWorkFactory, ILogger<DestinoController>? logger = null)
    {
        _destinoService = destinoService;
        _unitOfWorkFactory = unitOfWorkFactory;



        _logger = logger ?? global::Microsoft.Extensions.Logging.Abstractions.NullLogger<DestinoController>.Instance;
    }
    /*PROTECTED REGION END*/
    [HttpGet]
    /*PROTECTED REGION ID(DestinoController_Index_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Index()
    {
    /*PROTECTED REGION ID(DestinoController_Index_GET_body) ENABLED START*/

        if (!int.TryParse(User.Identity?.Name, out var clienteId))
            return Challenge();

        await using var unitOfWork = _unitOfWorkFactory.Create();
        var cliente = await unitOfWork.ClienteRepository.ReadAsync(clienteId);
        if (cliente is null) return NotFound();

        var destinos = cliente.Viajes
            .SelectMany(viaje => viaje.ParadasDestino)
            .Where(parada => parada.Destino is not null && !string.IsNullOrWhiteSpace(parada.Destino.Pais))
            .Select(parada => parada.Destino)
            .GroupBy(destino => destino.Pais.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(grupo => DestinoAssembler.ToViewModel(grupo.First()))
            .ToList();

        // Mapa interactivo (RF-11 / CU-18): un punto por cada parada de mis viajes, con su viaje,
        // para colorear el mapa por países y ciudades y enseñar los viajes de cada lugar al pulsar.
        // Manual: Controllers/manual/DestinoController.Mapa.cs
        ViewData["PuntosMapa"] = PuntosDelMapa(cliente);

        return View(destinos);
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(DestinoController_Details_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Details(int id)
    {
    /*PROTECTED REGION ID(DestinoController_Details_GET_body) ENABLED START*/
        // El botón "Editar" solo se muestra si se puede editar.
        ViewData["PuedeEditar"] = await this.PuedoModificarDestinoAsync(id);

        var entity = await _destinoService.LeerDestinoOIDAsync(id);
        if (entity is null) return NotFound();
        return View(DestinoAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(DestinoController_Create_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public IActionResult Create()
    {
    /*PROTECTED REGION ID(DestinoController_Create_GET_body) START*/

        return View(new DSM_Odyss.Web.ViewModels.DestinoViewModel());
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(DestinoController_Create_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Create(DSM_Odyss.Web.ViewModels.DestinoViewModel model)
    {
    /*PROTECTED REGION ID(DestinoController_Create_POST_body) START*/

        ModelState.Remove(nameof(model.Ciudad)); // Campo fuera del contrato Create de Application.

        if (!ModelState.IsValid) return View(model);

        try
        {
            await _destinoService.CrearDestinoAsync(model.Pais);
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
    /*PROTECTED REGION ID(DestinoController_Edit_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id)
    {
    /*PROTECTED REGION ID(DestinoController_Edit_GET_body) ENABLED START*/
        // Seguridad: es un catálogo compartido; no se puede cambiar si lo usa un viaje de otro usuario.
        if (!await this.PuedoModificarDestinoAsync(id)) return Forbid();

        var entity = await _destinoService.LeerDestinoOIDAsync(id);
        if (entity is null) return NotFound();
        return View(DestinoAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(DestinoController_Edit_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id, DSM_Odyss.Web.ViewModels.DestinoViewModel model)
    {
    /*PROTECTED REGION ID(DestinoController_Edit_POST_body) ENABLED START*/
        // Seguridad: es un catálogo compartido; no se puede cambiar si lo usa un viaje de otro usuario.
        if (!await this.PuedoModificarDestinoAsync(id)) return Forbid();

        ModelState.Remove(nameof(model.Ciudad)); // Campo fuera del contrato Edit de Application.
        if (!ModelState.IsValid) return View(model);

        try
        {
            await _destinoService.ModificarDestinoAsync(id, model.Pais);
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
    /*PROTECTED REGION ID(DestinoController_Delete_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Delete(int id)
    {
    /*PROTECTED REGION ID(DestinoController_Delete_GET_body) ENABLED START*/
        // Seguridad: es un catálogo compartido; no se puede cambiar si lo usa un viaje de otro usuario.
        if (!await this.PuedoModificarDestinoAsync(id)) return Forbid();

        var entity = await _destinoService.LeerDestinoOIDAsync(id);
        if (entity is null) return NotFound();
        return View(DestinoAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(DestinoController_DeleteConfirmed_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
    /*PROTECTED REGION ID(DestinoController_DeleteConfirmed_POST_body) ENABLED START*/
        // Seguridad: es un catálogo compartido; no se puede cambiar si lo usa un viaje de otro usuario.
        if (!await this.PuedoModificarDestinoAsync(id)) return Forbid();

        if (!ModelState.IsValid) return View("Delete", new DSM_Odyss.Web.ViewModels.DestinoViewModel());
        await _destinoService.BorrarDestinoAsync(id);
        return RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(DestinoController_PorPais_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> PorPais(string p_pais)
    {
    /*PROTECTED REGION ID(DestinoController_PorPais_GET_body) ENABLED START*/

        var pais = p_pais?.Trim() ?? string.Empty;
        var result = string.IsNullOrEmpty(pais)
            ? Array.Empty<DSM_Odyss.Domain.Entities.Destino>()
            : await _destinoService.PorPaisAsync(pais);
        var items = result.Select(DestinoAssembler.ToViewModel).ToList();
        if (DSM_Odyss.Web.Utils.ControllerJsonOrViewExtensions.WantsJson(this)) return Ok(items);
        return View(new DSM_Odyss.Web.ViewModels.ConsultaResultadoViewModel<string, DSM_Odyss.Web.ViewModels.DestinoViewModel>
        {
            Parametro = pais,
            Resultados = items
        });
    /*PROTECTED REGION END*/
    }
}
