// Código manual (no generado por HARIA): el formulario genérico de crear reseña
// necesita un desplegable con los viajes que el usuario puede reseñar (p_viaje_oid).
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DSM_Odyss.Web.Controllers;

public partial class ResenaController
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Para Create (GET y POST): viajes visibles, que no son suyos y que aún no ha reseñado.
        if (context.ActionDescriptor is ControllerActionDescriptor { ActionName: nameof(Create) })
            ViewData["Opciones"] = await this.ViajesParaResenarOpcionesAsync();
        await next();
    }
}
