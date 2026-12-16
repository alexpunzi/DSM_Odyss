// Código manual (no generado por HARIA): cálculo de kilómetros recorridos.
// Requisitos: RF-12 (Travel Wrapped / Passport Recap), CU-19 y CU-20 ("Consultar los kilómetros recorridos").
//
// Idea: dentro de cada viaje, las paradas (ParadaDestino) tienen un orden (1, 2, 3...).
// Se suma la distancia en línea recta entre cada parada y la siguiente:
//     Tokio → Kioto → Osaka  =  dist(Tokio, Kioto) + dist(Kioto, Osaka)
// Para saber dónde está cada parada:
//   1) si alguna actividad de esa parada tiene una Ubicacion con latitud/longitud, se usa su media;
//   2) si no, se busca la ciudad en CoordenadasGeograficas;
//   3) si tampoco, se usa el centro aproximado del país.
using DSM_Odyss.Domain.Entities;

namespace DSM_Odyss.Web.Utils.Geo;

public static class CalculadoraKilometros
{
    /// <summary>Kilómetros totales de una lista de viajes (redondeados).</summary>
    public static int CalcularKm(IEnumerable<Viaje> viajes) =>
        (int)Math.Round(viajes.Sum(CalcularKmViaje));

    /// <summary>Kilómetros recorridos entre las paradas de un único viaje.</summary>
    public static double CalcularKmViaje(Viaje viaje)
    {
        var puntos = (viaje.ParadasDestino ?? new List<ParadaDestino>())
            .OrderBy(p => p.Orden)
            .Select(PosicionDeParada)
            .Where(p => p is not null)
            .Select(p => p!.Value)
            .ToList();

        double total = 0;
        for (int i = 1; i < puntos.Count; i++)
        {
            total += CoordenadasGeograficas.DistanciaKm(puntos[i - 1], puntos[i]);
        }
        return total;
    }

    /// <summary>Dónde está una parada (ver explicación al principio del archivo).</summary>
    public static (double Lat, double Lon)? PosicionDeParada(ParadaDestino parada)
    {
        var ubicaciones = (parada.Actividades ?? new List<ParadaActividad>())
            .Where(a => a.Ubicacion is not null)
            .Select(a => a.Ubicacion!)
            .ToList();

        if (ubicaciones.Count > 0)
        {
            return (ubicaciones.Average(u => u.Latitud), ubicaciones.Average(u => u.Longitud));
        }

        return parada.Destino is null
            ? null
            : CoordenadasGeograficas.Buscar(parada.Destino.Ciudad, parada.Destino.Pais);
    }
}
