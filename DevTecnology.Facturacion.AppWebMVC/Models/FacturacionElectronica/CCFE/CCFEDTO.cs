using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica
{

        public class IdentificacionCCFE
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

        public class DireccionCCFE
        {
            public string Departamento { get; set; }
            public string Municipio { get; set; }
            public string Complemento { get; set; }
        }

        public class EmisorCCFE
        {
            public EmisorCCFE() { }
            public EmisorCCFE(EmisorConfigDTO emisorConfigDTO)
            {
                Nit = emisorConfigDTO.NIT;
                Nrc = emisorConfigDTO.NRC;
                Nombre = emisorConfigDTO.Nombre;
                CodActividad = emisorConfigDTO.CodActividad;
                DescActividad = emisorConfigDTO.DescActividad;
                NombreComercial = emisorConfigDTO.NombreComercial;
                TipoEstablecimiento = emisorConfigDTO.TipoEstablecimiento;
                Direccion = new DireccionCCFE
                {
                    Municipio = emisorConfigDTO.Municipio,
                    Departamento = emisorConfigDTO.Departamento,
                    Complemento = emisorConfigDTO.Complemento
                };
                Telefono = emisorConfigDTO.Telefono;
                Correo = emisorConfigDTO.Correo;
                CodEstableMH = emisorConfigDTO.CodEstableMH;
                CodEstable = emisorConfigDTO.CodEstable;
                CodPuntoVentaMH = emisorConfigDTO.CodPuntoVentaMH;
                CodPuntoVenta = emisorConfigDTO.CodPuntoVenta;
            }
            public string Nit { get; set; }
            public string Nrc { get; set; }
            public string Nombre { get; set; }
            public string CodActividad { get; set; }
            public string DescActividad { get; set; }
            public string? NombreComercial { get; set; }
            public string TipoEstablecimiento { get; set; }
            public DireccionCCFE Direccion { get; set; }
            public string Telefono { get; set; }
            public string Correo { get; set; }
            public string? CodEstableMH { get; set; }
            public object? CodEstable { get; set; }
            public string? CodPuntoVentaMH { get; set; }
            public string? CodPuntoVenta { get; set; }
        }

        public class ReceptorCCFE
        {
            public DireccionCCFE Direccion { get; set; }
            public object Nrc { get; set; }
            public string NombreComercial { get; set; }
            public string Nombre { get; set; }

            public object CodActividad { get; set; }
            public object DescActividad { get; set; }
            public string? Telefono { get; set; }
            public string? Correo { get; set; }
            public string NIT { get; set; }
        }

        public class CuerpoDocumentoCCFE
        {
            public int NumItem { get; set; }
            public int TipoItem { get; set; }
            public object NumeroDocumento { get; set; }
            public object CodTributo { get; set; }
            public string Descripcion { get; set; }
            public decimal Cantidad { get; set; }
            public int UniMedida { get; set; }
            public decimal PrecioUni { get; set; }
            public decimal MontoDescu { get; set; }
            public decimal VentaNoSuj { get; set; }
            public decimal VentaExenta { get; set; }
            public decimal VentaGravada { get; set; }
            public object Tributos { get; set; }
        public decimal Psv { get; set; }
            public decimal NoGravado { get; set; }
            public object Codigo { get; set; }
            [JsonIgnore]
            public string UnidadMedida { get; set; }
        }

        public class ResumenCCFE
        {
            public decimal TotalNoSuj { get; set; }
            public decimal TotalExenta { get; set; }
            public decimal TotalGravada { get; set; }
            public decimal SubTotalVentas { get; set; }
            public decimal DescuNoSuj { get; set; }
            public decimal DescuExenta { get; set; }
            public decimal DescuGravada { get; set; }
            public decimal TotalDescu { get; set; }
            public decimal PorcentajeDescuento { get; set; }
            public object Tributos { get; set; }
            public decimal SubTotal { get; set; }
            public decimal IvaRete1 { get; set; }
            public decimal ReteRenta { get; set; }
            public decimal MontoTotalOperacion { get; set; }
            public decimal TotalNoGravado { get; set; }
            public decimal TotalPagar { get; set; }
            public string TotalLetras { get; set; }
            public decimal SaldoFavor { get; set; }
            public int CondicionOperacion { get; set; }
            public object Pagos { get; set; }
            public object NumPagoElectronico { get; set; }
            public decimal IvaPerci1 { get; set; }
            [JsonIgnore]
            public int IsRenta { get; set; }
        }

        public class ExtensionCCFE
        {
            public object NombEntrega { get; set; }
            public object DocuEntrega { get; set; }
            public object NombRecibe { get; set; }
            public object DocuRecibe { get; set; }
            public object Observaciones { get; set; }
            public object PlacaVehiculo { get; set; }
        }


        public class DocumentoRelacionadoCCFE
        {
            public object TipoDocumento { get; set; }
            public object NumeroDocumento { get; set; }
            public object FechaEmision { get; set; }
        }

        public class DocumentoCCFE
        {
            public IdentificacionCCFE Identificacion { get; set; }
            public DocumentoRelacionadoCCFE DocumentoRelacionado { get; set; }
            public EmisorCCFE Emisor { get; set; }
            public ReceptorCCFE Receptor { get; set; }
            public object OtrosDocumentos { get; set; }
            public object VentaTercero { get; set; }
            public List<CuerpoDocumentoCCFE> CuerpoDocumento { get; set; }
            public ResumenCCFE Resumen { get; set; }
            public ExtensionCCFE Extension { get; set; }
            public object Apendice { get; set; }
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public string? Sello { get; set; } = null;
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public string? Firma { get; set; } = null;
            [JsonIgnore]
            public string DocumentoJson { get; set; }
            [JsonIgnore]
            public string QRCodeBase64 { get; set; }
            [JsonIgnore]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
            public DateTime FechaEmision { get; set; }

        }
    }

