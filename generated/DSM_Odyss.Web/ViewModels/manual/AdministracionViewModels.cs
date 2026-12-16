// Código manual (no generado por HARIA): datos de las páginas del panel de administración.
namespace DSM_Odyss.Web.ViewModels;

public sealed record ConteoViewModel(string Nombre, int Total);

public sealed class AdminPanelViewModel
{
    public string NombreAdministrador { get; set; } = string.Empty;
    public int TotalClientes { get; set; }
    public int TotalViajes { get; set; }
    public int ViajesPublicos { get; set; }
    public int TotalResenas { get; set; }
    public double PuntuacionMedia { get; set; }
    public int ResenasNegativas { get; set; }
    public int TotalDestinos { get; set; }
    public int PaisesDistintos { get; set; }
    public List<ConteoViewModel> ViajesPorTipo { get; set; } = new();
    public List<ConteoViewModel> ViajesPorEstado { get; set; } = new();
    public List<ConteoViewModel> PaisesMasVisitados { get; set; } = new();
    public List<ConteoViewModel> UsuariosMasViajeros { get; set; } = new();
    public List<AdminResenaItemViewModel> UltimasResenasNegativas { get; set; } = new();
}

public sealed class AdminResenaItemViewModel
{
    public int Id { get; set; }
    public int Puntuacion { get; set; }
    public string Comentario { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Autor { get; set; } = "(desconocido)";
    public int? ViajeId { get; set; }
    public string Viaje { get; set; } = "(desconocido)";
}

public sealed class AdminResenasViewModel
{
    public List<AdminResenaItemViewModel> Resenas { get; set; } = new();
    public int? PuntuacionMaxima { get; set; }
    public string? Busqueda { get; set; }
    public int Total { get; set; }
}

public sealed class AdminUsuarioItemViewModel
{
    public int Id { get; set; }
    public string User { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Viajes { get; set; }
    public int ViajesPublicos { get; set; }
    public int Resenas { get; set; }
}

public sealed class AdminUsuariosViewModel
{
    public List<AdminUsuarioItemViewModel> Usuarios { get; set; } = new();
    public string? Busqueda { get; set; }
}

public sealed class AdminDestinoItemViewModel
{
    public int Id { get; set; }
    public string Pais { get; set; } = string.Empty;
    public string? Ciudad { get; set; }
    public int Usos { get; set; }
}

public sealed class AdminDestinosViewModel
{
    public List<AdminDestinoItemViewModel> Destinos { get; set; } = new();
    public string? Busqueda { get; set; }
}

public sealed class AdminViajeItemViewModel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = "(desconocido)";
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Destinos { get; set; } = string.Empty;
    public int Resenas { get; set; }
    public double? PuntuacionMedia { get; set; }
}

public sealed class AdminViajesViewModel
{
    public List<AdminViajeItemViewModel> Viajes { get; set; } = new();
    public string? Busqueda { get; set; }
}
