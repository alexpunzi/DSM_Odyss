namespace DSM_Odyss.Web.ViewModels;

// Miniatura con la foto de perfil de un usuario (Views/Shared/_Avatar.cshtml).
// Si no tiene foto, se muestra el icono de persona.
public sealed record AvatarViewModel(int ClienteId, string? FotoPerfil, int Tamano = 24, string Usuario = "");
