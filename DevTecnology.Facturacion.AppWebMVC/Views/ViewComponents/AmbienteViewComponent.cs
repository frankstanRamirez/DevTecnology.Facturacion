using DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DevTecnology.Facturacion.AppWebMVC.Views.ViewComponents
{
    public class AmbienteViewComponent : ViewComponent
    {
        private readonly FEConfig _feConfig;

        public AmbienteViewComponent(IOptions<FEConfig> feOptions)
        {
            _feConfig = feOptions.Value;
        }

        public IViewComponentResult Invoke()
        {
            var ambiente = _feConfig.GOSV.Ambiente;
            var textoAmbiente = ambiente == "01" ? "Producción" : "Pruebas";
            var colorAmbiente = ambiente == "01" ? "success" : "warning";

            ViewData["Ambiente"] = ambiente;
            ViewData["TextoAmbiente"] = textoAmbiente;
            ViewData["ColorAmbiente"] = colorAmbiente;

            return View();
        }
    }
}
