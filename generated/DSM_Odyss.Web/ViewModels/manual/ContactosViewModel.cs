// Código manual (no generado por HARIA): pantalla "Mis contactos" (RF-09, alias por usuario).
using DSM_Odyss.Web.Utils.Contactos;

namespace DSM_Odyss.Web.ViewModels;

public class ContactosViewModel
{
    public string? Busqueda { get; set; }
    public List<ContactoAlias> Contactos { get; set; } = new();
    public List<UsuarioCompartirItem> Resultados { get; set; } = new();
}
