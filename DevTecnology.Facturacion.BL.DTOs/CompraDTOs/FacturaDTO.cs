using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.CompraDTOs
{

    public class FacturaDTO
    {
        public IdentificacionDTO identificacion { get; set; } = new IdentificacionDTO();
        public EmisorDTEDTO emisor { get; set; } = new EmisorDTEDTO();
        public ReceptorDTEDTO receptor { get; set; } = new ReceptorDTEDTO();
        public List<CuerpoDocumentoDTO> cuerpoDocumento { get; set; } = new List<CuerpoDocumentoDTO>();
        public ResumenDTO resumen { get; set; } = new ResumenDTO();
    }

    public class IdentificacionDTO
    {
        public string tipoDte { get; set; }
        public string numeroControl { get; set; }
        public string fecEmi { get; set; }
        public string tipoMoneda { get; set; } = "";
    }

    public class EmisorDTEDTO
    {
        public string nit { get; set; }
        public string nombre { get; set; }
        public string nrc { get; set; }
        public string nombreComercial { get; set; }
        public string tipoEstablecimiento { get; set; }
        public string codEstable { get; set; }
        public string codPuntoVenta { get; set; }
        public string codEstableMH { get; set; }
        public string codPuntoVentaMH { get; set; }
        public string telefono { get; set; }
        public string correo { get; set; }
        public DireccionDTO direccion { get; set; } = new DireccionDTO();
        public string codActividad { get; set; }
        public string descActividad { get; set; }
    }

    public class DireccionDTO
    {
        public string departamento { get; set; }
        public string municipio { get; set; }
        public string complemento { get; set; }
    }


    public class ReceptorDTEDTO
    {
        public string tipoDocumento { get; set; } = "";
        public string numDocumento { get; set; } = "";
        public string nombre { get; set; } = "";
        public string correo { get; set; } = "";

    }

    public class CuerpoDocumentoDTO
    {
        public int? numItem { get; set; }
        public int tipoItem { get; set; }
        public decimal? cantidad { get; set; }
        public string codigo { get; set; } = "";
        public int uniMedida { get; set; }
        public string descripcion { get; set; } = "";
        public decimal? precioUni { get; set; }
        public decimal? montoDescu { get; set; }
        public decimal? ventaNoSuj { get; set; }
        public decimal? ventaExenta { get; set; }
        public decimal? ventaGravada { get; set; }
        public decimal? ivaItem { get; set; }
    }

    public class ResumenDTO
    {
        public decimal? totalNoSuj { get; set; }
        public decimal? totalExenta { get; set; }
        public decimal? totalGravada { get; set; }
        public decimal? subTotalVentas { get; set; }
        public decimal? totalDescu { get; set; }
        public decimal? subTotal { get; set; }
        public decimal? montoTotalOperacion { get; set; }
        public decimal? totalPagar { get; set; }
        public decimal? totalIva { get; set; }
        public byte? condicionOperacion { get; set; }
        public string totalLetras { get; set; } = "";
    }


}
