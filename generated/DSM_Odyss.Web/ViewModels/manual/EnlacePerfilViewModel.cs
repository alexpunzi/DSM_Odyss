namespace DSM_Odyss.Web.ViewModels;

// Código manual: nombre de usuario que enlaza a su perfil (partial _EnlacePerfil).
// ClienteId null = no se conoce el usuario (por ejemplo, "anónimo"): se muestra solo el texto.
public record EnlacePerfilViewModel(int? ClienteId, string Usuario, bool ConArroba = true);
