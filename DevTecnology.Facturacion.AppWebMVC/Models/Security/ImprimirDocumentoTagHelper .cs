using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace DevTecnology.Facturacion.AppWebMVC.Models.Security
{
    [HtmlTargetElement("imprimir-documento")]
    public class ImprimirDocumentoTagHelper : TagHelper
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlHelperFactory _urlHelperFactory;

        public ImprimirDocumentoTagHelper(
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IUrlHelperFactory urlHelperFactory)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _urlHelperFactory = urlHelperFactory;
        }

        [HtmlAttributeName("venta-id")]
        public long VentaId { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var feActiva = _configuration["FE:FacturacionElectronicaActiva"] == "01";
            var httpContext = _httpContextAccessor.HttpContext;
            var user = httpContext?.User;

            var tienePermiso = user?.Claims
                .Any(c => c.Type == "Permiso" &&
                          string.Equals(c.Value, "IMPRIMIR_VENTA", StringComparison.OrdinalIgnoreCase))
                ?? false;

            if (!tienePermiso)
            {
                output.SuppressOutput();
                return;
            }

            string texto, action, controller;

            if (feActiva)
            {
                texto = "DTE";
                action = "ImprimirTicketDTE";
                controller = "FE";
            }
            else
            {
                texto = "Ticket";
                action = "ImprimirTicket";
                controller = "Venta";
            }

            var urlHelper = _urlHelperFactory.GetUrlHelper(new ActionContext
            {
                HttpContext = httpContext,
                RouteData = httpContext?.GetRouteData(),
                ActionDescriptor = new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor()
            });

            var url = urlHelper.Action(action, controller, new { id = VentaId });

            output.TagName = "a";
            output.Attributes.SetAttribute("href", url);
            output.Attributes.SetAttribute("class", "btn btn-sm btn-info ml-2");
            output.Attributes.SetAttribute("target", "_blank");
            output.Attributes.SetAttribute("title", $"Imprimir {texto}");
            output.Content.SetHtmlContent($@"<i class=""fas fa-print""></i> {texto}");
        }
    }
}
