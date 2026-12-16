using DSM_Odyss.Application.Services;
using DSM_Odyss.Application.UseCases.Checklist;
using DSM_Odyss.Application.UseCases.Estadisticas;
using DSM_Odyss.Application.UseCases.Viaje;
using DSM_Odyss.Domain.Entities;

using DSM_Odyss.Domain.Enums;
using DSM_Odyss.Infrastructure;
using DSM_Odyss.Infrastructure.Repositories;
using DSM_Odyss.Infrastructure.Security;
using Microsoft.Extensions.Logging;

/*PROTECTED REGION ID(seedDataUsings) ENABLED START*/
// Add custom usings here.
/*PROTECTED REGION END*/

namespace InitializeDB;

public static class SeedData
{
    public static async Task InitializeDataAsync(NHibernate.Cfg.Configuration cfg, ILoggerFactory? loggerFactory = null)
    {
        try
        {
            using var unitOfWorkFactory = new UnitOfWorkFactory(cfg, loggerFactory);

            // TODO: No seed generated for Cliente; one or more New arguments reference classes that were not seeded yet.

            // TODO: No seed generated for Estadisticas; one or more New arguments reference classes that were not seeded yet.

            // TODO: No seed generated for Viaje; one or more New arguments reference classes that were not seeded yet.

            // TODO: Set required relationship ParadaActividad.Viaje manually; it could not be ordered automatically.
            // TODO: No seed generated for ParadaActividad; one or more New arguments reference classes that were not seeded yet.

            var ubicacionService = new UbicacionService(unitOfWorkFactory);
            var sampleUbicacion = await ubicacionService.CrearUbicacionAsync("Sample Ubicacion Nombre", 6.5, 6.5);
            var sampleUbicacionReadBack = await ubicacionService.LeerUbicacionOIDAsync(sampleUbicacion.Id);
            Ensure(sampleUbicacionReadBack is not null, "Ubicacion read by OID returns the generated entity.");
            var sampleUbicacionReadAll = await ubicacionService.LeerTodasUbicacionesAsync();
            Ensure(sampleUbicacionReadAll.Count > 0, "Ubicacion read all returns generated data.");
            var sampleUbicacionConNombreResult = await ubicacionService.ConNombreAsync("Sample Ubicacion Nombre");
            Ensure(sampleUbicacionConNombreResult is not null, "Ubicacion.conNombre filter executes.");
            await ubicacionService.ModificarUbicacionAsync(sampleUbicacion.Id, "Sample Ubicacion Nombre", 6.5, 6.5);
            Ensure(await ubicacionService.LeerUbicacionOIDAsync(sampleUbicacion.Id) is not null, "Ubicacion modify keeps the entity readable.");

            var destinoService = new DestinoService(unitOfWorkFactory);
            var sampleDestino = await destinoService.CrearDestinoAsync("Sample Destino Pais");
            var sampleDestinoReadBack = await destinoService.LeerDestinoOIDAsync(sampleDestino.Id);
            Ensure(sampleDestinoReadBack is not null, "Destino read by OID returns the generated entity.");
            var sampleDestinoReadAll = await destinoService.LeerTodasDestinosAsync();
            Ensure(sampleDestinoReadAll.Count > 0, "Destino read all returns generated data.");
            var sampleDestinoPorPaisResult = await destinoService.PorPaisAsync("Sample Destino Pais");
            Ensure(sampleDestinoPorPaisResult is not null, "Destino.porPais filter executes.");
            await destinoService.ModificarDestinoAsync(sampleDestino.Id, "Sample Destino Pais");
            Ensure(await destinoService.LeerDestinoOIDAsync(sampleDestino.Id) is not null, "Destino modify keeps the entity readable.");

            // TODO: No seed generated for Carpeta; one or more New arguments reference classes that were not seeded yet.

            // TODO: No seed generated for Multimedia; one or more New arguments reference classes that were not seeded yet.

            // TODO: No seed generated for Collage; one or more New arguments reference classes that were not seeded yet.
            // Checklists y recordatorios pertenecen a un cliente: creamos uno de ejemplo.
            var clienteService = new ClienteService(unitOfWorkFactory);
            var sampleCliente = await clienteService.CrearClienteAsync("sample_cliente", "Sample1234!", "Sample", "Cliente", "sample@example.com", new DateTime(2000, 1, 1), CanalNotificacion.email, true);
            var recordatorioService = new RecordatorioService(unitOfWorkFactory);
            var sampleRecordatorio = await recordatorioService.CrearRecordatorioAsync("Sample Recordatorio Titulo", "Sample Recordatorio Detalles", new DateTime(2026, 1, 11), new DateTime(2026, 1, 11, 9, 0, 0), TipoAviso.notificacion, true, sampleCliente.Id);
            var sampleRecordatorioReadBack = await recordatorioService.LeerRecordatorioOIDAsync(sampleRecordatorio.Id);
            Ensure(sampleRecordatorioReadBack is not null, "Recordatorio read by OID returns the generated entity.");
            var sampleRecordatorioReadAll = await recordatorioService.LeerTodosRecordatoriosAsync();
            Ensure(sampleRecordatorioReadAll.Count > 0, "Recordatorio read all returns generated data.");
            var sampleRecordatorioPendientesResult = await recordatorioService.PendientesAsync();
            Ensure(sampleRecordatorioPendientesResult is not null, "Recordatorio.pendientes filter executes.");
            await recordatorioService.ModificarRecordatorioAsync(sampleRecordatorio.Id, "Sample Recordatorio Titulo", "Sample Recordatorio Detalles", new DateTime(2026, 1, 11), new DateTime(2026, 1, 11, 9, 0, 0), TipoAviso.notificacion, true);
            Ensure(await recordatorioService.LeerRecordatorioOIDAsync(sampleRecordatorio.Id) is not null, "Recordatorio modify keeps the entity readable.");

            var checklistService = new ChecklistService(unitOfWorkFactory);
            var sampleChecklist = await checklistService.CrearChecklistAsync("Sample Checklist Nombre", sampleCliente.Id);
            var sampleChecklistReadBack = await checklistService.LeerChecklistOIDAsync(sampleChecklist.Id);
            Ensure(sampleChecklistReadBack is not null, "Checklist read by OID returns the generated entity.");
            var sampleChecklistReadAll = await checklistService.LeerTodosChecklistsAsync();
            Ensure(sampleChecklistReadAll.Count > 0, "Checklist read all returns generated data.");
            var sampleChecklistConTareasResult = await checklistService.ConTareasAsync();
            Ensure(sampleChecklistConTareasResult is not null, "Checklist.conTareas filter executes.");
            await checklistService.ModificarChecklistAsync(sampleChecklist.Id, "Sample Checklist Nombre");
            Ensure(await checklistService.LeerChecklistOIDAsync(sampleChecklist.Id) is not null, "Checklist modify keeps the entity readable.");

            var tareaService = new TareaService(unitOfWorkFactory);
            var sampleTarea = await tareaService.CrearTareaAsync("Sample Tarea Descripcion", true, sampleChecklist.Id);
            var sampleTareaReadBack = await tareaService.LeerTareaOIDAsync(sampleTarea.Id);
            Ensure(sampleTareaReadBack is not null, "Tarea read by OID returns the generated entity.");
            var sampleTareaReadAll = await tareaService.LeerTodasTareasAsync();
            Ensure(sampleTareaReadAll.Count > 0, "Tarea read all returns generated data.");
            var sampleTareaPorEstadoResult = await tareaService.PorEstadoAsync(true);
            Ensure(sampleTareaPorEstadoResult is not null, "Tarea.porEstado filter executes.");
            await tareaService.ModificarTareaAsync(sampleTarea.Id, "Sample Tarea Descripcion", true, sampleChecklist.Id);
            Ensure(await tareaService.LeerTareaOIDAsync(sampleTarea.Id) is not null, "Tarea modify keeps the entity readable.");

            // TODO: No seed generated for Resena; one or more New arguments reference classes that were not seeded yet.

            // TODO: Set required relationship ParadaDestino.Viaje manually; it could not be ordered automatically.
            // TODO: No seed generated for ParadaDestino; one or more New arguments reference classes that were not seeded yet.

            await recordatorioService.AsignarTareaAsync(sampleRecordatorio.Id, sampleTarea.Id);
            Ensure(sampleRecordatorio.Tarea?.Equals(sampleTarea) == true, "Recordatorio.asignarTarea relates Recordatorio and Tarea.");
            await checklistService.AgregarTareaAsync(sampleChecklist.Id, new[] { sampleTarea.Id });
            Ensure(sampleChecklist.Tareas.Contains(sampleTarea), "Checklist.agregarTarea relates Checklist and Tarea.");

            await recordatorioService.DesasignarTareaAsync(sampleRecordatorio.Id, sampleTarea.Id);
            Ensure(sampleRecordatorio.Tarea is null, "Recordatorio.desasignarTarea removes the relation between Recordatorio and Tarea.");

            // Por indicación del profesor, los borrados de limpieza quedan comentados
            // para que la base de datos conserve los datos de inicio.
            // await ubicacionService.BorrarUbicacionAsync(sampleUbicacion.Id);
            // await destinoService.BorrarDestinoAsync(sampleDestino.Id);
            // await recordatorioService.BorrarRecordatorioAsync(sampleRecordatorio.Id);
            // await tareaService.BorrarTareaAsync(sampleTarea.Id);
            // await checklistService.BorrarChecklistAsync(sampleChecklist.Id);
            // await clienteService.BorrarClienteAsync(sampleCliente.Id);

            // Como ya no se borra nada, estas comprobaciones de "tabla vacía" fallarían: también comentadas.
            // Ensure((await ubicacionService.LeerTodasUbicacionesAsync()).Count == 0, "Ubicacion seed cleanup completed.");
            // Ensure((await destinoService.LeerTodasDestinosAsync()).Count == 0, "Destino seed cleanup completed.");
            // Ensure((await recordatorioService.LeerTodosRecordatoriosAsync()).Count == 0, "Recordatorio seed cleanup completed.");
            // Ensure((await checklistService.LeerTodosChecklistsAsync()).Count == 0, "Checklist seed cleanup completed.");
            // Ensure((await tareaService.LeerTodasTareasAsync()).Count == 0, "Tarea seed cleanup completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException ?? ex);
            throw;
        }
    }

    public static async Task InitializeDataManualAsync(NHibernate.Cfg.Configuration cfg, ILoggerFactory? loggerFactory = null)
    {
        try
        {
            using var unitOfWorkFactory = new UnitOfWorkFactory(cfg, loggerFactory);

            /*PROTECTED REGION ID(initializeDataManual) ENABLED START*/
            // =====================================================================
            //  DATOS DE INICIO DE ODYSS
            //  Todos los usuarios tienen la contraseña: Odyss1234!
            //  Clientes: aitana, juana, trinity, alex · Administrador: admin
            // =====================================================================
            await using var uow = unitOfWorkFactory.Create();

            var clienteService = new ClienteService(uow);
            var viajeService = new ViajeService(uow);
            var destinoService = new DestinoService(uow);
            var paradaDestinoService = new ParadaDestinoService(uow);
            var paradaActividadService = new ParadaActividadService(uow);
            var carpetaService = new CarpetaService(uow);
            var resenaService = new ResenaService(uow);
            var checklistService = new ChecklistService(uow);
            var tareaService = new TareaService(uow);
            var recordatorioService = new RecordatorioService(uow);

            // ---------- 1. Usuarios ----------
            const string password = "Odyss1234!";
            var aitana = await clienteService.CrearClienteAsync("aitana", password, "Aitana", "Vasco", "aitana@odyss.es", new DateTime(2003, 5, 14), CanalNotificacion.email, true);
            var juana = await clienteService.CrearClienteAsync("juana", password, "Juana", "Echeveste", "juana@odyss.es", new DateTime(2003, 9, 2), CanalNotificacion.email, true);
            var trinity = await clienteService.CrearClienteAsync("trinity", password, "Trinity", "Larsen", "trinity@odyss.es", new DateTime(2002, 12, 20), CanalNotificacion.sms, true);
            var alex = await clienteService.CrearClienteAsync("alex", password, "Alex", "Punzano", "alex@odyss.es", new DateTime(2003, 2, 8), CanalNotificacion.email, false);
            Ensure((await clienteService.LeerTodosClientesAsync()).Count >= 4, "Seed: usuarios creados.");

            // Rol Administrador (clase Administrador <User>): un usuario con contraseña conocida.
            var administradorService = new AdministradorService(uow);
            await administradorService.CrearAdministradorAsync("admin", password, "Equipo Odyss", "admin@odyss.es");
            Ensure((await administradorService.LeerTodosAdministradoresAsync()).Count >= 1, "Seed: administrador creado.");

            // ---------- 2. Ayudantes ----------
            // Reutiliza un destino si ya existe (mismo país y ciudad).
            var destinosCreados = new Dictionary<string, int>();
            async Task<int> DestinoAsync(string pais, string ciudad)
            {
                var clave = $"{pais}|{ciudad}";
                if (destinosCreados.TryGetValue(clave, out var idExistente)) return idExistente;

                var destino = await destinoService.CrearDestinoAsync(pais);
                destino.Ciudad = ciudad;   // CrearDestino solo recibe el país
                await destinoService.ModifierDestinoDefaultAsync(destino);
                destinosCreados[clave] = destino.Id;
                return destino.Id;
            }

            // Crea un viaje con sus destinos (etapas), actividades y carpeta de fotos.
            // Las etapas van seguidas: la salida de una es la llegada de la siguiente.
            async Task<(Viaje Viaje, Carpeta Carpeta)> ViajeAsync(
                Cliente autor, string titulo, DateTime inicio, bool esPublico, float presupuesto,
                TipoViaje tipo, EstadoViaje estado,
                (string Pais, string Ciudad, int Dias)[] etapas,
                (string Nombre, int Dia, string Hora, string? Detalles, int Etapa)[] actividades)
            {
                var fin = inicio.AddDays(etapas.Sum(e => e.Dias));
                var viaje = await viajeService.CrearViajeDeClienteAsync(titulo, inicio, fin, esPublico, presupuesto, tipo, estado, autor.Id);

                var paradas = new List<ParadaDestino>();
                var llegada = inicio;
                var orden = 1;
                foreach (var etapa in etapas)
                {
                    var salida = llegada.AddDays(etapa.Dias);
                    var destinoId = await DestinoAsync(etapa.Pais, etapa.Ciudad);
                    paradas.Add(await paradaDestinoService.CrearParadaDestinoValidadaAsync(orden++, llegada, salida, viaje.Id, destinoId));
                    llegada = salida;
                }

                foreach (var act in actividades)
                {
                    var horario = inicio.Date.AddDays(act.Dia - 1).Add(TimeSpan.Parse(act.Hora));
                    // En un viaje finalizado todas están hechas; en uno en curso, las de días ya pasados.
                    var completada = estado == EstadoViaje.finalizado
                        || (estado == EstadoViaje.enCurso && horario < DateTime.Now);
                    var actividad = await paradaActividadService.CrearParadaActividadAsync(
                        act.Nombre, act.Dia, horario, completada, viaje.Id);
                    actividad.Detalles = act.Detalles;
                    actividad.ParadaDestino = paradas[act.Etapa];
                    await uow.ParadaActividadRepository.SaveAsync(actividad);
                }

                var carpeta = await carpetaService.CrearCarpetaDeViajeAsync($"Fotos de {titulo}", viaje.Id);
                return (viaje, carpeta);
            }

            // Crea una reseña y la enlaza a su viaje y a su autor (CrearResena no lo hace).
            async Task ResenaAsync(Cliente autor, Viaje viaje, int puntuacion, string comentario, DateTime fecha)
            {
                var resena = await resenaService.CrearResenaAsync(comentario, fecha, puntuacion, viaje.Id, autor.Id);
                viaje.Resenas.Add(resena);
                autor.Resenas.Add(resena);
                await uow.ViajeRepository.SaveAsync(viaje);
                await uow.ClienteRepository.SaveAsync(autor);
            }

            // Crea un checklist con sus tareas (true = hecha).
            async Task ChecklistAsync(Cliente propietario, string nombre, params (string Descripcion, bool Hecha)[] tareas)
            {
                var checklist = await checklistService.CrearChecklistDeClienteAsync(nombre, propietario.Id);
                foreach (var tarea in tareas)
                    await tareaService.CrearTareaEnChecklistAsync(tarea.Descripcion, tarea.Hecha, checklist.Id);
            }

            // Comparte la carpeta de un viaje (como hace CarpetaController.ActualizarPermiso).
            async Task CompartirCarpetaAsync(Carpeta carpeta, Cliente con)
            {
                carpeta.CompartidoCon.Add(con);
                con.CarpetasCompartidas.Add(carpeta);
                await uow.CarpetaRepository.SaveAsync(carpeta);
            }

            // ---------- 3. Viajes ----------
            // ===== aitana =====
            var italia = await ViajeAsync(aitana, "Ruta por Italia", new DateTime(2026, 4, 10), true, 1200f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Italia", "Roma", 3), ("Italia", "Florencia", 2) },
                new[]
                {
                    ("Coliseo y Foro Romano", 1, "10:00", (string?)"Entradas compradas online", 0),
                    ("Fontana di Trevi", 1, "19:00", (string?)"Tirar la moneda de espaldas", 0),
                    ("Museos Vaticanos", 2, "09:30", (string?)null, 0),
                    ("Trastévere de tapas", 3, "20:30", (string?)null, 0),
                    ("Galería Uffizi", 4, "11:00", (string?)"Reservar con antelación", 1),
                    ("Atardecer en Piazzale Michelangelo", 5, "19:30", (string?)null, 1)
                });

            var lisboa = await ViajeAsync(aitana, "Escapada a Lisboa", new DateTime(2027, 2, 12), false, 450f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Portugal", "Lisboa", 3) },
                new[]
                {
                    ("Tranvía 28 por Alfama", 1, "11:00", (string?)null, 0),
                    ("Pasteles de Belém", 2, "10:00", (string?)"Ir temprano para evitar la cola", 0),
                    ("Mirador de Santa Luzia", 2, "19:00", (string?)null, 0)
                });

            var noruega = await ViajeAsync(aitana, "Fiordos de Noruega", new DateTime(2026, 8, 3), true, 2100f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Noruega", "Bergen", 3), ("Noruega", "Geiranger", 2), ("Noruega", "Oslo", 2) },
                new[]
                {
                    ("Barrio de Bryggen", 1, "11:00", (string?)null, 0),
                    ("Funicular al monte Fløyen", 2, "10:00", (string?)"Mejor a primera hora", 0),
                    ("Crucero por el fiordo de Geiranger", 4, "09:00", (string?)"Llevar chubasquero", 1),
                    ("Mirador de Dalsnibba", 5, "17:00", (string?)null, 1),
                    ("Ópera de Oslo", 6, "12:00", (string?)"Subir al tejado", 2)
                });

            var londres = await ViajeAsync(aitana, "Escapada a Londres", new DateTime(2027, 4, 8), false, 800f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Reino Unido", "Londres", 4) },
                new[]
                {
                    ("Museo Británico", 1, "10:00", (string?)"Entrada gratuita", 0),
                    ("Musical en el West End", 2, "19:30", (string?)"Comprar entradas antes", 0),
                    ("Mercado de Camden", 3, "12:00", (string?)null, 0)
                });

            // ===== juana =====
            var japon = await ViajeAsync(juana, "Japón en primavera", new DateTime(2026, 3, 25), true, 2500f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Japón", "Tokio", 4), ("Japón", "Kioto", 3) },
                new[]
                {
                    ("Cruce de Shibuya", 1, "18:00", (string?)null, 0),
                    ("Templo Senso-ji", 2, "09:00", (string?)null, 0),
                    ("Hanami en el parque Ueno", 3, "11:00", (string?)"Llevar algo para picar", 0),
                    ("Fushimi Inari", 5, "08:00", (string?)"Subir hasta arriba", 1),
                    ("Bosque de bambú de Arashiyama", 6, "10:00", (string?)null, 1)
                });

            var valencia = await ViajeAsync(juana, "Fin de semana en Valencia", new DateTime(2026, 6, 19), false, 200f,
                TipoViaje.familiar, EstadoViaje.finalizado,
                new[] { ("España", "Valencia", 2) },
                new[]
                {
                    ("Ciudad de las Artes y las Ciencias", 1, "10:30", (string?)null, 0),
                    ("Paella en la Malvarrosa", 1, "14:00", (string?)null, 0)
                });

            var marruecos = await ViajeAsync(juana, "Ruta por Marruecos", new DateTime(2025, 10, 10), true, 950f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Marruecos", "Marrakech", 3), ("Marruecos", "Merzouga", 2), ("Marruecos", "Fez", 2) },
                new[]
                {
                    ("Plaza Jemaa el-Fna", 1, "19:00", (string?)null, 0),
                    ("Jardín Majorelle", 2, "10:00", (string?)null, 0),
                    ("Noche en el desierto en jaima", 4, "18:00", (string?)"Paseo en dromedario al atardecer", 1),
                    ("Curtidurías de Chouara", 6, "11:00", (string?)"Te dan hojas de menta para el olor", 2)
                });

            var grecia = await ViajeAsync(juana, "Grecia: Atenas y Santorini", new DateTime(2026, 9, 5), true, 1400f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Grecia", "Atenas", 3), ("Grecia", "Santorini", 4) },
                new[]
                {
                    ("Acrópolis y Partenón", 1, "09:00", (string?)"Ir pronto por el calor", 0),
                    ("Barrio de Plaka", 2, "20:00", (string?)null, 0),
                    ("Atardecer en Oia", 5, "19:30", (string?)"Llegar una hora antes", 1),
                    ("Playa Roja", 6, "11:00", (string?)null, 1)
                });

            // ===== trinity =====
            var francia = await ViajeAsync(trinity, "Interrail por Francia", new DateTime(2025, 7, 1), true, 900f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Francia", "París", 4), ("Francia", "Lyon", 2) },
                new[]
                {
                    ("Torre Eiffel", 1, "20:00", (string?)null, 0),
                    ("Museo del Louvre", 2, "09:00", (string?)"Entrada por la pirámide", 0),
                    ("Montmartre y Sacré-Cœur", 3, "17:00", (string?)null, 0),
                    ("Vieux Lyon", 5, "11:00", (string?)null, 1)
                });

            // Viaje en curso: empieza unos días antes de crear la base de datos.
            var inicioIslandia = DateTime.Today.AddDays(-3);
            var islandia = await ViajeAsync(trinity, "Islandia en autocaravana", inicioIslandia, true, 1800f,
                TipoViaje.ocio, EstadoViaje.enCurso,
                new[] { ("Islandia", "Reikiavik", 2), ("Islandia", "Vík", 2), ("Islandia", "Akureyri", 3) },
                new[]
                {
                    ("Laguna Azul", 1, "16:00", (string?)null, 0),
                    ("Círculo Dorado", 2, "09:00", (string?)"Géiser, Gullfoss y Þingvellir", 0),
                    ("Playa de arena negra", 3, "12:00", (string?)"Cuidado con las olas", 1),
                    ("Auroras boreales", 6, "23:00", (string?)"Mirar la previsión de auroras", 2)
                });

            var pragaViena = await ViajeAsync(trinity, "Praga y Viena", new DateTime(2027, 5, 1), false, 700f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Chequia", "Praga", 3), ("Austria", "Viena", 2) },
                new[]
                {
                    ("Puente de Carlos", 1, "08:00", (string?)"Antes de que lleguen los grupos", 0),
                    ("Reloj astronómico", 2, "12:00", (string?)null, 0),
                    ("Palacio de Schönbrunn", 4, "10:00", (string?)null, 1)
                });

            // ===== alex =====
            var eeuu = await ViajeAsync(alex, "Costa Oeste de EE. UU.", new DateTime(2026, 7, 15), true, 3200f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Estados Unidos", "Los Ángeles", 4), ("Estados Unidos", "San Francisco", 3) },
                new[]
                {
                    ("Paseo de la Fama", 1, "12:00", (string?)null, 0),
                    ("Muelle de Santa Mónica", 2, "18:00", (string?)null, 0),
                    ("Puente Golden Gate en bici", 5, "10:00", (string?)null, 1),
                    ("Alcatraz", 6, "09:00", (string?)"Billetes del ferry reservados", 1)
                });

            var berlin = await ViajeAsync(alex, "Congreso en Berlín", new DateTime(2027, 3, 3), false, 700f,
                TipoViaje.trabajo, EstadoViaje.planificado,
                new[] { ("Alemania", "Berlín", 3) },
                new[]
                {
                    ("Ponencia", 2, "10:00", (string?)"Llevar el portátil", 0),
                    ("Puerta de Brandeburgo", 3, "18:00", (string?)null, 0)
                });

            var nuevaYork = await ViajeAsync(alex, "Nueva York en Navidad", new DateTime(2026, 12, 20), true, 2600f,
                TipoViaje.familiar, EstadoViaje.planificado,
                new[] { ("Estados Unidos", "Nueva York", 6) },
                new[]
                {
                    ("Patinar en el Rockefeller Center", 1, "18:00", (string?)null, 0),
                    ("Central Park", 2, "11:00", (string?)null, 0),
                    ("Mirador del Top of the Rock", 3, "17:00", (string?)"Reservar al atardecer", 0),
                    ("Cena de Nochebuena", 5, "21:00", (string?)null, 0)
                });

            var amsterdam = await ViajeAsync(alex, "Escapada a Ámsterdam", new DateTime(2026, 2, 14), true, 600f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Países Bajos", "Ámsterdam", 3) },
                new[]
                {
                    ("Paseo en barco por los canales", 1, "16:00", (string?)null, 0),
                    ("Museo Van Gogh", 2, "10:00", (string?)"Entradas con hora", 0),
                    ("Casa de Ana Frank", 3, "09:00", (string?)null, 0)
                });

            Ensure((await viajeService.LeerTodosViajesAsync()).Count >= 15, "Seed: viajes iniciales creados.");

            // ---------- 4. Reseñas cruzadas (solo en viajes públicos de otros usuarios) ----------
            await ResenaAsync(juana, italia.Viaje, 5, "¡Itinerario perfecto! Me lo apunto para el verano.", new DateTime(2026, 5, 2));
            await ResenaAsync(trinity, italia.Viaje, 4, "Muy completo, aunque yo añadiría un día en Pisa.", new DateTime(2026, 5, 10));
            await ResenaAsync(alex, italia.Viaje, 5, "Roma en tres días bien aprovechados.", new DateTime(2026, 5, 18));

            await ResenaAsync(trinity, noruega.Viaje, 5, "Los fiordos son increíbles, qué buena ruta.", new DateTime(2026, 8, 25));
            await ResenaAsync(juana, noruega.Viaje, 4, "Precioso, aunque caro. Buen presupuesto.", new DateTime(2026, 9, 1));

            await ResenaAsync(aitana, japon.Viaje, 5, "Qué fotos más bonitas de los cerezos.", new DateTime(2026, 4, 20));
            await ResenaAsync(alex, japon.Viaje, 4, "Muy buen ritmo de viaje.", new DateTime(2026, 4, 22));

            await ResenaAsync(aitana, marruecos.Viaje, 5, "La noche en el desierto tiene que ser mágica.", new DateTime(2025, 11, 2));
            await ResenaAsync(trinity, marruecos.Viaje, 4, "Muy buena ruta, Fez me encantó.", new DateTime(2025, 11, 15));

            await ResenaAsync(alex, grecia.Viaje, 5, "El atardecer de Oia, de lo mejor.", new DateTime(2026, 9, 28));
            await ResenaAsync(aitana, grecia.Viaje, 4, "Santorini precioso, pero muchísima gente.", new DateTime(2026, 10, 3));
            await ResenaAsync(trinity, grecia.Viaje, 5, "Me lo guardo para el año que viene.", new DateTime(2026, 10, 12));

            await ResenaAsync(alex, francia.Viaje, 4, "El Interrail es la mejor forma de verlo todo.", new DateTime(2025, 8, 3));
            await ResenaAsync(juana, francia.Viaje, 3, "Bien, aunque París se queda corto en cuatro días.", new DateTime(2025, 8, 20));

            await ResenaAsync(aitana, islandia.Viaje, 5, "¡Qué envidia! Espero ver fotos de las auroras.", DateTime.Today.AddDays(-1));

            await ResenaAsync(aitana, eeuu.Viaje, 3, "Mucho coche, pero merece la pena.", new DateTime(2026, 8, 12));
            await ResenaAsync(juana, eeuu.Viaje, 5, "¡San Francisco es una pasada!", new DateTime(2026, 8, 15));

            await ResenaAsync(trinity, amsterdam.Viaje, 4, "Ideal para un fin de semana largo.", new DateTime(2026, 3, 1));
            await ResenaAsync(juana, amsterdam.Viaje, 5, "Los canales de noche son preciosos.", new DateTime(2026, 3, 4));

            // ---------- 5. Compartir ----------
            // CU-12: viajes privados compartidos con otros usuarios.
            await viajeService.CompartirItinerarioAsync(lisboa.Viaje.Id, juana.Id);
            await viajeService.CompartirItinerarioAsync(londres.Viaje.Id, trinity.Id);
            await viajeService.CompartirItinerarioAsync(pragaViena.Viaje.Id, aitana.Id);
            await viajeService.CompartirItinerarioAsync(berlin.Viaje.Id, juana.Id);

            // RF-09: contactos con alias (cada usuario ve a los demás con el nombre que él elige)
            await clienteService.AgregarContactoAsync(juana.Id, aitana.Id, "Prima");
            await clienteService.AgregarContactoAsync(juana.Id, trinity.Id, "Compañera de piso");
            await clienteService.AgregarContactoAsync(juana.Id, alex.Id, "Compañero de viaje");
            await clienteService.AgregarContactoAsync(aitana.Id, juana.Id, "Prima Juana");
            await clienteService.AgregarContactoAsync(alex.Id, trinity.Id, "Hermana");

            // CU-13: carpetas compartidas.
            await CompartirCarpetaAsync(italia.Carpeta, juana);
            await CompartirCarpetaAsync(japon.Carpeta, aitana);
            await CompartirCarpetaAsync(islandia.Carpeta, alex);

            // ---------- 6. Checklists con tareas ----------
            await ChecklistAsync(aitana, "Equipaje Lisboa",
                ("DNI y tarjeta sanitaria", true), ("Cargador del móvil", false), ("Chubasquero", false));
            await ChecklistAsync(aitana, "Antes de ir a Londres",
                ("Pasaporte en vigor", true), ("Adaptador de enchufe", false), ("Libras en efectivo", false), ("Tarjeta Oyster", false));

            await ChecklistAsync(juana, "Bolsa de playa",
                ("Crema solar", false), ("Toalla", false), ("Gafas de sol", true));
            await ChecklistAsync(juana, "Botiquín de viaje",
                ("Ibuprofeno", true), ("Tiritas", true), ("Pastillas para el mareo", false));

            await ChecklistAsync(trinity, "Autocaravana Islandia",
                ("Recoger la autocaravana", true), ("Comprar comida para 7 días", true), ("Descargar mapas sin conexión", true), ("Llenar el depósito de agua", false));
            await ChecklistAsync(trinity, "Ropa de abrigo",
                ("Chaqueta impermeable", true), ("Guantes y gorro", true), ("Botas de montaña", false));

            await ChecklistAsync(alex, "Documentos Berlín",
                ("Inscripción al congreso", true), ("Tarjeta de embarque", false));
            await ChecklistAsync(alex, "Compras Nueva York",
                ("Regalos de Navidad", false), ("Abrigo largo", false), ("Reservar cena de Nochebuena", true));

            // ---------- 7. Recordatorios ----------
            // Los vencidos y sin enviar se envían al abrir "Notificaciones y recordatorios" (CU-15).
            var hoy = DateTime.Today;
            var ayer = hoy.AddDays(-1);
            var semana = hoy.AddDays(7);

            await recordatorioService.CrearRecordatorioDeClienteAsync("Comprar billetes a Lisboa", "Mirar vuelos baratos", ayer, ayer.AddHours(10), TipoAviso.alarma, false, aitana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Renovar el pasaporte", string.Empty, semana, semana.AddHours(9), TipoAviso.notificacion, false, aitana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Entradas del musical en Londres", "Mirar precios en el West End", hoy.AddDays(14), hoy.AddDays(14).AddHours(20), TipoAviso.notificacion, false, aitana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Revisar el seguro de viaje", string.Empty, hoy.AddDays(-20), hoy.AddDays(-20).AddHours(12), TipoAviso.notificacion, true, aitana.Id);

            await recordatorioService.CrearRecordatorioDeClienteAsync("Revisar fotos de Japón", "Elegir las mejores para el collage", ayer, ayer.AddHours(20), TipoAviso.notificacion, true, juana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Planificar el próximo viaje", "¿Escocia o Irlanda?", semana, semana.AddHours(18), TipoAviso.notificacion, false, juana.Id);

            await recordatorioService.CrearRecordatorioDeClienteAsync("Devolver la autocaravana", "Antes de las 10:00 en Reikiavik", islandia.Viaje.FechaFin, islandia.Viaje.FechaFin.AddHours(9), TipoAviso.alarma, false, trinity.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Mirar la previsión de auroras", string.Empty, ayer, ayer.AddHours(21), TipoAviso.notificacion, false, trinity.Id);

            await recordatorioService.CrearRecordatorioDeClienteAsync("Reservar hotel en Berlín", "Cerca del recinto del congreso", semana, semana.AddHours(18), TipoAviso.notificacion, false, alex.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Facturar online el vuelo a Nueva York", string.Empty, new DateTime(2026, 12, 19), new DateTime(2026, 12, 19, 10, 0, 0), TipoAviso.alarma, false, alex.Id);

            // =====================================================================
            //  DATOS DE PRUEBA AMPLIADOS: 17 viajes por usuario, reseñas variadas
            //  (buenas y malas), todos los tipos y estados de viaje, más checklists,
            //  recordatorios, contactos y elementos compartidos.
            // =====================================================================

            // ---------- 10. Más viajes ----------
            // ===== aitana =====
            var s_granada = await ViajeAsync(aitana, "Puente en Granada", new DateTime(2025, 12, 5), true, 320f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("España", "Granada", 3) },
                new[]
                {
                    ("Alhambra y Generalife", 1, "10:00", (string?)"Entradas nominativas: llevar el DNI", 0),
                    ("Mirador de San Nicolás", 1, "18:30", (string?)null, 0),
                    ("Tapeo por el Albaicín", 2, "21:00", (string?)"Con cada caña te ponen una tapa", 0),
                    ("Baños árabes", 3, "11:00", (string?)null, 0)
                });

            var s_bruselas = await ViajeAsync(aitana, "Bruselas y Brujas", new DateTime(2024, 3, 8), true, 520f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Bélgica", "Bruselas", 2), ("Bélgica", "Brujas", 2) },
                new[]
                {
                    ("Grand Place", 1, "11:00", (string?)null, 0),
                    ("Atomium", 2, "10:00", (string?)null, 0),
                    ("Paseo en barca por los canales", 3, "12:00", (string?)null, 1),
                    ("Taller de chocolate", 4, "16:00", (string?)"Reservado para dos personas", 1)
                });

            var s_oporto = await ViajeAsync(aitana, "Congreso de educación en Oporto", new DateTime(2025, 5, 14), false, 380f,
                TipoViaje.trabajo, EstadoViaje.finalizado,
                new[] { ("Portugal", "Oporto", 3) },
                new[]
                {
                    ("Acreditación y ponencia inaugural", 1, "09:00", (string?)null, 0),
                    ("Presentar el póster", 2, "12:00", (string?)"Llevar el tubo con el póster", 0),
                    ("Cena en la Ribeira", 2, "21:00", (string?)null, 0),
                    ("Bodegas de Vila Nova de Gaia", 3, "17:00", (string?)null, 0)
                });

            var s_viena = await ViajeAsync(aitana, "Mercadillos navideños de Viena y Salzburgo", new DateTime(2024, 12, 6), true, 1100f,
                TipoViaje.familiar, EstadoViaje.finalizado,
                new[] { ("Austria", "Viena", 3), ("Austria", "Salzburgo", 2) },
                new[]
                {
                    ("Mercado de Navidad del Rathausplatz", 1, "18:00", (string?)"Probar el ponche", 0),
                    ("Ópera Estatal", 2, "19:30", (string?)"Entradas de pie, muy baratas", 0),
                    ("Casa natal de Mozart", 4, "11:00", (string?)null, 1),
                    ("Fortaleza de Hohensalzburg", 5, "10:00", (string?)null, 1)
                });

            var s_amalfi = await ViajeAsync(aitana, "Nápoles y la Costa Amalfitana", new DateTime(2025, 6, 20), true, 1450f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Italia", "Nápoles", 2), ("Italia", "Positano", 3) },
                new[]
                {
                    ("Pizza en el centro histórico", 1, "13:30", (string?)"Hay cola, pero merece la pena", 0),
                    ("Pompeya", 2, "09:00", (string?)null, 0),
                    ("Sendero de los Dioses", 3, "08:30", (string?)"Calzado cómodo y mucha agua", 1),
                    ("Barco a Capri", 4, "10:00", (string?)null, 1)
                });

            var s_budapest = await ViajeAsync(aitana, "Escapada a Budapest", new DateTime(2023, 10, 12), true, 410f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Hungría", "Budapest", 4) },
                new[]
                {
                    ("Baños Széchenyi", 1, "16:00", (string?)null, 0),
                    ("Parlamento", 2, "10:00", (string?)"Visita guiada en español", 0),
                    ("Bastión de los Pescadores", 2, "18:00", (string?)null, 0),
                    ("Bares en ruinas", 3, "22:00", (string?)null, 0),
                    ("Crucero nocturno por el Danubio", 4, "20:00", (string?)null, 0)
                });

            var s_sevilla = await ViajeAsync(aitana, "Semana Santa en Sevilla con mis padres", new DateTime(2025, 4, 13), false, 600f,
                TipoViaje.familiar, EstadoViaje.finalizado,
                new[] { ("España", "Sevilla", 3), ("España", "Córdoba", 1) },
                new[]
                {
                    ("Real Alcázar", 1, "10:00", (string?)null, 0),
                    ("Plaza de España", 1, "18:00", (string?)null, 0),
                    ("Ver una procesión", 2, "22:00", (string?)"Coger sitio con tiempo", 0),
                    ("Mezquita de Córdoba", 4, "10:00", (string?)null, 1)
                });

            var s_edimburgo = await ViajeAsync(aitana, "Edimburgo y las Highlands", new DateTime(2024, 8, 2), true, 1250f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Reino Unido", "Edimburgo", 3), ("Reino Unido", "Inverness", 3) },
                new[]
                {
                    ("Castillo de Edimburgo", 1, "10:00", (string?)null, 0),
                    ("Festival Fringe", 2, "19:00", (string?)"Mirar el programa el día antes", 0),
                    ("Subir a Arthur's Seat", 3, "08:00", (string?)null, 0),
                    ("Lago Ness", 4, "11:00", (string?)null, 1),
                    ("Isla de Skye", 5, "09:00", (string?)"Excursión de día completo", 1)
                });

            var s_rioja = await ViajeAsync(aitana, "Curso de cata en La Rioja", new DateTime(2026, 10, 16), true, 280f,
                TipoViaje.otro, EstadoViaje.finalizado,
                new[] { ("España", "Logroño", 2) },
                new[]
                {
                    ("Visita a bodega con cata", 1, "11:00", (string?)null, 0),
                    ("Pinchos en la calle Laurel", 1, "21:00", (string?)null, 0),
                    ("Curso de iniciación a la cata", 2, "10:00", (string?)"Dan diploma al final", 0)
                });

            var s_copenhague = await ViajeAsync(aitana, "Copenhague en bici", new DateTime(2026, 5, 28), true, 900f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Dinamarca", "Copenhague", 3) },
                new[]
                {
                    ("Nyhavn", 1, "12:00", (string?)null, 0),
                    ("Jardines de Tivoli", 1, "19:00", (string?)null, 0),
                    ("Ruta en bici por Christiania", 2, "10:00", (string?)"Alquiler de bici en el hotel", 0),
                    ("Castillo de Kronborg", 3, "11:00", (string?)null, 0)
                });

            var s_croacia = await ViajeAsync(aitana, "Croacia: Split y Dubrovnik", new DateTime(2027, 7, 3), true, 1300f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Croacia", "Split", 3), ("Croacia", "Dubrovnik", 3) },
                new[]
                {
                    ("Palacio de Diocleciano", 1, "10:00", (string?)null, 0),
                    ("Excursión a Hvar", 2, "09:00", (string?)"Reservar el catamarán", 0),
                    ("Murallas de Dubrovnik", 4, "08:30", (string?)"A primera hora, por el calor", 1),
                    ("Kayak al atardecer", 5, "18:00", (string?)null, 1)
                });

            var s_bolonia = await ViajeAsync(aitana, "Visita a Lucía en Bolonia", new DateTime(2023, 2, 17), false, 350f,
                TipoViaje.otro, EstadoViaje.finalizado,
                new[] { ("Italia", "Bolonia", 4) },
                new[]
                {
                    ("Torre Asinelli", 1, "11:00", (string?)"498 escalones", 0),
                    ("Clase de pasta fresca", 2, "17:00", (string?)null, 0),
                    ("Mercato di Mezzo", 3, "13:00", (string?)null, 0)
                });

            var s_tailandia = await ViajeAsync(aitana, "Viaje de fin de grado a Tailandia", new DateTime(2027, 6, 25), true, 1900f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Tailandia", "Bangkok", 4), ("Tailandia", "Chiang Mai", 3), ("Tailandia", "Phuket", 4) },
                new[]
                {
                    ("Gran Palacio", 1, "09:00", (string?)"Hombros y rodillas tapados", 0),
                    ("Mercado flotante", 3, "07:00", (string?)null, 0),
                    ("Santuario ético de elefantes", 6, "08:00", (string?)"Sin montar en ellos", 1),
                    ("Clase de cocina tailandesa", 7, "16:00", (string?)null, 1),
                    ("Islas Phi Phi", 9, "08:00", (string?)null, 2)
                });

            // ===== juana =====
            var s_vietnam = await ViajeAsync(juana, "Mochilera por Vietnam", new DateTime(2024, 7, 5), true, 1300f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Vietnam", "Hanói", 3), ("Vietnam", "Hoi An", 4), ("Vietnam", "Ho Chi Minh", 3) },
                new[]
                {
                    ("Comida callejera en el Barrio Antiguo", 1, "19:00", (string?)null, 0),
                    ("Crucero por la bahía de Ha Long", 2, "08:00", (string?)"Noche en el barco", 0),
                    ("Linternas de Hoi An", 5, "19:30", (string?)null, 1),
                    ("Sastre a medida", 6, "11:00", (string?)"Dejar 24 h para las pruebas", 1),
                    ("Túneles de Cu Chi", 9, "08:00", (string?)null, 2)
                });

            var s_bali = await ViajeAsync(juana, "Bali: surf y templos", new DateTime(2025, 8, 10), true, 1600f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Indonesia", "Bali", 10) },
                new[]
                {
                    ("Clase de surf en Canggu", 1, "08:00", (string?)null, 0),
                    ("Arrozales de Tegallalang", 3, "09:00", (string?)null, 0),
                    ("Templo de Uluwatu y danza Kecak", 4, "17:30", (string?)null, 0),
                    ("Amanecer en el monte Batur", 6, "03:30", (string?)"Salida de madrugada", 0),
                    ("Nusa Penida", 8, "08:00", (string?)null, 0)
                });

            var s_camino = await ViajeAsync(juana, "Camino Portugués a Santiago", new DateTime(2024, 5, 2), true, 300f,
                TipoViaje.otro, EstadoViaje.finalizado,
                new[] { ("Portugal", "Oporto", 1), ("España", "Pontevedra", 3), ("España", "Santiago de Compostela", 2) },
                new[]
                {
                    ("Sellar la credencial", 1, "07:00", (string?)null, 0),
                    ("Etapa Tui - O Porriño", 2, "07:30", (string?)null, 1),
                    ("Etapa Pontevedra - Caldas de Reis", 4, "07:00", (string?)"Salir pronto por el calor", 1),
                    ("Llegada a la plaza del Obradoiro", 5, "12:00", (string?)null, 2),
                    ("Recoger la Compostela", 6, "10:00", (string?)null, 2)
                });

            var s_menorca = await ViajeAsync(juana, "Vacaciones en Menorca con la familia", new DateTime(2025, 7, 19), false, 1100f,
                TipoViaje.familiar, EstadoViaje.finalizado,
                new[] { ("España", "Menorca", 7) },
                new[]
                {
                    ("Cala Macarella", 1, "10:00", (string?)"Llegar antes de las 9 al aparcamiento", 0),
                    ("Paseo por Ciutadella", 3, "19:00", (string?)null, 0),
                    ("Excursión en barco", 5, "10:00", (string?)null, 0),
                    ("Cova d'en Xoroi", 6, "21:00", (string?)null, 0)
                });

            var s_seul = await ViajeAsync(juana, "Seúl exprés", new DateTime(2023, 11, 3), true, 1250f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Corea del Sur", "Seúl", 5) },
                new[]
                {
                    ("Palacio Gyeongbokgung con hanbok", 1, "10:00", (string?)"Con hanbok se entra gratis", 0),
                    ("Mercado de Gwangjang", 1, "19:00", (string?)null, 0),
                    ("Zona desmilitarizada (DMZ)", 3, "07:30", (string?)"Llevar el pasaporte", 0),
                    ("N Seoul Tower", 4, "18:00", (string?)null, 0),
                    ("Barrio de Hongdae", 5, "21:00", (string?)null, 0)
                });

            var s_peru = await ViajeAsync(juana, "Perú: Cuzco y Machu Picchu", new DateTime(2026, 5, 4), true, 2300f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Perú", "Lima", 2), ("Perú", "Cuzco", 6) },
                new[]
                {
                    ("Ceviche en Miraflores", 1, "14:00", (string?)null, 0),
                    ("Valle Sagrado", 3, "08:00", (string?)"Aclimatarse antes de subir", 1),
                    ("Machu Picchu", 5, "06:00", (string?)"Entradas para el circuito 2", 1),
                    ("Montaña de Colores", 7, "04:00", (string?)"Mucho frío al amanecer", 1)
                });

            var s_pirineo = await ViajeAsync(juana, "Rafting en el Pirineo", new DateTime(2023, 7, 14), true, 230f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("España", "Jaca", 3) },
                new[]
                {
                    ("Rafting en el río Gállego", 1, "10:00", (string?)null, 0),
                    ("Mallos de Riglos", 2, "09:00", (string?)null, 0),
                    ("Ruta por Ordesa", 3, "08:00", (string?)"Bus lanzadera desde Torla", 0)
                });

            var s_cuenca = await ViajeAsync(juana, "Escapada rural con los abuelos", new DateTime(2024, 10, 11), false, 380f,
                TipoViaje.familiar, EstadoViaje.finalizado,
                new[] { ("España", "Cuenca", 3) },
                new[]
                {
                    ("Casas Colgadas", 1, "11:00", (string?)null, 0),
                    ("Ciudad Encantada", 2, "10:00", (string?)"Recorrido corto, apto para los abuelos", 0),
                    ("Comida de morteruelo", 2, "14:00", (string?)"Mesa para 6 reservada", 0)
                });

            var s_dubai = await ViajeAsync(juana, "Dubái con escala", new DateTime(2025, 2, 20), true, 900f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Emiratos Árabes Unidos", "Dubái", 3) },
                new[]
                {
                    ("Burj Khalifa", 1, "17:00", (string?)"Reservar la franja del atardecer", 0),
                    ("Safari por el desierto", 2, "15:00", (string?)null, 0),
                    ("Zoco del oro", 3, "10:00", (string?)null, 0)
                });

            var s_singapur = await ViajeAsync(juana, "Kuala Lumpur y Singapur", new DateTime(2027, 9, 1), true, 1700f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Malasia", "Kuala Lumpur", 3), ("Singapur", "Singapur", 3) },
                new[]
                {
                    ("Torres Petronas", 1, "18:00", (string?)null, 0),
                    ("Cuevas Batu", 2, "09:00", (string?)null, 0),
                    ("Gardens by the Bay", 4, "19:45", (string?)"Espectáculo de luces gratis", 1),
                    ("Comer en un hawker centre", 5, "13:00", (string?)null, 1)
                });

            var s_irlanda = await ViajeAsync(juana, "Por fin, Irlanda", new DateTime(2027, 4, 22), false, 950f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Irlanda", "Dublín", 3), ("Irlanda", "Galway", 3) },
                new[]
                {
                    ("Guinness Storehouse", 1, "15:00", (string?)null, 0),
                    ("Acantilados de Moher", 4, "09:00", (string?)null, 1),
                    ("Música en directo en un pub", 5, "21:30", (string?)null, 1)
                });

            var s_feria = await ViajeAsync(juana, "Feria de Abril con las amigas", new DateTime(2026, 4, 21), true, 450f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("España", "Sevilla", 3) },
                new[]
                {
                    ("Paseo de caballos por el Real", 1, "13:00", (string?)null, 0),
                    ("Noche en la caseta", 1, "21:00", (string?)"Invitación de la peña", 0),
                    ("Vermú en Triana", 3, "12:00", (string?)null, 0)
                });

            var s_tanzania = await ViajeAsync(juana, "Tanzania: safari y Zanzíbar", new DateTime(2027, 8, 10), true, 4200f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Tanzania", "Arusha", 5), ("Tanzania", "Zanzíbar", 5) },
                new[]
                {
                    ("Safari en el Serengeti", 1, "06:00", (string?)"Vacunas al día", 0),
                    ("Cráter del Ngorongoro", 3, "07:00", (string?)null, 0),
                    ("Stone Town", 6, "11:00", (string?)null, 1),
                    ("Snorkel en el atolón de Mnemba", 8, "09:00", (string?)null, 1)
                });

            // ===== trinity =====
            var s_parques = await ViajeAsync(trinity, "Parques nacionales del Oeste", new DateTime(2024, 9, 2), true, 3400f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Estados Unidos", "Las Vegas", 2), ("Estados Unidos", "Gran Cañón", 3), ("Estados Unidos", "Yosemite", 3) },
                new[]
                {
                    ("El Strip de Las Vegas", 1, "21:00", (string?)null, 0),
                    ("Amanecer en Mather Point", 3, "06:30", (string?)null, 1),
                    ("Bright Angel Trail", 4, "07:00", (string?)"Mucha agua y no bajar hasta el río", 1),
                    ("Glacier Point al atardecer", 7, "18:00", (string?)null, 2)
                });

            var s_laponia = await ViajeAsync(trinity, "Laponia: auroras y huskies", new DateTime(2023, 1, 15), true, 2200f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Finlandia", "Rovaniemi", 4), ("Noruega", "Tromsø", 3) },
                new[]
                {
                    ("Pueblo de Papá Noel", 1, "11:00", (string?)null, 0),
                    ("Trineo de huskies", 2, "10:00", (string?)"Ropa térmica incluida", 0),
                    ("Noche en iglú de cristal", 3, "22:00", (string?)null, 0),
                    ("Caza de auroras", 6, "21:00", (string?)null, 1)
                });

            var s_kenia = await ViajeAsync(trinity, "Voluntariado en Kenia", new DateTime(2024, 6, 30), true, 1500f,
                TipoViaje.otro, EstadoViaje.finalizado,
                new[] { ("Kenia", "Nairobi", 12) },
                new[]
                {
                    ("Llegada y formación", 1, "09:00", (string?)null, 0),
                    ("Clases de inglés en la escuela", 3, "08:00", (string?)null, 0),
                    ("Safari en Masái Mara", 10, "06:00", (string?)"El fin de semana libre", 0)
                });

            var s_primavera = await ViajeAsync(trinity, "Primavera Sound", new DateTime(2025, 6, 4), true, 350f,
                TipoViaje.otro, EstadoViaje.finalizado,
                new[] { ("España", "Barcelona", 4) },
                new[]
                {
                    ("Recoger la pulsera", 1, "16:00", (string?)null, 0),
                    ("Conciertos en el Fòrum", 2, "19:00", (string?)"Llevar tapones", 0),
                    ("Sagrada Familia", 4, "10:00", (string?)null, 0)
                });

            var s_dolomitas = await ViajeAsync(trinity, "Trekking por los Dolomitas", new DateTime(2025, 8, 22), true, 1100f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Italia", "Cortina d'Ampezzo", 5) },
                new[]
                {
                    ("Tre Cime di Lavaredo", 1, "08:00", (string?)null, 0),
                    ("Lago di Braies", 2, "07:00", (string?)"Ir antes de las 8 por el aforo", 0),
                    ("Vía ferrata", 4, "09:00", (string?)"Alquilar el equipo", 0)
                });

            var s_patagonia = await ViajeAsync(trinity, "Patagonia en solitario", new DateTime(2026, 1, 10), true, 3100f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Argentina", "Buenos Aires", 2), ("Argentina", "El Calafate", 4), ("Argentina", "Ushuaia", 3) },
                new[]
                {
                    ("Tango en San Telmo", 1, "21:00", (string?)null, 0),
                    ("Glaciar Perito Moreno", 3, "09:00", (string?)null, 1),
                    ("Minitrekking sobre el hielo", 4, "10:00", (string?)null, 1),
                    ("Navegación por el canal Beagle", 7, "10:00", (string?)null, 2),
                    ("Parque Nacional Tierra del Fuego", 8, "09:00", (string?)null, 2)
                });

            var s_asturias = await ViajeAsync(trinity, "Fin de semana en Asturias", new DateTime(2025, 10, 3), false, 260f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("España", "Oviedo", 1), ("España", "Cangas de Onís", 2) },
                new[]
                {
                    ("Sidrería", 1, "21:00", (string?)null, 0),
                    ("Lagos de Covadonga", 2, "09:00", (string?)"Bus obligatorio en temporada", 1),
                    ("Ruta del Cares", 3, "08:30", (string?)null, 1)
                });

            var s_nzelanda = await ViajeAsync(trinity, "Nueva Zelanda en autocaravana", new DateTime(2027, 11, 2), true, 5200f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Nueva Zelanda", "Auckland", 3), ("Nueva Zelanda", "Queenstown", 6) },
                new[]
                {
                    ("Hobbiton", 2, "10:00", (string?)null, 0),
                    ("Milford Sound", 5, "08:00", (string?)null, 1),
                    ("Puenting en Kawarau", 6, "11:00", (string?)"El primero del mundo", 1),
                    ("Roys Peak al amanecer", 7, "05:00", (string?)null, 1)
                });

            var s_estambul = await ViajeAsync(trinity, "Estambul y Capadocia", new DateTime(2023, 4, 14), true, 980f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Turquía", "Estambul", 3), ("Turquía", "Capadocia", 3) },
                new[]
                {
                    ("Santa Sofía", 1, "09:00", (string?)null, 0),
                    ("Gran Bazar", 2, "11:00", (string?)"Regatear siempre", 0),
                    ("Ferry por el Bósforo", 3, "17:00", (string?)null, 0),
                    ("Globo al amanecer", 4, "05:00", (string?)"Se puede cancelar por el viento", 1),
                    ("Ciudad subterránea de Derinkuyu", 5, "10:00", (string?)null, 1)
                });

            var s_costarica = await ViajeAsync(trinity, "Costa Rica: volcanes y selva", new DateTime(2026, 2, 14), true, 2400f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Costa Rica", "La Fortuna", 4), ("Costa Rica", "Monteverde", 3) },
                new[]
                {
                    ("Volcán Arenal", 1, "09:00", (string?)null, 0),
                    ("Aguas termales", 2, "18:00", (string?)null, 0),
                    ("Puentes colgantes", 5, "08:00", (string?)null, 1),
                    ("Tour nocturno de fauna", 6, "19:00", (string?)"Linterna frontal", 1)
                });

            var s_munich = await ViajeAsync(trinity, "Viaje de trabajo a Múnich", new DateTime(2026, 10, 5), false, 650f,
                TipoViaje.trabajo, EstadoViaje.finalizado,
                new[] { ("Alemania", "Múnich", 3) },
                new[]
                {
                    ("Reunión con el cliente", 1, "09:30", (string?)null, 0),
                    ("Feria tecnológica", 2, "10:00", (string?)null, 0),
                    ("Cena en la Hofbräuhaus", 2, "20:00", (string?)null, 0)
                });

            var s_tenerife = await ViajeAsync(trinity, "Tenerife: subir al Teide", new DateTime(2024, 12, 27), true, 520f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("España", "Tenerife", 4) },
                new[]
                {
                    ("Subida al pico del Teide", 1, "08:00", (string?)"Pedir el permiso con meses de antelación", 0),
                    ("Avistamiento de cetáceos", 2, "10:00", (string?)null, 0),
                    ("Barranco de Masca", 3, "09:00", (string?)null, 0),
                    ("Nochevieja en el Puerto de la Cruz", 4, "23:30", (string?)null, 0)
                });

            var s_cracovia = await ViajeAsync(trinity, "Cracovia en invierno", new DateTime(2023, 11, 24), true, 300f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Polonia", "Cracovia", 3) },
                new[]
                {
                    ("Plaza del Mercado", 1, "11:00", (string?)null, 0),
                    ("Auschwitz-Birkenau", 2, "08:00", (string?)"Reservar la visita guiada con antelación", 0),
                    ("Minas de sal de Wieliczka", 3, "10:00", (string?)null, 0)
                });

            var s_canada = await ViajeAsync(trinity, "Montañas Rocosas de Canadá", new DateTime(2027, 7, 12), true, 3600f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Canadá", "Vancouver", 3), ("Canadá", "Banff", 5) },
                new[]
                {
                    ("Stanley Park en bici", 1, "10:00", (string?)null, 0),
                    ("Lago Moraine", 4, "06:00", (string?)"Lanzadera reservada", 1),
                    ("Icefields Parkway", 6, "09:00", (string?)null, 1),
                    ("Canoa en el Lake Louise", 7, "11:00", (string?)null, 1)
                });

            // ===== alex =====
            var s_londres_trabajo = await ViajeAsync(alex, "Reunión trimestral en Londres", new DateTime(2025, 9, 15), false, 900f,
                TipoViaje.trabajo, EstadoViaje.finalizado,
                new[] { ("Reino Unido", "Londres", 2) },
                new[]
                {
                    ("Reunión con inversores", 1, "09:00", (string?)"Llevar la presentación impresa", 0),
                    ("Cena de equipo en el Soho", 1, "20:30", (string?)null, 0),
                    ("Visita a la oficina", 2, "10:00", (string?)null, 0)
                });

            var s_champions = await ViajeAsync(alex, "Final de la Champions en Múnich", new DateTime(2025, 5, 30), true, 1500f,
                TipoViaje.otro, EstadoViaje.finalizado,
                new[] { ("Alemania", "Múnich", 2) },
                new[]
                {
                    ("Fan zone en Odeonsplatz", 1, "17:00", (string?)null, 0),
                    ("La final en el estadio", 2, "21:00", (string?)"Entrada en el móvil", 0)
                });

            var s_mexico = await ViajeAsync(alex, "Navidad en Cancún y Tulum", new DateTime(2024, 12, 26), true, 3800f,
                TipoViaje.familiar, EstadoViaje.finalizado,
                new[] { ("México", "Cancún", 5), ("México", "Tulum", 3) },
                new[]
                {
                    ("Chichén Itzá", 2, "08:00", (string?)null, 0),
                    ("Isla Mujeres", 3, "10:00", (string?)null, 0),
                    ("Cenote Dos Ojos", 6, "11:00", (string?)"Llevar gafas de buceo", 1),
                    ("Ruinas de Tulum", 7, "08:00", (string?)null, 1)
                });

            var s_toronto = await ViajeAsync(alex, "Visita a la sede de Toronto", new DateTime(2026, 3, 9), false, 1700f,
                TipoViaje.trabajo, EstadoViaje.finalizado,
                new[] { ("Canadá", "Toronto", 4) },
                new[]
                {
                    ("Bienvenida del equipo", 1, "09:00", (string?)null, 0),
                    ("Cataratas del Niágara", 3, "10:00", (string?)"Tarde libre", 0),
                    ("Partido de los Raptors", 3, "19:30", (string?)null, 0)
                });

            var s_f1 = await ViajeAsync(alex, "Fórmula 1 en Barcelona", new DateTime(2023, 6, 2), true, 600f,
                TipoViaje.otro, EstadoViaje.finalizado,
                new[] { ("España", "Barcelona", 3) },
                new[]
                {
                    ("Entrenamientos libres", 1, "11:00", (string?)null, 0),
                    ("Clasificación", 2, "16:00", (string?)null, 0),
                    ("Carrera", 3, "15:00", (string?)"Ir en tren, el aparcamiento es un caos", 0)
                });

            var s_zermatt = await ViajeAsync(alex, "Esquí en los Alpes suizos", new DateTime(2024, 2, 10), true, 2100f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Suiza", "Zúrich", 1), ("Suiza", "Zermatt", 4) },
                new[]
                {
                    ("Primer día de pistas", 2, "09:00", (string?)null, 1),
                    ("Matterhorn Glacier Paradise", 3, "10:00", (string?)null, 1),
                    ("Cena de fondue", 3, "20:00", (string?)null, 1),
                    ("Fuera de pista con guía", 4, "09:00", (string?)null, 1)
                });

            var s_sudafrica = await ViajeAsync(alex, "Ciudad del Cabo", new DateTime(2025, 11, 8), true, 2900f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Sudáfrica", "Ciudad del Cabo", 6) },
                new[]
                {
                    ("Montaña de la Mesa", 1, "08:00", (string?)null, 0),
                    ("Pingüinos de Boulders Beach", 2, "11:00", (string?)null, 0),
                    ("Ruta de los vinos", 3, "10:00", (string?)null, 0),
                    ("Cabo de Buena Esperanza", 4, "09:00", (string?)null, 0),
                    ("Inmersión con tiburones", 5, "07:00", (string?)"No apto si te mareas", 0)
                });

            var s_malaga = await ViajeAsync(alex, "Puente en Málaga con los primos", new DateTime(2026, 10, 9), false, 500f,
                TipoViaje.familiar, EstadoViaje.finalizado,
                new[] { ("España", "Málaga", 3) },
                new[]
                {
                    ("Caminito del Rey", 1, "09:00", (string?)"Casco incluido", 0),
                    ("Espetos en Pedregalejo", 1, "21:00", (string?)null, 0),
                    ("Museo Picasso", 2, "11:00", (string?)null, 0)
                });

            var s_tokio = await ViajeAsync(alex, "Feria de robótica en Tokio", new DateTime(2025, 4, 7), true, 2800f,
                TipoViaje.trabajo, EstadoViaje.finalizado,
                new[] { ("Japón", "Tokio", 6) },
                new[]
                {
                    ("Feria de robótica", 1, "09:00", (string?)null, 0),
                    ("Reuniones con proveedores", 2, "10:00", (string?)null, 0),
                    ("Akihabara", 3, "19:00", (string?)null, 0),
                    ("Mercado de Tsukiji", 5, "07:00", (string?)null, 0),
                    ("Monte Fuji desde Hakone", 6, "08:00", (string?)null, 0)
                });

            var s_chicago = await ViajeAsync(alex, "Conferencias en Chicago y Boston", new DateTime(2027, 5, 17), false, 2400f,
                TipoViaje.trabajo, EstadoViaje.planificado,
                new[] { ("Estados Unidos", "Chicago", 3), ("Estados Unidos", "Boston", 2) },
                new[]
                {
                    ("Conferencia en McCormick Place", 1, "09:00", (string?)null, 0),
                    ("Tour de arquitectura en barco", 2, "18:00", (string?)null, 0),
                    ("Visita al MIT", 4, "11:00", (string?)null, 1)
                });

            var s_cuba = await ViajeAsync(alex, "Cuba con los amigos", new DateTime(2023, 8, 5), true, 1400f,
                TipoViaje.ocio, EstadoViaje.finalizado,
                new[] { ("Cuba", "La Habana", 5) },
                new[]
                {
                    ("Paseo en coche clásico", 1, "17:00", (string?)null, 0),
                    ("Malecón al atardecer", 1, "20:00", (string?)null, 0),
                    ("Valle de Viñales", 3, "08:00", (string?)null, 0),
                    ("Día de playa en Varadero", 4, "10:00", (string?)null, 0)
                });

            var s_estrasburgo = await ViajeAsync(alex, "Mercados navideños de Estrasburgo", DateTime.Today.AddDays(-1), true, 700f,
                TipoViaje.familiar, EstadoViaje.enCurso,
                new[] { ("Francia", "Estrasburgo", 4) },
                new[]
                {
                    ("Mercado de Navidad", 1, "18:00", (string?)null, 0),
                    ("Catedral de Estrasburgo", 2, "11:00", (string?)null, 0),
                    ("La Petite France", 3, "12:00", (string?)null, 0),
                    ("Crucero por el Ill", 4, "16:00", (string?)null, 0)
                });

            var s_australia = await ViajeAsync(alex, "Australia: Sídney y Melbourne", new DateTime(2027, 10, 14), true, 6000f,
                TipoViaje.ocio, EstadoViaje.planificado,
                new[] { ("Australia", "Sídney", 5), ("Australia", "Melbourne", 4) },
                new[]
                {
                    ("Ópera de Sídney", 1, "19:00", (string?)null, 0),
                    ("Paseo de Bondi a Coogee", 2, "09:00", (string?)null, 0),
                    ("Blue Mountains", 4, "08:00", (string?)null, 0),
                    ("Great Ocean Road", 7, "08:00", (string?)"Coche de alquiler reservado", 1)
                });

            Ensure((await viajeService.LeerTodosViajesAsync()).Count >= 68, "Seed: 68 viajes creados (17 por usuario).");

            // ---------- 11. Más reseñas (buenas, regulares y malas; solo en viajes públicos de otros) ----------
            await ResenaAsync(juana, s_granada.Viaje, 5, "La Alhambra al atardecer desde San Nicolás no tiene precio.", new DateTime(2025, 12, 12));
            await ResenaAsync(alex, s_granada.Viaje, 4, "Muy buen plan, aunque yo dormiría en el Albaicín.", new DateTime(2025, 12, 18));
            await ResenaAsync(trinity, s_bruselas.Viaje, 3, "Brujas es preciosa, pero Bruselas se ve en una mañana.", new DateTime(2024, 3, 19));
            await ResenaAsync(alex, s_bruselas.Viaje, 2, "Demasiado caro para lo que es, y llovió los cuatro días.", new DateTime(2024, 3, 24));
            await ResenaAsync(juana, s_viena.Viaje, 5, "Los mercadillos de Navidad son de cuento. ¡Qué ganas de ir!", new DateTime(2024, 12, 17));
            await ResenaAsync(trinity, s_viena.Viaje, 4, "Buen itinerario, aunque Salzburgo se merece un día más.", new DateTime(2024, 12, 26));
            await ResenaAsync(juana, s_amalfi.Viaje, 5, "El Sendero de los Dioses es lo mejor que he hecho en Italia.", new DateTime(2025, 6, 28));
            await ResenaAsync(trinity, s_amalfi.Viaje, 3, "Precioso, pero muy masificado y carísimo en junio.", new DateTime(2025, 7, 4));
            await ResenaAsync(alex, s_amalfi.Viaje, 4, "La pizza en Nápoles ya justifica el viaje.", new DateTime(2025, 7, 15));
            await ResenaAsync(juana, s_budapest.Viaje, 4, "Budapest de noche es espectacular. Buen precio.", new DateTime(2023, 10, 24));
            await ResenaAsync(alex, s_budapest.Viaje, 5, "Los bares en ruinas son una pasada, gran recomendación.", new DateTime(2023, 10, 30));
            await ResenaAsync(trinity, s_edimburgo.Viaje, 5, "Skye es otro mundo. Ruta muy bien pensada.", new DateTime(2024, 8, 13));
            await ResenaAsync(juana, s_edimburgo.Viaje, 4, "Me encantó, aunque en agosto Edimburgo está a reventar.", new DateTime(2024, 8, 19));
            await ResenaAsync(alex, s_edimburgo.Viaje, 2, "No vimos a Nessie y el tiempo fue horrible.", new DateTime(2024, 8, 24));
            await ResenaAsync(juana, s_rioja.Viaje, 5, "Plan perfecto de fin de semana. La calle Laurel, imprescindible.", new DateTime(2026, 10, 20));
            await ResenaAsync(trinity, s_copenhague.Viaje, 4, "La ciudad es ideal para ir en bici, aunque muy cara.", new DateTime(2026, 6, 6));
            await ResenaAsync(alex, s_copenhague.Viaje, 3, "Bonita, pero el presupuesto se queda corto.", new DateTime(2026, 6, 9));
            await ResenaAsync(aitana, s_vietnam.Viaje, 5, "Ruta perfecta de norte a sur. Hoi An me robó el corazón.", new DateTime(2024, 7, 20));
            await ResenaAsync(trinity, s_vietnam.Viaje, 4, "Buen ritmo; Ha Long está algo masificada.", new DateTime(2024, 7, 28));
            await ResenaAsync(alex, s_vietnam.Viaje, 3, "Demasiadas horas de autobús para mi gusto.", new DateTime(2024, 8, 5));
            await ResenaAsync(aitana, s_bali.Viaje, 4, "El amanecer en el Batur merece el madrugón.", new DateTime(2025, 8, 27));
            await ResenaAsync(trinity, s_bali.Viaje, 2, "Mucho tráfico y mucho turismo, esperaba algo más tranquilo.", new DateTime(2025, 9, 7));
            await ResenaAsync(alex, s_bali.Viaje, 5, "Surf, templos y comida increíble. 10/10.", new DateTime(2025, 9, 14));
            await ResenaAsync(aitana, s_camino.Viaje, 5, "Qué bonita experiencia. El año que viene me apunto.", new DateTime(2024, 5, 12));
            await ResenaAsync(alex, s_camino.Viaje, 4, "Etapas bien medidas, aunque los albergues se llenan.", new DateTime(2024, 5, 20));
            await ResenaAsync(aitana, s_seul.Viaje, 4, "La visita a la DMZ impresiona mucho.", new DateTime(2023, 11, 17));
            await ResenaAsync(trinity, s_seul.Viaje, 5, "Seúl es una ciudad que no duerme. ¡Gran viaje!", new DateTime(2023, 11, 23));
            await ResenaAsync(aitana, s_peru.Viaje, 5, "Machu Picchu cumple todas las expectativas.", new DateTime(2026, 5, 18));
            await ResenaAsync(trinity, s_peru.Viaje, 5, "La Montaña de Colores es de otro planeta.", new DateTime(2026, 5, 22));
            await ResenaAsync(alex, s_peru.Viaje, 3, "El mal de altura me arruinó dos días; aclimatarse bien.", new DateTime(2026, 6, 3));
            await ResenaAsync(trinity, s_pirineo.Viaje, 5, "El rafting en el Gállego es muy divertido.", new DateTime(2023, 7, 20));
            await ResenaAsync(aitana, s_pirineo.Viaje, 4, "Ordesa es una maravilla, pero id con buen calzado.", new DateTime(2023, 7, 26));
            await ResenaAsync(aitana, s_dubai.Viaje, 2, "Todo muy artificial, no es mi tipo de viaje.", new DateTime(2025, 2, 28));
            await ResenaAsync(alex, s_dubai.Viaje, 4, "Para una escala de tres días está genial.", new DateTime(2025, 3, 6));
            await ResenaAsync(trinity, s_dubai.Viaje, 1, "Carísimo y con un calor insoportable. No repetiría.", new DateTime(2025, 3, 15));
            await ResenaAsync(aitana, s_feria.Viaje, 5, "¡Qué ambiente! La próxima vez voy con vosotras.", new DateTime(2026, 4, 27));
            await ResenaAsync(alex, s_feria.Viaje, 3, "Divertida, pero sin caseta propia es complicado.", new DateTime(2026, 5, 2));
            await ResenaAsync(alex, s_parques.Viaje, 5, "El Gran Cañón al amanecer es una locura.", new DateTime(2024, 9, 16));
            await ResenaAsync(aitana, s_parques.Viaje, 4, "Ruta épica, aunque con muchísimos kilómetros de coche.", new DateTime(2024, 9, 24));
            await ResenaAsync(juana, s_parques.Viaje, 3, "Las Vegas sobra, me hubiera quedado más en Yosemite.", new DateTime(2024, 9, 29));
            await ResenaAsync(aitana, s_laponia.Viaje, 5, "Dormir en un iglú de cristal está en mi lista.", new DateTime(2023, 1, 30));
            await ResenaAsync(juana, s_laponia.Viaje, 4, "Precioso, pero llevad mucha ropa térmica.", new DateTime(2023, 2, 6));
            await ResenaAsync(alex, s_laponia.Viaje, 2, "No vimos ni una aurora en siete días. Mala suerte.", new DateTime(2023, 2, 15));
            await ResenaAsync(juana, s_kenia.Viaje, 5, "Qué experiencia tan bonita y necesaria.", new DateTime(2024, 7, 22));
            await ResenaAsync(aitana, s_kenia.Viaje, 5, "Os admiro mucho. El safari, la guinda.", new DateTime(2024, 8, 1));
            await ResenaAsync(alex, s_primavera.Viaje, 4, "Cartel brutal, aunque las colas de la barra eran eternas.", new DateTime(2025, 6, 11));
            await ResenaAsync(juana, s_primavera.Viaje, 2, "Demasiada gente y los precios de la comida, un abuso.", new DateTime(2025, 6, 15));
            await ResenaAsync(aitana, s_dolomitas.Viaje, 5, "Los paisajes más bonitos de los Alpes.", new DateTime(2025, 9, 1));
            await ResenaAsync(alex, s_dolomitas.Viaje, 4, "La vía ferrata es exigente pero vale la pena.", new DateTime(2025, 9, 9));
            await ResenaAsync(aitana, s_patagonia.Viaje, 5, "El Perito Moreno es impresionante. Qué valiente viajando sola.", new DateTime(2026, 1, 28));
            await ResenaAsync(juana, s_patagonia.Viaje, 4, "Ruta espectacular, aunque los vuelos internos son caros.", new DateTime(2026, 2, 4));
            await ResenaAsync(alex, s_patagonia.Viaje, 5, "Caminar sobre el glaciar es inolvidable.", new DateTime(2026, 2, 18));
            await ResenaAsync(aitana, s_estambul.Viaje, 4, "El globo en Capadocia es mágico.", new DateTime(2023, 4, 26));
            await ResenaAsync(juana, s_estambul.Viaje, 3, "Estambul me encantó, pero Capadocia muy turística.", new DateTime(2023, 5, 2));
            await ResenaAsync(alex, s_estambul.Viaje, 1, "Nos cancelaron el globo dos días seguidos y no nos devolvieron nada.", new DateTime(2023, 5, 8));
            await ResenaAsync(juana, s_costarica.Viaje, 5, "Pura vida. Los puentes colgantes, una maravilla.", new DateTime(2026, 2, 28));
            await ResenaAsync(alex, s_costarica.Viaje, 3, "Llovió casi todos los días, pero la naturaleza compensa.", new DateTime(2026, 3, 8));
            await ResenaAsync(alex, s_tenerife.Viaje, 4, "Subir al Teide es imprescindible.", new DateTime(2025, 1, 5));
            await ResenaAsync(aitana, s_tenerife.Viaje, 3, "Bien, pero el permiso para el pico es casi imposible.", new DateTime(2025, 1, 11));
            await ResenaAsync(juana, s_cracovia.Viaje, 4, "Cracovia es preciosa en invierno; Auschwitz, muy duro.", new DateTime(2023, 12, 5));
            await ResenaAsync(aitana, s_cracovia.Viaje, 5, "Viaje muy completo y muy barato.", new DateTime(2023, 12, 10));
            await ResenaAsync(juana, s_champions.Viaje, 4, "¡Qué ambientazo! Envidia sana.", new DateTime(2025, 6, 3));
            await ResenaAsync(trinity, s_champions.Viaje, 2, "Mucho dinero para ver solo un partido.", new DateTime(2025, 6, 7));
            await ResenaAsync(aitana, s_mexico.Viaje, 5, "Los cenotes son increíbles. Viaje familiar perfecto.", new DateTime(2025, 1, 13));
            await ResenaAsync(juana, s_mexico.Viaje, 4, "Chichén Itzá muy bien, pero llevad repelente.", new DateTime(2025, 1, 20));
            await ResenaAsync(trinity, s_mexico.Viaje, 3, "Cancún es demasiado turístico, Tulum mucho mejor.", new DateTime(2025, 1, 28));
            await ResenaAsync(juana, s_f1.Viaje, 3, "La carrera bien, pero llegar al circuito es un caos.", new DateTime(2023, 6, 9));
            await ResenaAsync(trinity, s_f1.Viaje, 4, "El ambiente del Gran Premio es otra cosa.", new DateTime(2023, 6, 14));
            await ResenaAsync(aitana, s_zermatt.Viaje, 4, "Las vistas del Cervino desde las pistas, una pasada.", new DateTime(2024, 2, 21));
            await ResenaAsync(trinity, s_zermatt.Viaje, 2, "Precioso, pero los precios de Suiza son una locura.", new DateTime(2024, 2, 28));
            await ResenaAsync(juana, s_zermatt.Viaje, 5, "La mejor nieve en la que he esquiado.", new DateTime(2024, 3, 7));
            await ResenaAsync(aitana, s_sudafrica.Viaje, 5, "Los pingüinos de Boulders me han enamorado.", new DateTime(2025, 11, 18));
            await ResenaAsync(trinity, s_sudafrica.Viaje, 5, "Ciudad del Cabo tiene de todo: mar, montaña y vino.", new DateTime(2025, 11, 23));
            await ResenaAsync(juana, s_sudafrica.Viaje, 4, "Precioso, aunque hay que tener cuidado con la seguridad.", new DateTime(2025, 11, 29));
            await ResenaAsync(trinity, s_tokio.Viaje, 4, "Buena mezcla de trabajo y turismo.", new DateTime(2025, 4, 18));
            await ResenaAsync(juana, s_tokio.Viaje, 5, "Tsukiji a las 7 de la mañana, ¡qué buen consejo!", new DateTime(2025, 4, 25));
            await ResenaAsync(aitana, s_cuba.Viaje, 4, "La Habana tiene un encanto especial.", new DateTime(2023, 8, 18));
            await ResenaAsync(trinity, s_cuba.Viaje, 2, "Muchos problemas con el dinero y el transporte.", new DateTime(2023, 8, 24));
            await ResenaAsync(juana, s_cuba.Viaje, 5, "Viñales es precioso. ¡Qué buen grupo de amigos!", new DateTime(2023, 8, 30));
            await ResenaAsync(alex, noruega.Viaje, 3, "Muy bonito, pero llovió muchísimo y todo es carísimo.", new DateTime(2026, 9, 6));
            await ResenaAsync(trinity, japon.Viaje, 5, "Japón en primavera es un sueño. Gran itinerario.", new DateTime(2026, 4, 29));
            await ResenaAsync(alex, marruecos.Viaje, 2, "Demasiados regateos y algún que otro timo.", new DateTime(2025, 11, 6));
            await ResenaAsync(aitana, francia.Viaje, 4, "Lyon es una joya poco conocida.", new DateTime(2025, 7, 28));
            await ResenaAsync(juana, islandia.Viaje, 4, "¡Cuidado con el viento en la autocaravana!", DateTime.Today.AddDays(-1));

            // ---------- 12. Más compartidos y contactos ----------
            await viajeService.CompartirItinerarioAsync(s_sevilla.Viaje.Id, juana.Id);
            await viajeService.CompartirItinerarioAsync(s_irlanda.Viaje.Id, aitana.Id);
            await viajeService.CompartirItinerarioAsync(s_asturias.Viaje.Id, juana.Id);
            await viajeService.CompartirItinerarioAsync(s_chicago.Viaje.Id, trinity.Id);
            await viajeService.CompartirItinerarioAsync(s_menorca.Viaje.Id, trinity.Id);
            await CompartirCarpetaAsync(s_patagonia.Carpeta, aitana);
            await CompartirCarpetaAsync(s_vietnam.Carpeta, trinity);
            await CompartirCarpetaAsync(s_mexico.Carpeta, juana);
            await CompartirCarpetaAsync(s_edimburgo.Carpeta, trinity);
            await clienteService.AgregarContactoAsync(aitana.Id, trinity.Id, "Trini");
            await clienteService.AgregarContactoAsync(aitana.Id, alex.Id, "Alex de clase");
            await clienteService.AgregarContactoAsync(trinity.Id, aitana.Id, "Aitana (Scrum Master)");
            await clienteService.AgregarContactoAsync(trinity.Id, juana.Id, "Juana compi de piso");
            await clienteService.AgregarContactoAsync(trinity.Id, alex.Id, "Hermanito");
            await clienteService.AgregarContactoAsync(alex.Id, aitana.Id, "Aitana");
            await clienteService.AgregarContactoAsync(alex.Id, juana.Id, "Juana viajera");

            // ---------- 13. Más checklists ----------
            await ChecklistAsync(aitana, "Mochila para Tailandia",
                ("Pasaporte con 6 meses de validez", true), ("Vacunas al día", false), ("Repelente de mosquitos", false), ("Ropa que tape hombros y rodillas", false), ("Seguro de viaje", true));
            await ChecklistAsync(aitana, "Croacia en verano",
                ("Escarpines para las calas", false), ("Reservar ferry a Hvar", false), ("Crema solar", false));
            await ChecklistAsync(juana, "Safari en Tanzania",
                ("Vacuna de la fiebre amarilla", true), ("Visado online", false), ("Prismáticos", false), ("Ropa de colores neutros", false));
            await ChecklistAsync(juana, "Irlanda",
                ("Chubasquero", true), ("Adaptador de enchufe tipo G", false), ("Reservar coche de alquiler", false));
            await ChecklistAsync(trinity, "Nueva Zelanda",
                ("Permiso de conducir internacional", false), ("Reservar la autocaravana", true), ("Declarar la comida en la aduana", false), ("Botas de trekking", true));
            await ChecklistAsync(trinity, "Rocosas de Canadá",
                ("eTA de Canadá", true), ("Spray antiosos", false), ("Pase de parques nacionales", false));
            await ChecklistAsync(alex, "Australia",
                ("Visado ETA", false), ("Reservar coche para la Great Ocean Road", false), ("Bañador y gafas de sol", true));
            await ChecklistAsync(alex, "Viaje a Chicago y Boston",
                ("ESTA aprobado", true), ("Presentación de la conferencia", false), ("Tarjetas de visita", false));

            // ---------- 14. Más recordatorios ----------
            await recordatorioService.CrearRecordatorioDeClienteAsync("Comprar los vuelos a Bangkok", "Hay ofertas en enero", hoy.AddDays(20), hoy.AddDays(20).AddHours(10), TipoAviso.notificacion, false, aitana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Pedir cita para las vacunas", "Centro de vacunación internacional", hoy.AddDays(5), hoy.AddDays(5).AddHours(9), TipoAviso.alarma, false, aitana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Pagar la reserva del hotel en Split", string.Empty, hoy.AddDays(-3), hoy.AddDays(-3).AddHours(12), TipoAviso.notificacion, true, aitana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Solicitar el visado de Tanzania", "Se tramita online", hoy.AddDays(30), hoy.AddDays(30).AddHours(11), TipoAviso.notificacion, false, juana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Reservar coche en Dublín", string.Empty, hoy.AddDays(10), hoy.AddDays(10).AddHours(18), TipoAviso.notificacion, false, juana.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Reservar la autocaravana en Auckland", "Antes de que suban los precios", hoy.AddDays(15), hoy.AddDays(15).AddHours(10), TipoAviso.alarma, false, trinity.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Solicitar la eTA de Canadá", string.Empty, hoy.AddDays(-10), hoy.AddDays(-10).AddHours(9), TipoAviso.notificacion, true, trinity.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Comprar entradas de la Ópera de Sídney", string.Empty, hoy.AddDays(40), hoy.AddDays(40).AddHours(20), TipoAviso.notificacion, false, alex.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Inscribirse en la conferencia de Chicago", "Precio reducido hasta final de mes", hoy.AddDays(12), hoy.AddDays(12).AddHours(9), TipoAviso.alarma, false, alex.Id);
            await recordatorioService.CrearRecordatorioDeClienteAsync("Recoger el coche de alquiler en Estrasburgo", string.Empty, hoy.AddDays(0), hoy.AddDays(0).AddHours(10), TipoAviso.alarma, false, alex.Id);

            // ---------- 15. Recordatorios vinculados a una actividad del viaje (CU-11) ----------
            var todasActividades = await uow.ParadaActividadRepository.ReadAllAsync();
            async Task RecordatorioDeActividadAsync(Cliente cliente, Viaje viaje, string nombreActividad, string titulo, string detalles, int horasAntes, TipoAviso tipo)
            {
                var actividad = todasActividades.FirstOrDefault(a => a.Viaje != null && a.Viaje.Id == viaje.Id && a.Nombre == nombreActividad);
                if (actividad is null) return;
                var aviso = actividad.Horario.AddHours(-horasAntes);
                var recordatorio = await recordatorioService.CrearRecordatorioDeClienteAsync(titulo, detalles, aviso.Date, aviso, tipo, false, cliente.Id);
                recordatorio.Actividad = actividad;
                await uow.RecordatorioRepository.SaveAsync(recordatorio);
            }

            await RecordatorioDeActividadAsync(alex, berlin.Viaje, "Ponencia", "Repasar la presentación", "Ensayar en voz alta y llevar el portátil cargado", 24, TipoAviso.alarma);
            await RecordatorioDeActividadAsync(aitana, londres.Viaje, "Musical en el West End", "Recoger las entradas del musical", "En la taquilla, con el DNI", 3, TipoAviso.notificacion);
            await RecordatorioDeActividadAsync(aitana, s_tailandia.Viaje, "Gran Palacio", "Ropa para el Gran Palacio", "Hombros y rodillas tapados", 12, TipoAviso.notificacion);
            await RecordatorioDeActividadAsync(juana, s_tanzania.Viaje, "Safari en el Serengeti", "Preparar la mochila del safari", "Prismáticos, crema solar y repelente", 24, TipoAviso.notificacion);
            await RecordatorioDeActividadAsync(trinity, s_nzelanda.Viaje, "Milford Sound", "Confirmar el crucero por Milford Sound", "Mirar la previsión del tiempo", 48, TipoAviso.alarma);

            // ---------- 8. Fotos de las carpetas (y portada) ----------
            // Igual que en la web: se sube una foto a la carpeta del viaje y con ella se genera el collage,
            // que es la portada. Las fotos están en DSM_Odyss.Web/App_Data/uploads (seed-*.jpg).
            var multimediaService = new MultimediaService(uow);
            var collageService = new CollageService(uow);
            // Busca la carpeta subiendo desde donde se ejecuta (vale con dotnet run o desde Visual Studio).
            var directorio = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (directorio is not null && !Directory.Exists(Path.Combine(directorio.FullName, "DSM_Odyss.Web")))
                directorio = directorio.Parent;
            var carpetaUploads = Path.Combine(directorio?.FullName ?? "..", "DSM_Odyss.Web", "App_Data", "uploads");
            async Task PortadaAsync((Viaje Viaje, Carpeta Carpeta) viaje, string imagen)
            {
                var archivo = Path.Combine(carpetaUploads, $"seed-{imagen}.jpg");
                if (!File.Exists(archivo))
                {
                    Console.WriteLine($"[AVISO] No se encuentra {archivo}: el viaje se queda sin foto.");
                    return;
                }

                var foto = await multimediaService.SubirContenidoMultimediaAsync(viaje.Carpeta.Id, TipoMultimedia.foto, $"{imagen}.jpg");
                foto.RutaArchivo = $"seed-{imagen}.jpg";
                await uow.MultimediaRepository.SaveAsync(foto);

                // La web guarda el collage como imagen en base64 (data URL); aquí hacemos lo mismo con la foto.
                var collage = "data:image/jpeg;base64," + Convert.ToBase64String(await File.ReadAllBytesAsync(archivo));
                await collageService.GenerarCollageAutomaticoAsync(viaje.Viaje.Id, collage);
            }

            await PortadaAsync(italia, "italia");
            await PortadaAsync(lisboa, "lisboa");
            await PortadaAsync(noruega, "noruega");
            await PortadaAsync(londres, "londres");
            await PortadaAsync(japon, "japon");
            await PortadaAsync(valencia, "valencia");
            await PortadaAsync(marruecos, "marruecos");
            await PortadaAsync(grecia, "grecia");
            await PortadaAsync(francia, "francia");
            await PortadaAsync(islandia, "islandia");
            await PortadaAsync(pragaViena, "praga");
            await PortadaAsync(eeuu, "eeuu");
            await PortadaAsync(berlin, "berlin");
            await PortadaAsync(nuevaYork, "nueva-york");
            await PortadaAsync(amsterdam, "amsterdam");

            // Portadas de los viajes nuevos (seed-<clave>.jpg)
            await PortadaAsync(s_granada, "granada");
            await PortadaAsync(s_bruselas, "bruselas");
            await PortadaAsync(s_oporto, "oporto");
            await PortadaAsync(s_viena, "viena");
            await PortadaAsync(s_amalfi, "amalfi");
            await PortadaAsync(s_budapest, "budapest");
            await PortadaAsync(s_sevilla, "sevilla");
            await PortadaAsync(s_edimburgo, "edimburgo");
            await PortadaAsync(s_rioja, "rioja");
            await PortadaAsync(s_copenhague, "copenhague");
            await PortadaAsync(s_croacia, "croacia");
            await PortadaAsync(s_bolonia, "bolonia");
            await PortadaAsync(s_tailandia, "tailandia");
            await PortadaAsync(s_vietnam, "vietnam");
            await PortadaAsync(s_bali, "bali");
            await PortadaAsync(s_camino, "camino");
            await PortadaAsync(s_menorca, "menorca");
            await PortadaAsync(s_seul, "seul");
            await PortadaAsync(s_peru, "peru");
            await PortadaAsync(s_pirineo, "pirineo");
            await PortadaAsync(s_cuenca, "cuenca");
            await PortadaAsync(s_dubai, "dubai");
            await PortadaAsync(s_singapur, "singapur");
            await PortadaAsync(s_irlanda, "irlanda");
            await PortadaAsync(s_feria, "feria");
            await PortadaAsync(s_tanzania, "tanzania");
            await PortadaAsync(s_parques, "parques");
            await PortadaAsync(s_laponia, "laponia");
            await PortadaAsync(s_kenia, "kenia");
            await PortadaAsync(s_primavera, "primavera");
            await PortadaAsync(s_dolomitas, "dolomitas");
            await PortadaAsync(s_patagonia, "patagonia");
            await PortadaAsync(s_asturias, "asturias");
            await PortadaAsync(s_nzelanda, "nzelanda");
            await PortadaAsync(s_estambul, "estambul");
            await PortadaAsync(s_costarica, "costarica");
            await PortadaAsync(s_munich, "munich");
            await PortadaAsync(s_tenerife, "tenerife");
            await PortadaAsync(s_cracovia, "cracovia");
            await PortadaAsync(s_canada, "canada");
            await PortadaAsync(s_londres_trabajo, "londres_trabajo");
            await PortadaAsync(s_champions, "champions");
            await PortadaAsync(s_mexico, "mexico");
            await PortadaAsync(s_toronto, "toronto");
            await PortadaAsync(s_f1, "f1");
            await PortadaAsync(s_zermatt, "zermatt");
            await PortadaAsync(s_sudafrica, "sudafrica");
            await PortadaAsync(s_malaga, "malaga");
            await PortadaAsync(s_tokio, "tokio");
            await PortadaAsync(s_chicago, "chicago");
            await PortadaAsync(s_cuba, "cuba");
            await PortadaAsync(s_estrasburgo, "estrasburgo");
            await PortadaAsync(s_australia, "australia");

            // ---------- 9. Fotos de perfil ----------
            // Operación custom cambiarFotoPerfil: el cliente guarda solo el nombre del archivo (App_Data/uploads).
            async Task FotoPerfilAsync(Cliente cliente)
            {
                var nombre = $"seed-perfil-{cliente.User}.jpg";
                if (!File.Exists(Path.Combine(carpetaUploads, nombre)))
                {
                    Console.WriteLine($"[AVISO] No se encuentra {nombre}: {cliente.User} se queda sin foto de perfil.");
                    return;
                }
                await clienteService.CambiarFotoPerfilAsync(cliente.Id, nombre);
            }

            await FotoPerfilAsync(aitana);
            await FotoPerfilAsync(juana);
            await FotoPerfilAsync(trinity);
            await FotoPerfilAsync(alex);

            Console.WriteLine("Datos de inicio creados. Clientes: aitana, juana, trinity, alex. Administrador: admin. Contraseña de todos: Odyss1234!");
            /*PROTECTED REGION END*/
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException ?? ex);
            throw;
        }
    }

    private static void Ensure(bool condition, string message)
    {
        var previousColor = Console.ForegroundColor;
        Console.ForegroundColor = condition ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine((condition ? "[OK] " : "[FAIL] ") + message);
        Console.ForegroundColor = previousColor;

        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}