using System.ComponentModel.DataAnnotations;

namespace DSM_Odyss.Web.ViewModels;

public sealed class CarpetaViewModel : IValidatableObject
{
    /*PROTECTED REGION ID(CarpetaViewModel_generated) ENABLED START*/
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Debes indicar {0}.")]
    public string Nombre { get; set; } = string.Empty;

    public int ViajeId { get; set; }
    public int TotalArchivos { get; set; }
    public string ViajeTitulo { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in ValidateAdditional(validationContext)) yield return result;
    }
    /*PROTECTED REGION END*/

    /*PROTECTED REGION ID(CarpetaViewModel_manual) ENABLED START*/
    // CU-08: datos para filtrar la galería por año y por destino.
    public int? Anyo { get; set; }
    public DateTime? FechaInicio { get; set; }
    public List<string> Paises { get; set; } = new();
    public List<string> Ciudades { get; set; } = new();
    public string? PortadaUrl { get; set; }
    public int TotalFotos { get; set; }
    private IEnumerable<ValidationResult> ValidateAdditional(ValidationContext validationContext)
    {
        yield break;
    }

    /*PROTECTED REGION END*/
}
