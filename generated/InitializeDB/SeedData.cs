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

            Ensure((await viajeService.LeerTodosViajesAsync()).Count >= 15, "Seed: viajes creados.");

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

            Console.WriteLine("Datos de inicio creados. Usuarios: aitana, juana, trinity, alex (contraseña Odyss1234!).");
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