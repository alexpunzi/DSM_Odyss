using DSM_Odyss.Application.Abstractions;
using DSM_Odyss.Application.Exceptions;
using DSM_Odyss.Domain.Entities;
using DSM_Odyss.Domain.Enums;

        /*PROTECTED REGION ID(usingDSM_Odyss.Application.Services_Cliente_cambiarFotoPerfil) ENABLED START*/
        // references to other libraries
        /*PROTECTED REGION END*/

namespace DSM_Odyss.Application.Services;

public sealed partial class ClienteService
{
    // Guarda en el cliente el nombre del archivo de su foto de perfil.
    // La imagen se guarda físicamente en disco (App_Data/uploads) y aquí solo su ruta.
    // Una ruta vacía quita la foto.
    public async Task CambiarFotoPerfilAsync(int p_oid, string p_rutaFoto)
    {
        /*PROTECTED REGION ID(DSM_Odyss.Application.Services_Cliente_cambiarFotoPerfil) ENABLED START*/
        Cliente cliente = await _repository.ReadAsync(p_oid)
            ?? throw new ModelException("Cliente not found.");

        cliente.FotoPerfil = string.IsNullOrWhiteSpace(p_rutaFoto)
            ? null
            : Path.GetFileName(p_rutaFoto.Trim());   // solo el nombre, nunca una ruta completa
        await _repository.SaveAsync(cliente);
        /*PROTECTED REGION END*/
    }
}
