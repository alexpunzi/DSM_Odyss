namespace DSM_Odyss.Web.ViewModels;

// M08/M16 · Página principal del perfil ("Mi galería").
public class PerfilUsuarioViewModel
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public int TotalViajes { get; set; }
    public bool EsPropio { get; set; }

    public List<PerfilViajeItem> Viajes { get; set; } = new();       // Mis viajes
    public List<PerfilResenaItem> Resenas { get; set; } = new();     // Reseñas recientes
    public List<PerfilCarpetaItem> Carpetas { get; set; } = new();   // Galería de recuerdos
}

public class PerfilViajeItem
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public string? CollageUrl { get; set; }   // portada del viaje
}

public class PerfilResenaItem
{
    public int Id { get; set; }
    public string TituloViaje { get; set; } = string.Empty;
    public int? ViajeId { get; set; }                         // para enlazar al viaje reseñado
    public string Autor { get; set; } = string.Empty;        // quién escribió la reseña
    public int? AutorId { get; set; }                         // para enlazar a su perfil
    public int Puntuacion { get; set; }                       // de 0 a 5
    public string Comentario { get; set; } = string.Empty;
    public DateTime FechaViaje { get; set; }
}

public class PerfilCarpetaItem
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int TotalArchivos { get; set; }
}