using System.ComponentModel.DataAnnotations;

namespace DSM_Odyss.Web.ViewModels;

public sealed class EstadisticasViewModel : IValidatableObject
{
    /*PROTECTED REGION ID(EstadisticasViewModel_generated) ENABLED START*/
    [Key]
    public int Id { get; set; }

    [Display(Name = "Año")]
    public int? Anyo { get; set; } = DateTime.Now.Year;

    [Display(Name = "Países visitados")]
    public int? PaisesVisitados { get; set; }

    [Display(Name = "Fotos subidas")]
    public int? FotosSubidas { get; set; }

    [Display(Name = "Destino más visitado")]
    public string? DestinoMasVisitado { get; set; }



    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in ValidateAdditional(validationContext)) yield return result;
    }
    /*PROTECTED REGION END*/

    /*PROTECTED REGION ID(EstadisticasViewModel_manual) ENABLED START*/
    // --- Propiedades extendidas para RF-05, RF-11, RF-12 y Mockup M13 ---
    public string NombreUsuario { get; set; } = string.Empty;
    public int TotalViajes { get; set; }
    public int ArchivosAlmacenados { get; set; }
    public double PuntuacionMediaResenas { get; set; }
    public List<string> TopDestinos { get; set; } = new();
    public List<string> PaisesColoreados { get; set; } = new();
    public List<int> AnyosDisponibles { get; set; } = new();
    public string? MensajePassportRecap { get; set; }
    // Kilómetros recorridos entre las paradas de los viajes del año (CU-19, CU-20)
    public int KilometrosRecorridos { get; set; }

    private IEnumerable<ValidationResult> ValidateAdditional(ValidationContext validationContext)
    {
        yield break;
    }

    /*PROTECTED REGION END*/
}
