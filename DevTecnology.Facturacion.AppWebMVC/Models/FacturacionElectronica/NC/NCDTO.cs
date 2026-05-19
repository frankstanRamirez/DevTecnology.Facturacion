using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.EN.FEENs;
using System.Text.Json.Serialization;

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica
{
    public class IdentificacionNC
    {
        public int Version { get; set; }
        public string Ambiente { get; set; }
        public string TipoDte { get; set; }
        public string NumeroControl { get; set; }
        public string CodigoGeneracion { get; set; }
        public int TipoModelo { get; set; }
        public int TipoOperacion { get; set; }
        public int? TipoContingencia { get; set; }
        public string? MotivoContin { get; set; }
        public string FecEmi { get; set; }
        public string HorEmi { get; set; }
        public string TipoMoneda { get; set; }
    }

    public class DireccionNC
    {
        public string Departamento { get; set; }
        public string Municipio { get; set; }
        public string Complemento { get; set; }
    }

    public class EmisorNC
    {
        public EmisorNC() { }

        public EmisorNC(EmisorConfigDTO emisorConfigDTO)
        {
            Nit = emisorConfigDTO.NIT;
            Nrc = emisorConfigDTO.NRC;
            Nombre = emisorConfigDTO.Nombre;
            CodActividad = emisorConfigDTO.CodActividad;
            DescActividad = emisorConfigDTO.DescActividad;
            NombreComercial = emisorConfigDTO.NombreComercial;
            TipoEstablecimiento = emisorConfigDTO.TipoEstablecimiento;
            Direccion = new DireccionNC
            {
                Municipio = emisorConfigDTO.Municipio,
                Departamento = emisorConfigDTO.Departamento,
                Complemento = emisorConfigDTO.Complemento
            };
            Telefono = emisorConfigDTO.Telefono;
            Correo = emisorConfigDTO.Correo;
        }

        public string Nit { get; set; }
        public string Nrc { get; set; }
        public string Nombre { get; set; }
        public string CodActividad { get; set; }
        public string DescActividad { get; set; }
        public string? NombreComercial { get; set; }
        public string TipoEstablecimiento { get; set; }
        public DireccionNC Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
    }

    public class ReceptorNC
    {
        public DireccionNC Direccion { get; set; }
        public string? Nrc { get; set; }
        public string? NombreComercial { get; set; }
        public string Nombre { get; set; }
        public string? CodActividad { get; set; }
        public string? DescActividad { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string NIT { get; set; }
    }

    public class CuerpoDocumentoNC
    {
        public int NumItem { get; set; }
        public int TipoItem { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? CodTributo { get; set; }
        public string Descripcion { get; set; }
        public decimal Cantidad { get; set; }
        public int UniMedida { get; set; }
        public decimal PrecioUni { get; set; }
        public decimal MontoDescu { get; set; }
        public decimal VentaNoSuj { get; set; }
        public decimal VentaExenta { get; set; }
        public decimal VentaGravada { get; set; }
        public List<string> Tributos { get; set; }
        public string? Codigo { get; set; }

        [JsonIgnore]
        public string UnidadMedida { get; set; }
    }
    public class TributoNC
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal Valor { get; set; }
    }

    public class ResumenNC
    {
        public decimal TotalNoSuj { get; set; }
        public decimal TotalExenta { get; set; }
        public decimal TotalGravada { get; set; }
        public decimal SubTotalVentas { get; set; }
        public decimal DescuNoSuj { get; set; }
        public decimal DescuExenta { get; set; }
        public decimal DescuGravada { get; set; }
        public decimal TotalDescu { get; set; }
        public List<TributoNC> Tributos { get; set; }
        public decimal SubTotal { get; set; }
        public decimal IvaRete1 { get; set; }
        public decimal ReteRenta { get; set; }
        public decimal MontoTotalOperacion { get; set; }
        public string TotalLetras { get; set; }
        public int CondicionOperacion { get; set; }
        public decimal IvaPerci1 { get; set; }

        [JsonIgnore]
        public int IsRenta { get; set; }
    }

    public class ExtensionNC
    {
        public string? NombEntrega { get; set; }
        public string? DocuEntrega { get; set; }
        public string? NombRecibe { get; set; }
        public string? DocuRecibe { get; set; }
        public string? Observaciones { get; set; }
        public string? PlacaVehiculo { get; set; }
    }

    public class DocumentoRelacionadoNC
    {
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? FechaEmision { get; set; }
        public int? TipoGeneracion { get; set; }
    }
    public class ApendiceNC
    {
        public string Campo { get; set; }
        public string Etiqueta { get; set; }
        public string Valor { get; set; }
    }

    public class DocumentoNC
    {
        public IdentificacionNC Identificacion { get; set; }
        public List<DocumentoRelacionadoNC> DocumentoRelacionado { get; set; }   
        public EmisorNC Emisor { get; set; }
        public ReceptorNC Receptor { get; set; }
        public string? VentaTercero { get; set; }
        public List<CuerpoDocumentoNC> CuerpoDocumento { get; set; }
        public ResumenNC Resumen { get; set; }
        public ExtensionNC Extension { get; set; }
        public List<ApendiceNC> Apendice { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Sello { get; set; } = null;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Firma { get; set; } = null;

        [JsonIgnore]
        public string DocumentoJson { get; set; }

        [JsonIgnore]
        public string QRCodeBase64 { get; set; }

        [JsonIgnore]
        public DateTime FechaEmision { get; set; }
    }

    public class GenerarNCResult
    {
        public DocumentoNC Documento { get; set; }
        public FEGOSVDataMantDTO Entidad { get; set; }
    }
}
