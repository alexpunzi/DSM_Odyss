// Código manual (no generado por HARIA): el formulario genérico de crear tarea
// necesita un desplegable con las listas del usuario (p_checklist_oid).
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DSM_Odyss.Web.Controllers;

public partial class TareaController
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Para Create (GET y POST): solo se ofrecen las listas del usuario conectado.
        if (context.ActionDescriptor is ControllerActionDescriptor { ActionName: nameof(Create) })
            ViewData["Opciones"] = await this.MisListasOpcionesAsync();
        await next();
    }
}
