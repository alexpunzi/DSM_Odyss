// Código manual (no generado por HARIA): datos para el mapa interactivo del perfil (RF-11, CU-18).
// Por cada parada de destino de los viajes del usuario se genera un "punto" con:
//   país, ciudad, coordenadas aproximadas y el viaje al que pertenece.
// La vista Destino/Index lo pasa a JavaScript (wwwroot/js/destination-map.js), que:
//   - colorea cada país más intenso cuantas más veces lo has visitado,
//   - dibuja un círculo en cada ciudad,
//   - al pulsar un país o una ciudad enseña los viajes relacionados con enlace al detalle.
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Domain.Enums;
using DSM_Odyss.Web.Utils.Geo;

namespace DSM_Odyss.Web.Controllers;

public partial class DestinoController
{
    /// <summary>Un lugar del mapa: una parada de uno de mis viajes.</summary>
    public sealed record PuntoMapa(
        string Pais,
        string? Ciudad,
        double? Lat,
        double? Lon,
        int ViajeId,
        string Viaje,
        string Fechas,
        bool Realizado);

    private static List<PuntoMapa> PuntosDelMapa(Cliente cliente)
    {
        return cliente.Viajes
            .SelectMany(viaje => viaje.ParadasDestino.Select(parada => (viaje, parada)))
            .Where(x => x.parada.Destino is not null && !string.IsNullOrWhiteSpace(x.parada.Destino.Pais))
            .OrderBy(x => x.viaje.FechaInicio).ThenBy(x => x.parada.Orden)
            .Select(x =>
            {
                var posicion = CalculadoraKilometros.PosicionDeParada(x.parada);
                // Solo ponemos círculo si conocemos la ciudad (o hay ubicación exacta);
                // el país se colorea igualmente aunque la ciudad no esté en la lista.
                bool tieneCiudad = CoordenadasGeograficas.BuscarCiudad(x.parada.Destino.Ciudad) is not null
                                   || x.parada.Actividades.Any(a => a.Ubicacion is not null);
                return new PuntoMapa(
                    Pais: x.parada.Destino.Pais.Trim(),
                    Ciudad: x.parada.Destino.Ciudad?.Trim(),
                    Lat: tieneCiudad ? posicion?.Lat : null,
                    Lon: tieneCiudad ? posicion?.Lon : null,
                    ViajeId: x.viaje.Id,
                    Viaje: x.viaje.Titulo,
                    Fechas: $"{x.viaje.FechaInicio:dd/MM/yyyy} – {x.viaje.FechaFin:dd/MM/yyyy}",
                    // "Realizado" = viaje en curso o finalizado; si no, está solo planificado.
                    Realizado: x.viaje.Estado != EstadoViaje.planificado);
            })
            .ToList();
    }
}
