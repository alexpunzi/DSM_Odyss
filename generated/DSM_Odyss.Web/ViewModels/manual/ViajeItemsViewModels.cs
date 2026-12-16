// Código manual (no generado por HARIA): filas del formulario de viaje (destinos y actividades)
// y reseñas del detalle. Estaban al final de ViajeViewModel.cs, fuera de las regiones.
using System.ComponentModel.DataAnnotations;

namespace DSM_Odyss.Web.ViewModels;

public class DestinoParadaItemViewModel
{
    public int? DestinoId { get; set; }
    // El ? le dice a ASP.NET que pueden venir vacíos. 
    // Las comprobaciones de verdad 
    // (que cada destino tenga ciudad o esté elegido del catálogo) 
    // ya las hace el propio ViewModel y el controlador.
    public string? Pais { get; set; }
    public string? Ciudad { get; set; }
    public int Orden { get; set; } = 1;

    [DataType(DataType.Date)]
    public DateTime FechaLlegada { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime FechaSalida { get; set; } = DateTime.Today.AddDays(3);
}

public class ParadaItemViewModel
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public int Dia { get; set; } = 1;
    public string? Horario { get; set; }
    public string? Detalles { get; set; }
    public float Coste { get; set; }
    public bool Completada { get; set; }

    // Índice (0, 1, 2...) del destino al que pertenece la parada
    public int? DestinoIndex { get; set; }
}

public class ResenaDeViajeItem
{
    public int Id { get; set; }
    public string Autor { get; set; } = string.Empty;
    public int AutorId { get; set; }
    public string? AutorFoto { get; set; }     // foto de perfil del autor de la reseña
    public int Puntuacion { get; set; }
    public string Comentario { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}
