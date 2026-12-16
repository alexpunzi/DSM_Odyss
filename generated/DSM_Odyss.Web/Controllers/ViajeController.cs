// HARIA-WEB MVC managed controller
/*PROTECTED REGION ID(ViajeController_usings) ENABLED START*/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Application.Services;
using DSM_Odyss.Web.Assemblers;
using DSM_Odyss.Web.ViewModels;
using DSM_Odyss.Domain.Enums;
/*PROTECTED REGION END*/

namespace DSM_Odyss.Web.Controllers;

/*PROTECTED REGION ID(ViajeController_class_attributes) ENABLED START*/
[Authorize]
/*PROTECTED REGION END*/
public partial class ViajeController : Controller
{
    /*PROTECTED REGION ID(ViajeController_dependencies) ENABLED START*/
    private readonly ViajeService _viajeService;
    private readonly ILogger<ViajeController> _logger;
    private readonly DSM_Odyss.Application.Abstractions.IUnitOfWorkFactory _formUnitOfWorkFactory;
    public ViajeController(ViajeService viajeService, DSM_Odyss.Application.Abstractions.IUnitOfWorkFactory formUnitOfWorkFactory, ILogger<ViajeController>? logger = null)
    {
        _viajeService = viajeService;
        _formUnitOfWorkFactory = formUnitOfWorkFactory;
        _logger = logger ?? global::Microsoft.Extensions.Logging.Abstractions.NullLogger<ViajeController>.Instance;
    }
    /*PROTECTED REGION END*/

    [HttpGet]
    /*PROTECTED REGION ID(ViajeController_Index_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Index()
    {
    /*PROTECTED REGION ID(ViajeController_Index_GET_body) ENABLED START*/

        // Mis viajes privados: los viajes del usuario conectado con EsPublico = false.
        if (!int.TryParse(User.Identity?.Name, out var clienteId))
            return RedirectToAction("Login", "Account");

        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var cliente = await unitOfWork.ClienteRepository.ReadAsync(clienteId);
        if (cliente is null)
            return RedirectToAction("Login", "Account");

        var privados = cliente.Viajes
            .Where(v => !v.EsPublico)
            .OrderByDescending(v => v.FechaInicio)
            .Select(ViajeAssembler.ToViewModel)
            .ToList();

        return View(privados);
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(ViajeController_Details_GET_attributes) ENABLED START*/
    [AllowAnonymous]
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Details(int id)
    {
        /*PROTECTED REGION ID(ViajeController_Details_GET_body) ENABLED START*/
        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var entity = await unitOfWork.ViajeRepository.ReadAsync(id);
        if (entity is null) return NotFound();

        var model = ViajeAssembler.ToViewModel(entity);
        CargarDestinosYActividades(entity, model);   // ← NUEVA: destinos y actividades para la vista

        // Ni Viaje ni Resena guardan su autor: lo buscamos entre los clientes.
        var clientes = await unitOfWork.ClienteRepository.ReadAllAsync();
        var autor = clientes.FirstOrDefault(c => c.Viajes.Any(v => v.Id == id));
        int? usuarioId = int.TryParse(User.Identity?.Name, out var idConectado) ? idConectado : null;

        model.EsPropietario = autor is not null && autor.Id == usuarioId;
        model.AutorId = autor?.Id ?? 0;
        model.AutorUsername = autor?.User ?? "desconocido";

        // Un viaje privado solo lo ven su autor y las personas con quienes lo ha compartido (CU-12).
        var compartidoConmigo = usuarioId.HasValue && entity.CompartidoCon.Any(c => c.Id == usuarioId.Value);
        if (!entity.EsPublico && !model.EsPropietario && !compartidoConmigo) return NotFound();

        // Reseñas del viaje, con el usuario que escribió cada una.
        model.ResenasViaje = entity.Resenas
            .OrderByDescending(r => r.Fecha)
            .Select(r =>
            {
                var autorResena = clientes.FirstOrDefault(c => c.Resenas.Any(x => x.Id == r.Id));
                return new ResenaDeViajeItem
                {
                    Id = r.Id,
                    Autor = autorResena?.User ?? "anónimo",
                    AutorId = autorResena?.Id ?? 0,
                    AutorFoto = autorResena?.FotoPerfil,
                    Puntuacion = r.Puntuacion,
                    Comentario = r.Comentario,
                    Fecha = r.Fecha
                };
            })
            .ToList();

        var conectado = clientes.FirstOrDefault(c => c.Id == usuarioId);
        model.YaResenado = conectado is not null &&
                           conectado.Resenas.Any(r => entity.Resenas.Any(x => x.Id == r.Id));
        model.PuedeResenar = conectado is not null && !model.EsPropietario && !model.YaResenado;

        // Carpeta y collage solo para el autor.
        model.TotalFotosCarpeta = entity.Carpetas?.Multimedia.Count(m => m.Tipo == DSM_Odyss.Domain.Enums.TipoMultimedia.foto) ?? 0;
        if (model.EsPropietario)
        {
            model.CollageUrl = entity.Collages?.UrlImagen;
            model.TotalArchivosCarpeta = entity.Carpetas?.Multimedia.Count ?? 0;
        }
        else
        {
            model.CarpetasId = null;
            model.CarpetasLabel = null;
        }

        return View(model);
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(ViajeController_Create_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Create()
    {
    /*PROTECTED REGION ID(ViajeController_Create_GET_body) ENABLED START*/
        var hoy = DateTime.Today;
        var fin = hoy.AddDays(3);

        var model = new ViajeViewModel
        {
            FechaInicio = hoy,
            FechaFin = fin,
            Destinos = new List<DestinoParadaItemViewModel>
            {
                new() { Orden = 1, FechaLlegada = hoy, FechaSalida = fin}
            },
            Paradas = new List<ParadaItemViewModel>
            {
                new() { Dia = 1 }
            }
        };

        await LoadFormOptionsAsync(model);
        return View(model);
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_Create_POST_attributes) ENABLED START*/
    // El formulario puede llevar hasta 20 fotos de 25 MB: se amplía el límite de tamaño de la petición.
    [RequestSizeLimit(520L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 520L * 1024 * 1024)]
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Create(DSM_Odyss.Web.ViewModels.ViajeViewModel model, int p_autor_oid)
    {
    /*PROTECTED REGION ID(ViajeController_Create_POST_body) ENABLED START*/
        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var service = new ViajeService(unitOfWork);
        var destinoService = new DestinoService(unitOfWork);
        var paradaDestinoService = new ParadaDestinoService(unitOfWork);
        var paradaActividadService = new ParadaActividadService(unitOfWork);

        await LoadFormOptionsAsync(model, unitOfWork);

        if (!int.TryParse(User.Identity?.Name, out var autorId))
            return Challenge();
        if (await unitOfWork.ClienteRepository.ReadAsync(autorId) is null)
            return Forbid();

        if (!ModelState.IsValid) return View(model);
        if (model.CarpetasId is int carpetaId &&
            !await IsOwnerOfCarpetaAsync(unitOfWork, carpetaId, autorId))
            return Forbid();

        int? viajeCreadoId = null;   // para subir después las fotos del viaje
        await unitOfWork.BeginTransactionAsync("MVC.Viaje.Create");
        try
        {
            // Crear el viaje
            var entity = await service.CrearViajeDeClienteAsync(
                model.Titulo,
                model.FechaInicio,
                model.FechaFin,
                model.EsPublico,
                model.Presupuesto,
                model.TipoViaje,
                model.Estado,
                autorId
            );
            viajeCreadoId = entity.Id;

            if (model.CarpetasId is int referenceCarpetas)
            {
                entity.Carpetas = await unitOfWork.CarpetaRepository.ReadAsync(referenceCarpetas)
                    ?? throw new InvalidOperationException("El registro seleccionado de Carpeta ya no existe.");
            }
            if (model.CollagesId is int referenceCollages)
            {
                entity.Collages = await unitOfWork.CollageRepository.ReadAsync(referenceCollages)
                    ?? throw new InvalidOperationException("El registro seleccionado de Collage ya no existe.");
            }

            await service.ModifierViajeDefaultAsync(entity);

            // Procesar los destinos y crear cada ParadaDestino ordenada
            var catalogoDestinos = await unitOfWork.DestinoRepository.ReadAllAsync();
            var paradasDestinoCreadas = new Dictionary<int, int>(); // Diccionario para mapear el índice del destino al ID de la ParadaDestino creada
            int ordenActual = 1;

            for (int i = 0; i < model.Destinos.Count; i++)
            {
                var itemDestino = model.Destinos[i];
                if (string.IsNullOrWhiteSpace(itemDestino.Ciudad) && !itemDestino.DestinoId.HasValue)
                {
                    // Saltar destinos vacíos
                    continue;
                }

                int destinoOid;
                if (itemDestino.DestinoId.HasValue && itemDestino.DestinoId.Value > 0)
                {
                    destinoOid = itemDestino.DestinoId.Value;
                }
                else
                {
                    var ciudadNorm = (itemDestino.Ciudad ?? string.Empty).Trim();
                    var paisNorm = string.IsNullOrWhiteSpace(itemDestino.Pais) ? "Sin especificar" : itemDestino.Pais.Trim();

                    var existente = catalogoDestinos.FirstOrDefault(d =>
                        (!string.IsNullOrWhiteSpace(ciudadNorm) && string.Equals(d.Ciudad, ciudadNorm, StringComparison.OrdinalIgnoreCase) &&
                         string.Equals(d.Pais, paisNorm, StringComparison.OrdinalIgnoreCase)) ||
                        (string.IsNullOrWhiteSpace(ciudadNorm) && string.Equals(d.Pais, paisNorm, StringComparison.OrdinalIgnoreCase))
                    );

                    if (existente != null)
                    {
                        destinoOid = existente.Id;
                    }
                    else
                    {
                        var nuevoDestino = await destinoService.CrearDestinoAsync(paisNorm);
                        if (!string.IsNullOrWhiteSpace(ciudadNorm))
                        {
                            nuevoDestino.Ciudad = ciudadNorm;
                            await destinoService.ModifierDestinoDefaultAsync(nuevoDestino);
                        }
                        destinoOid = nuevoDestino.Id;
                    }
                }

                // Crear ParadaDestino enlazada al Viaje y al Destino con orden único
                var paradaDestino = await paradaDestinoService.CrearParadaDestinoValidadaAsync(
                    ordenActual,
                    itemDestino.FechaLlegada,
                    itemDestino.FechaSalida,
                    entity.Id,
                    destinoOid
                );

                paradasDestinoCreadas[i] = paradaDestino.Id;
                ordenActual++;
            }

            // Procesar las actividades (ParadaActividad)
            foreach (var act in model.Paradas.Where(p => !string.IsNullOrWhiteSpace(p.Nombre)))
            {
                var fechaActividad = model.FechaInicio.Date.AddDays(Math.Max(0, act.Dia - 1));
                DateTime horarioDt = fechaActividad;

                if (!string.IsNullOrWhiteSpace(act.Horario) && TimeSpan.TryParse(act.Horario, out var horaSpan))
                {
                    horarioDt = fechaActividad.Add(horaSpan);
                }
                else if (!string.IsNullOrWhiteSpace(act.Horario) && DateTime.TryParse(act.Horario, out var parsedDt))
                {
                    horarioDt = fechaActividad.Add(parsedDt.TimeOfDay);
                }

                var actividad = await paradaActividadService.CrearParadaActividadAsync(
                    act.Nombre!.Trim(),
                    act.Dia,
                    horarioDt,
                    false,
                    entity.Id
                );

                // Detalles y destino de la actividad (el servicio de crear no los recibe).
                actividad.Detalles = string.IsNullOrWhiteSpace(act.Detalles) ? null : act.Detalles.Trim();
                if (act.DestinoIndex is int indiceDestino && paradasDestinoCreadas.TryGetValue(indiceDestino, out var paradaDestinoId))
                    actividad.ParadaDestino = await unitOfWork.ParadaDestinoRepository.ReadAsync(paradaDestinoId);
                await unitOfWork.ParadaActividadRepository.SaveAsync(actividad);
            }

            await unitOfWork.CommitAsync();
        }
        catch (Exception error)
        {
            await unitOfWork.RollbackAsync();
            if (error is OperationCanceledException) throw;
            _logger.LogError(error, "No se pudo guardar el viaje con sus destinos y actividades.");
            // Si es un error de validación del modelo (p. ej. fechas de un destino fuera del viaje), se muestra tal cual.
            ModelState.AddModelError(string.Empty, error is DSM_Odyss.Application.Exceptions.ModelException
                ? error.Message
                : "No se han podido guardar el viaje y sus destinos.");
            return View(model);
        }

        // Fotos elegidas en el formulario: se crea la carpeta del viaje con ellas y se abre la galería,
        // que genera la portada (collage) a partir de la primera foto.
        var fotos = Request.HasFormContentType ? Request.Form.Files.GetFiles("Fotos") : Array.Empty<IFormFile>();
        if (fotos.Count > 0 && viajeCreadoId is int idViaje)
        {
            var (carpetaFotosId, descartados) = await GuardarFotosDelViajeAsync(idViaje, model.Titulo, fotos);
            if (descartados.Count > 0)
                TempData["CarpetaError"] = "No se subieron estos archivos: " + string.Join(", ", descartados) + ".";
            if (carpetaFotosId is int idCarpeta)
            {
                TempData["CarpetaMensaje"] = "¡Viaje creado! Estas son sus fotos.";
                return RedirectToAction("Details", "Carpeta", new { id = idCarpeta });
            }
        }

        // Se abre el viaje recién creado (su botón "Volver" lleva a su lista: perfil o viajes privados).
        TempData["Toast"] = "¡Viaje creado!";
        return viajeCreadoId is int nuevoId
            ? RedirectToAction(nameof(Details), new { id = nuevoId })
            : RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(ViajeController_Edit_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id)
    {
    /*PROTECTED REGION ID(ViajeController_Edit_GET_body) ENABLED START*/
        if (!int.TryParse(User.Identity?.Name, out var currentClientId)) return Challenge();
        var entity = await _viajeService.LeerViajeOIDAsync(id);
        if (entity is null) return NotFound();
        await using (var unitOfWork = _formUnitOfWorkFactory.Create())
        {
            if (!await IsOwnerOfTripAsync(unitOfWork, id, currentClientId)) return Forbid();
        }
        var model = ViajeAssembler.ToViewModel(entity);
        CargarDestinosYActividades(entity, model);   // destinos y actividades actuales del viaje
        AsegurarFilasMinimas(model);                 // al menos una tarjeta de cada para el formulario
        await LoadFormOptionsAsync(model);
        return View(model);
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_Edit_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Edit(int id, ViajeViewModel model, int p_autor_oid)
    {
    /*PROTECTED REGION ID(ViajeController_Edit_POST_body) ENABLED START*/
        if (!int.TryParse(User.Identity?.Name, out var currentClientId)) return Challenge();
        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        var service = new ViajeService(unitOfWork);
        var entity = await service.ReadOIDViajeDefaultAsync(id);
        if (entity is null) return NotFound();
        if (!await IsOwnerOfTripAsync(unitOfWork, id, currentClientId)) return Forbid();

        await LoadFormOptionsAsync(model, unitOfWork);
        p_autor_oid = currentClientId;

        if (!ModelState.IsValid) return View(model);
        if (model.CarpetasId is int carpetaId &&
            !await IsOwnerOfCarpetaAsync(unitOfWork, carpetaId, currentClientId))
            return Forbid();

        await unitOfWork.BeginTransactionAsync("MVC.Viaje.Edit");
        try
        {
            await service.ModificarViajeAsync(
                id,
                model.Titulo,
                model.FechaInicio,
                model.FechaFin,
                model.EsPublico,
                model.Presupuesto,
                model.TipoViaje,
                model.Estado,
                p_autor_oid
            );

            if (model.CarpetasId is int referenceCarpetas)
            {
                entity.Carpetas = await unitOfWork.CarpetaRepository.ReadAsync(referenceCarpetas)
                    ?? throw new InvalidOperationException("El registro seleccionado de Carpeta ya no existe.");
            }
            if (model.CollagesId is int referenceCollages)
            {
                entity.Collages = await unitOfWork.CollageRepository.ReadAsync(referenceCollages)
                    ?? throw new InvalidOperationException("El registro seleccionado de Collage ya no existe.");
            }

            await service.ModifierViajeDefaultAsync(entity);

            // Destinos y actividades del formulario (manual: Controllers/manual/ViajeController.Manual.cs).
            await ReemplazarDestinosYActividadesAsync(unitOfWork, entity, model);

            await unitOfWork.CommitAsync();
        }
        catch (Exception error)
        {
            await unitOfWork.RollbackAsync();
            if (error is OperationCanceledException) throw;
            _logger.LogError(error, "No se pudo guardar el viaje con sus destinos y actividades.");
            ModelState.AddModelError(string.Empty, error is DSM_Odyss.Application.Exceptions.ModelException
                ? error.Message
                : "No se han podido guardar el viaje y sus destinos.");
            return View(model);
        }

        TempData["Toast"] = "Cambios guardados.";
        // Vuelve al detalle del viaje para ver los cambios.
        return RedirectToAction(nameof(Details), new { id });
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(ViajeController_Delete_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> Delete(int id)
    {
    /*PROTECTED REGION ID(ViajeController_Delete_GET_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiViajeAsync(id)) return Forbid();
        var entity = await _viajeService.LeerViajeOIDAsync(id);
        if (entity is null) return NotFound();
        return View(ViajeAssembler.ToViewModel(entity));
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_DeleteConfirmed_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
    /*PROTECTED REGION ID(ViajeController_DeleteConfirmed_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiViajeAsync(id)) return Forbid();
        if (!ModelState.IsValid) return View("Delete", new ViajeViewModel());
        await _viajeService.BorrarViajeAsync(id);
        return RedirectToAction(nameof(Index));
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(ViajeController_ViajesPublicos_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> ViajesPublicos()
    {
    /*PROTECTED REGION ID(ViajeController_ViajesPublicos_GET_body) ENABLED START*/
        var result = await _viajeService.ViajesPublicosAsync();
        var items = result.Select(ViajeAssembler.ToViewModel).ToList();
        if (DSM_Odyss.Web.Utils.ControllerJsonOrViewExtensions.WantsJson(this)) return Ok(items);
        return View(items);
    /*PROTECTED REGION END*/
    }

    [HttpGet]
    /*PROTECTED REGION ID(ViajeController_ViajesPorEstado_GET_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> ViajesPorEstado(EstadoViaje p_estado)
    {
    /*PROTECTED REGION ID(ViajeController_ViajesPorEstado_GET_body) ENABLED START*/
        // Seguridad: solo viajes públicos, propios o compartidos conmigo.
        var misViajes = await this.MisIdsAsync(yo => yo.Viajes.Select(v => v.Id));
        var result = await _viajeService.ViajesPorEstadoAsync(p_estado);
        var items = result
            .Where(v => v.EsPublico || misViajes.Contains(v.Id) || v.CompartidoCon.Any(c => this.EsElUsuarioConectado(c.Id)))
            .Select(ViajeAssembler.ToViewModel)
            .ToList();
        if (DSM_Odyss.Web.Utils.ControllerJsonOrViewExtensions.WantsJson(this)) return Ok(items);
        return View(new DSM_Odyss.Web.ViewModels.ConsultaResultadoViewModel<EstadoViaje, ViajeViewModel>
        {
            Parametro = p_estado,
            Resultados = items
        });
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_AgregarParada_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> AgregarParada(int p_oid, IReadOnlyList<int> p_paradas_oid)
    {
    /*PROTECTED REGION ID(ViajeController_AgregarParada_POST_body) ENABLED START*/
        // Seguridad: el viaje y las actividades tienen que ser del usuario.
        if (!await this.EsMiViajeAsync(p_oid)) return Forbid();
        foreach (var actividadId in p_paradas_oid)
            if (!await this.EsMiActividadAsync(actividadId)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _viajeService.AgregarParadaAsync(p_oid, p_paradas_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_AgregarParadaDestino_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> AgregarParadaDestino(int p_oid, IReadOnlyList<int> p_paradasDestino_oid)
    {
    /*PROTECTED REGION ID(ViajeController_AgregarParadaDestino_POST_body) ENABLED START*/
        // Seguridad: el viaje y las paradas tienen que ser del usuario.
        if (!await this.EsMiViajeAsync(p_oid)) return Forbid();
        foreach (var paradaId in p_paradasDestino_oid)
            if (!await this.EsMiParadaDestinoAsync(paradaId)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _viajeService.AgregarParadaDestinoAsync(p_oid, p_paradasDestino_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_CompartirConCliente_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> CompartirConCliente(int p_oid, IReadOnlyList<int> p_clientes_oid)
    {
    /*PROTECTED REGION ID(ViajeController_CompartirConCliente_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiViajeAsync(p_oid)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _viajeService.CompartirConClienteAsync(p_oid, p_clientes_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_DejarDeCompartirConCliente_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> DejarDeCompartirConCliente(int p_oid, IReadOnlyList<int> p_clientes_oid)
    {
    /*PROTECTED REGION ID(ViajeController_DejarDeCompartirConCliente_POST_body) ENABLED START*/
        // Seguridad: solo el propietario puede hacerlo.
        if (!await this.EsMiViajeAsync(p_oid)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _viajeService.DejarDeCompartirConClienteAsync(p_oid, p_clientes_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_AgregarResena_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> AgregarResena(int p_oid, IReadOnlyList<int> p_resenas_oid)
    {
    /*PROTECTED REGION ID(ViajeController_AgregarResena_POST_body) ENABLED START*/
        // Seguridad: solo se añaden reseñas propias a un viaje que se puede ver.
        if (!await this.PuedoVerViajeAsync(p_oid)) return Forbid();
        foreach (var resenaId in p_resenas_oid)
            if (!await this.EsMiResenaAsync(resenaId)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _viajeService.AgregarResenaAsync(p_oid, p_resenas_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_AsignarCarpeta_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> AsignarCarpeta(int p_oid, int p_carpeta_oid)
    {
    /*PROTECTED REGION ID(ViajeController_AsignarCarpeta_POST_body) ENABLED START*/
        // Seguridad: el viaje y la carpeta tienen que ser del usuario.
        if (!await this.EsMiViajeAsync(p_oid) || !await this.EsMiCarpetaAsync(p_carpeta_oid)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _viajeService.AsignarCarpetaAsync(p_oid, p_carpeta_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /*PROTECTED REGION ID(ViajeController_AsignarCollage_POST_attributes) START*/
    /*PROTECTED REGION END*/
    public async Task<IActionResult> AsignarCollage(int p_oid, int p_collage_oid)
    {
    /*PROTECTED REGION ID(ViajeController_AsignarCollage_POST_body) ENABLED START*/
        // Seguridad: el viaje y el collage tienen que ser del usuario.
        if (!await this.EsMiViajeAsync(p_oid) || !await this.EsMiCollageAsync(p_collage_oid)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _viajeService.AsignarCollageAsync(p_oid, p_collage_oid);
        return NoContent();
    /*PROTECTED REGION END*/
    }

    /*PROTECTED REGION ID(ViajeController_method_LoadFormOptionsAsync_DSMOdyssWebViewModelsViajeViewModel) ENABLED START*/
    private async Task LoadFormOptionsAsync(ViajeViewModel model)
    {
        await using var unitOfWork = _formUnitOfWorkFactory.Create();
        await LoadFormOptionsAsync(model, unitOfWork);
    }
    /*PROTECTED REGION END*/

    /*PROTECTED REGION ID(ViajeController_method_LoadFormOptionsAsync_DSMOdyssWebViewModelsViajeViewModel_DSMOdyssApplicationAbstractionsIUnitOfWork) ENABLED START*/
    private async Task LoadFormOptionsAsync(ViajeViewModel model, DSM_Odyss.Application.Abstractions.IUnitOfWork unitOfWork)
    {
        var clientId = int.TryParse(User.Identity?.Name, out var currentClientId) ? currentClientId : 0;
        var client = clientId > 0 ? await unitOfWork.ClienteRepository.ReadAsync(clientId) : null;
        var ownedFolderIds = client?.Viajes
            .Where(viaje => viaje.Carpetas is not null)
            .Select(viaje => viaje.Carpetas!.Id)
            .ToHashSet() ?? new HashSet<int>();

        var options0 = (await unitOfWork.CarpetaRepository.ReadAllAsync())
            .Where(item => ownedFolderIds.Contains(item.Id))
            .Select(item => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = item.Id.ToString(), Text = item.Nombre ?? string.Empty }).ToList();
        var options1 = (await unitOfWork.CollageRepository.ReadAllAsync())
            .Select(item => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = item.Id.ToString(),
                Text = $"Collage #{item.Id} ({item.FechaCreacion:yyyy-MM-dd})"
            }).ToList();
        // Catálogo de destinos ordenado por país y ciudad, agrupado por país (optgroup).
        // Se excluyen los datos de ejemplo que genera HARIA ("Sample ...").
        var gruposPais = new Dictionary<string, Microsoft.AspNetCore.Mvc.Rendering.SelectListGroup>(StringComparer.OrdinalIgnoreCase);
        var optionsDestinos = (await unitOfWork.DestinoRepository.ReadAllAsync())
            .Where(item => !(item.Pais ?? string.Empty).StartsWith("Sample", StringComparison.OrdinalIgnoreCase)
                        && !(item.Ciudad ?? string.Empty).StartsWith("Sample", StringComparison.OrdinalIgnoreCase))
            .OrderBy(item => item.Pais, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(item => item.Ciudad, StringComparer.CurrentCultureIgnoreCase)
            .Select(item =>
            {
                var pais = string.IsNullOrWhiteSpace(item.Pais) ? "Sin especificar" : item.Pais.Trim();
                if (!gruposPais.TryGetValue(pais, out var grupo))
                    gruposPais[pais] = grupo = new Microsoft.AspNetCore.Mvc.Rendering.SelectListGroup { Name = pais };
                return new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = item.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(item.Ciudad) ? pais : item.Ciudad.Trim(),
                    Group = grupo
                };
            }).ToList();

        model.CarpetasOptions = options0;
        model.CollagesOptions = options1;
        model.DestinosCatalogoOptions = optionsDestinos;
    }

    private static async Task<bool> IsOwnerOfTripAsync(
        DSM_Odyss.Application.Abstractions.IUnitOfWork unitOfWork,
        int viajeId,
        int clientId)
    {
        var client = await unitOfWork.ClienteRepository.ReadAsync(clientId);
        return client?.Viajes.Any(viaje => viaje.Id == viajeId) == true;
    }

    private static async Task<bool> IsOwnerOfCarpetaAsync(
        DSM_Odyss.Application.Abstractions.IUnitOfWork unitOfWork,
        int carpetaId,
        int clientId)
    {
        var client = await unitOfWork.ClienteRepository.ReadAsync(clientId);
        return client?.Viajes.Any(viaje => viaje.Carpetas?.Id == carpetaId) == true;
    }
    /*PROTECTED REGION END*/
}