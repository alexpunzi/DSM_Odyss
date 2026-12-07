namespace DSM_Odyss.Web.ViewModels;

public sealed class HomeIndexViewModel
{
    public string? Busqueda { get; set; }
    public List<ViajePopularItemViewModel> ViajesPopulares { get; set; } = new();
    public List<DestinoPopularItemViewModel> TopDestinosPopulares { get; set; } = new();
}

// Página de un destino: los viajes públicos que pasan por él.
public sealed class DestinoViajesViewModel
{
    public string? Ciudad { get; set; }
    public string? Pais { get; set; }
    public string Nombre => !string.IsNullOrWhiteSpace(Ciudad) && !string.IsNullOrWhiteSpace(Pais)
        ? $"{Ciudad}, {Pais}"
        : (!string.IsNullOrWhiteSpace(Ciudad) ? Ciudad! : (string.IsNullOrWhiteSpace(Pais) ? "Destino" : Pais!));
    public List<ViajePopularItemViewModel> Viajes { get; set; } = new();
}

public sealed class ViajePopularItemViewModel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string AutorNombre { get; set; } = string.Empty;
    public int AutorId { get; set; }
    public string? AutorFoto { get; set; }     // foto de perfil del autor
    public string? ImagenUrl { get; set; }
}

public sealed class DestinoPopularItemViewModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Detalles { get; set; }
    public int TotalViajeros { get; set; }
}