using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica
{
    public class UtilFacturaElectronica
    {
        readonly IClienteBL clienteBL;
        public UtilFacturaElectronica(IClienteBL pClienteBL) {
            clienteBL=pClienteBL;
        }
        public async Task<string> GetCodeDepartamento(string departamento) {
            var departamentos = await clienteBL.ObtenerDepartamentosAsync();
            var dicDepartamentos = departamentos.ToDictionary(s => s.Nombre, s => s);
            return dicDepartamentos[departamento].Codigo;
        }
        public async Task<string> GetCodeMunicipio(string departamento,string municipio)
        {
            var municipios = await clienteBL.ObtenerMunicipiosPorDepartamentoAsync(departamento);
            var dicMunicipio = municipios.ToDictionary(s => s.Nombre, s => s);
            return dicMunicipio[municipio].Codigo;
        }
    }
}
