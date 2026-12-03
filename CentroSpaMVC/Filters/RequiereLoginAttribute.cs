using CentroSpaMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Authorization;


namespace CentroSpaMVC.Filters
{
    // Se ejecuta ANTES de cada acción del controller que lo lleve
    public class RequiereLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
                return;

            string? nombre = context.HttpContext.Session.GetString(ClavesSesion.Nombre);

            if (nombre is null)   // no ha iniciado sesión
            {
                if (context.Controller is Controller controller)
                {
                    controller.TempData["Error"] = "Inicia sesión para continuar.";
                }

                // Dar un resultado aquí CORTA la petición: la acción no llega a ejecutarse
                context.Result = new RedirectToActionResult("Login", "Cuenta", null);
            }
        }
    }
}