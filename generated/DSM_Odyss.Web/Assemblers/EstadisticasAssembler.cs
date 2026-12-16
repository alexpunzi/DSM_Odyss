// HARIA-WEB MVC managed assembler
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Web.Assemblers;

public static class EstadisticasAssembler
{
    /*PROTECTED REGION ID(EstadisticasAssembler_method_ToViewModel) ENABLED START*/
    public static DSM_Odyss.Web.ViewModels.EstadisticasViewModel ToViewModel(Estadisticas entity) =>
        new()
        {
            Id = entity.Id,
            Anyo = entity.Anyo,
            PaisesVisitados = entity.PaisesVisitados,
            FotosSubidas = entity.FotosSubidas,
            DestinoMasVisitado = entity.DestinoMasVisitado,
        };
    /*PROTECTED REGION END*/

    /*PROTECTED REGION ID(EstadisticasAssembler_method_ApplyToEntity) ENABLED START*/
    public static void ApplyToEntity(DSM_Odyss.Web.ViewModels.EstadisticasViewModel model, Estadisticas entity)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(entity);
        entity.Anyo = model.Anyo;
        entity.PaisesVisitados = model.PaisesVisitados;
        entity.FotosSubidas = model.FotosSubidas;
        entity.DestinoMasVisitado = model.DestinoMasVisitado;
    }
    /*PROTECTED REGION END*/

    /*PROTECTED REGION ID(EstadisticasAssembler_custom) ENABLED START*/
    public static DSM_Odyss.Web.ViewModels.EstadisticasViewModel ToDashboardViewModel(
        Estadisticas entity,
        IReadOnlyList<string> paisesColoreados,
        DSM_Odyss.Web.Controllers.EstadisticasController.EstadisticasMetricasCalculadas metricas)
    {
        var vm = ToViewModel(entity);
        vm.NombreUsuario = metricas.NombreUsuario;
        vm.PaisesColoreados = paisesColoreados.ToList();
        vm.AnyosDisponibles = metricas.AnyosDisponibles.ToList();
        vm.TotalViajes = metricas.TotalViajes;
        vm.ArchivosAlmacenados = metricas.ArchivosAlmacenados;
        vm.TopDestinos = metricas.TopDestinos.ToList();
        vm.PuntuacionMediaResenas = metricas.PuntuacionMediaResenas;
        // La página muestra el total hasta hoy (no el del año guardado en la entidad).
        vm.PaisesVisitados = metricas.PaisesVisitados.Count;
        vm.FotosSubidas = metricas.FotosSubidas;
        vm.DestinoMasVisitado = metricas.DestinoEstrella;
        vm.ProximosViajes = metricas.ProximosViajes;
        vm.SiguienteViajeId = metricas.SiguienteViajeId;
        vm.SiguienteViajeTitulo = metricas.SiguienteViajeTitulo;
        vm.SiguienteViajeFecha = metricas.SiguienteViajeFecha;
        return vm;
    }

    public static void AplicarPassportRecap(
        DSM_Odyss.Web.ViewModels.EstadisticasViewModel vm,
        DSM_Odyss.Web.Controllers.EstadisticasController.PassportRecapCalculado recap)
    {
        vm.RecapAnyo = recap.Anyo;
        vm.RecapViajes = recap.Viajes;
        vm.RecapPaises = recap.Paises.ToList();
        vm.RecapFotos = recap.Fotos;
        vm.RecapDestinoEstrella = recap.DestinoEstrella;
    }
    /*PROTECTED REGION END*/
}