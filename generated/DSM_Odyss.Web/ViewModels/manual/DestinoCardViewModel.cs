using Microsoft.AspNetCore.Mvc.Rendering;

namespace DSM_Odyss.Web.ViewModels;

// Código manual: tarjeta de un destino en el formulario de viaje (partial _DestinoCard).
// Un mismo destino puede tener varias estancias (por ejemplo, Alicante al principio y al final del viaje).
public record EstanciaFormViewModel(DateTime? Llegada, DateTime? Salida);

public class DestinoCardViewModel
{
    public int? DestinoId { get; set; }
    public string? Ciudad { get; set; }
    public string? Pais { get; set; }
    public List<EstanciaFormViewModel> Estancias { get; set; } = new();
    public List<SelectListItem> Catalogo { get; set; } = new();

    // Tarjeta vacía para la plantilla que usa JavaScript al pulsar "Añadir destino".
    public static DestinoCardViewModel Vacia(List<SelectListItem> catalogo) =>
        new() { Catalogo = catalogo, Estancias = { new EstanciaFormViewModel(null, null) } };

    // Agrupa en una sola tarjeta las paradas que son el mismo destino (mismo id del catálogo
    // o misma ciudad y país), conservando el orden en que aparece cada destino por primera vez.
    public static List<DestinoCardViewModel> Agrupar(IEnumerable<DestinoParadaItemViewModel> destinos, List<SelectListItem> catalogo)
    {
        var tarjetas = new List<DestinoCardViewModel>();
        var porClave = new Dictionary<string, DestinoCardViewModel>();
        var indice = 0;
        foreach (var d in destinos)
        {
            var clave = Clave(d, indice);
            indice++;

            if (!porClave.TryGetValue(clave, out var tarjeta))
            {
                tarjeta = new DestinoCardViewModel { DestinoId = d.DestinoId, Ciudad = d.Ciudad, Pais = d.Pais, Catalogo = catalogo };
                porClave[clave] = tarjeta;
                tarjetas.Add(tarjeta);
            }
            tarjeta.Estancias.Add(new EstanciaFormViewModel(d.FechaLlegada, d.FechaSalida));
        }
        if (tarjetas.Count == 0) tarjetas.Add(Vacia(catalogo));
        return tarjetas;
    }

    // Para cada parada (índice en la lista de destinos), el índice de la tarjeta donde queda agrupada.
    // Las actividades guardan el índice de la parada; el desplegable del formulario usa el de la tarjeta.
    public static List<int> IndicesDeTarjeta(IEnumerable<DestinoParadaItemViewModel> destinos)
    {
        var resultado = new List<int>();
        var porClave = new Dictionary<string, int>();
        var indice = 0;
        foreach (var d in destinos)
        {
            var clave = Clave(d, indice);
            indice++;
            if (!porClave.TryGetValue(clave, out var tarjeta))
            {
                tarjeta = porClave.Count;
                porClave[clave] = tarjeta;
            }
            resultado.Add(tarjeta);
        }
        return resultado;
    }

    private static string Clave(DestinoParadaItemViewModel d, int indice) =>
        d.DestinoId is int id && id > 0
            ? $"id:{id}"
            : string.IsNullOrWhiteSpace(d.Ciudad) && string.IsNullOrWhiteSpace(d.Pais)
                ? $"vacio:{indice}"
                : $"nombre:{d.Ciudad?.Trim().ToLowerInvariant()}|{d.Pais?.Trim().ToLowerInvariant()}";
}
