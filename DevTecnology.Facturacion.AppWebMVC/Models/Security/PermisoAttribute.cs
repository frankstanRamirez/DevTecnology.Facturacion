using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DevTecnology.Facturacion.AppWebMVC.Models.Security
{
    public class PermisoAttribute : ActionFilterAttribute
    {
        private readonly string _permisoBase;
        private readonly string _permisoFijo;

        public PermisoAttribute(string permisoBase, string permisoFijo = null)
        {
            _permisoBase = permisoBase;
            _permisoFijo = permisoFijo;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var user = context.HttpContext.User;
            string permisoNecesario = _permisoFijo;

            if (_permisoFijo == null)
            {
                if (context.ActionArguments.TryGetValue("pAccion", out var accionObj) && accionObj != null)
                {
                    int accionValue = 0;

                    // Si pAccion viene como ActionsUI
                    if (accionObj is DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI actionUI)
                    {
                        accionValue = actionUI.Accion;
                    }
                    // Si pAccion viene solo como int
                    else if (accionObj is int intVal)
                    {
                        accionValue = intVal;
                    }

                    permisoNecesario = accionValue switch
                    {
                        (int)DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI_Enums.NUEVO => $"CREAR_{_permisoBase}", 
                        (int)DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI_Enums.IMPRIMIR => $"IMPRIMIR_{_permisoBase}",
                        (int)DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI_Enums.MODIFICAR => $"EDITAR_{_permisoBase}",
                        (int)DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI_Enums.ELIMINAR => $"ELIMINAR_{_permisoBase}",
                        (int)DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI_Enums.VER => $"VER_{_permisoBase}",
                        (int)DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI_Enums.CERRAR_TURNO => $"CERRAR_{_permisoBase}",
                        (int)DevTecnology.Facturacion.AppWebMVC.Models.ActionsUI_Enums.CONSULTAR => $"CONSULTAR_{_permisoBase}",
                        _ => ""
                    };
                }
            }
            var allClaims = user.Claims.Select(c => c.Value).ToList();


            if (!string.IsNullOrEmpty(permisoNecesario) && !user.HasClaim("Permiso", permisoNecesario))
            {
                context.Result = new ForbidResult(); // 403 Forbidden
            }

            base.OnActionExecuting(context);
        }

    }

}
