using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;

namespace TestRotativa.Controllers
{
    public class CrearPdfController : Controller
    {
        public IActionResult Index()
        {
            return new ViewAsPdf("Index") {

            };
        }

        public IActionResult Monto()
        {
            return new ViewAsPdf("Monto")
            {
            };
        }

        public IActionResult Listado()
        {
            return new ViewAsPdf("Listado")
            {
            };
        }

        public IActionResult Baucher()
        {
            return new ViewAsPdf("Baucher")
            {
            };
        }

        public IActionResult Pagare()
        {
            return new ViewAsPdf("Pagare")
            {
            };
        }

        public IActionResult Resolucion()
        {
            return new ViewAsPdf("Resolucion")
            {
            };
        }
    }
}
