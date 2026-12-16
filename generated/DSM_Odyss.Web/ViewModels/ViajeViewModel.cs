using System.ComponentModel.DataAnnotations;

namespace DSM_Odyss.Web.ViewModels;

public sealed class ViajeViewModel : IValidatableObject
{
    /*PROTECTED REGION ID(ViajeViewModel_generated) ENABLED START*/
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Ponle un título a tu viaje.")]
    public string Titulo { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime FechaInicio { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime FechaFin { get; set; } = DateTime.Today.AddDays(3);

    public bool EsPublico { get; set; }

    public float Presupuesto { get; set; }

    [EnumDataType(typeof(DSM_Odyss.Domain.Enums.TipoViaje), ErrorMessage = "El valor de {0} no es válido.")]
    public DSM_Odyss.Domain.Enums.TipoViaje TipoViaje { get; set; }

    [EnumDataType(typeof(DSM_Odyss.Domain.Enums.EstadoViaje), ErrorMessage = "El valor de {0} no es válido.")]
    public DSM_Odyss.Domain.Enums.EstadoViaje Estado { get; set; }

    [UIHint("HariaAssociation")]
    [Display(Name = "Carpetas")]
    public int? CarpetasId { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> CarpetasOptions { get; set; } = new();
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, UIHint("HariaAssociationLabel"), Display(Name = "Carpetas")]
    public string? CarpetasLabel { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public bool EsPropietario { get; set; }

    [UIHint("HariaAssociation")]
    [Display(Name = "Collages")]
    public int? CollagesId { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> CollagesOptions { get; set; } = new();
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, UIHint("HariaAssociationLabel"), Display(Name = "Collages")]
    public string? CollagesLabel { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var result in ValidateAdditional(validationContext)) yield return result;
    }
    /*PROTECTED REGION END*/

    /*PROTECTED REGION ID(ViajeViewModel_manual) ENABLED START*/
    // Lista de destinos del viaje (1 o más)
    public List<DestinoParadaItemViewModel> Destinos { get; set; } = new();

    // Lista de paradas del viaje (1 o más)
    public List<ParadaItemViewModel> Paradas { get; set; } = new();

    // Catálogo de destinos existentes para sugerir/seleccionar en la vista
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> DestinosCatalogoOptions { get; set; } = new();

        // ----- Datos extra para la vista de detalle -----
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public int AutorId { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public string AutorUsername { get; set; } = string.Empty;
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public string? CollageUrl { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public int TotalArchivosCarpeta { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public int TotalFotosCarpeta { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public List<ResenaDeViajeItem> ResenasViaje { get; set; } = new();
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public bool PuedeResenar { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever, Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever] public bool YaResenado { get; set; }
    public double? PuntuacionMedia => ResenasViaje.Count == 0 ? null : ResenasViaje.Average(r => r.Puntuacion);

    private IEnumerable<ValidationResult> ValidateAdditional(ValidationContext validationContext)
    {
        if (FechaFin < FechaInicio)
        {
            yield return new ValidationResult("La fecha de fin no puede ser anterior a la de inicio.",
            new[] { nameof(FechaFin) });
        }

        // País obligatorio cuando se escribe un destino nuevo.
        // (Si se elige del catálogo, el destino ya tiene su país guardado).
        for (var i = 0; i < Destinos.Count; i++)
        {
            var d = Destinos[i];
            if (!d.DestinoId.HasValue && !string.IsNullOrWhiteSpace(d.Ciudad) && string.IsNullOrWhiteSpace(d.Pais))
            {
                yield return new ValidationResult(
                    $"Indica el país del destino '{d.Ciudad!.Trim()}'.",
                    new[] { $"Destinos[{i}].Pais" });
            }
        }

        // Validar que haya al menos un destino
        var destinosValidos = Destinos.Where(d => !string.IsNullOrWhiteSpace(d.Ciudad) || d.DestinoId.HasValue).ToList();
        if (!destinosValidos.Any())
        {
            yield return new ValidationResult("Debes indicar al menos un destino.",
            new[] { nameof(Destinos) });
        }

        // Validar reglas de negocio de ParadaDestino del backend (fechas dentro del viaje y llegada <= salida)
        for (int i = 0; i < Destinos.Count; i++)
        {
            var d = Destinos[i];
            if (string.IsNullOrWhiteSpace(d.Ciudad) && !d.DestinoId.HasValue) continue;

            if (d.FechaSalida < d.FechaLlegada)
            {
                yield return new ValidationResult(
                    $"La fecha de salida del destino '{d.Ciudad}' no puede ser anterior a la fecha de llegada.",
                    new[] { $"{nameof(Destinos)}[{i}].{nameof(d.FechaSalida)}" }
                );
            }

            if (d.FechaLlegada < FechaInicio || d.FechaSalida > FechaFin)
            {
                yield return new ValidationResult(
                    $"Las fechas del destino '{d.Ciudad}' deben estar dentro del rango del viaje.",
                    new[] { $"{nameof(Destinos)}[{i}].{nameof(d.FechaLlegada)}", $"{nameof(Destinos)}[{i}].{nameof(d.FechaSalida)}" }
                );
            }
        }
    }
    /*PROTECTED REGION END*/
}
