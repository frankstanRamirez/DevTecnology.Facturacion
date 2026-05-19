using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.EN.FEENs;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.FEFSE
{
    public class Documento
    {
        public Identificacion Identificacion { get; set; }
        public Emisor Emisor { get; set; }
        public SujetoExcluido SujetoExcluido { get; set; }
        public List<CuerpoDocumento> CuerpoDocumento { get; set; }
        public Resumen Resumen { get; set; }
        public object Apendice { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string FirmaElectronica { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string SelloRecibido { get; set; }
        [JsonIgnore]
        public string DocumentoJson { get; set; }
        [JsonIgnore]
        public string QRCodeBase64 { get; set; }

        // Propiedades extras para la pantalla
        [JsonIgnore]

        public string? LogoBase64 { get; set; }

        [JsonIgnore]
        public int IdSubjectoExcluido { get;set; }
        [JsonIgnore]
        public int IdProducto { get; set; }
        [JsonIgnore]
        public decimal PrecioUni { get; set; }
        [JsonIgnore]
        public decimal Cantidad { get; set; }
        [JsonIgnore]
        public string UnidadMedida { get; set; }
        [JsonIgnore]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime FechaEmision { get; set; }

    }

    public class Identificacion
    {
        public int Version { get; set; }
        public string Ambiente { get; set; }
        public string TipoDte { get; set; }
        public string NumeroControl { get; set; }
        public string CodigoGeneracion { get; set; }
        public int TipoModelo { get; set; }
        public int TipoOperacion { get; set; }
        public string? TipoContingencia { get; set; }
        public string? MotivoContin { get; set; } 
        public string FecEmi { get; set; }
        public string HorEmi { get; set; }
        public string TipoMoneda { get; set; }
    }

    public class Emisor
    {
        public Emisor() { }
        public Emisor(EmisorConfigDTO emisorConfigDTO)
        {
            Nit = emisorConfigDTO.NIT;
            Nrc = emisorConfigDTO.NRC;
            Nombre = emisorConfigDTO.Nombre;
            CodActividad = emisorConfigDTO.CodActividad;
            DescActividad = emisorConfigDTO.DescActividad;
            Direccion = new Direccion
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
        public Direccion Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? CodEstableMH { get; set; } 
        public string? CodEstable { get; set; } 
        public string? CodPuntoVentaMH { get; set; } 
        public string? CodPuntoVenta { get; set; } 
        public string? Correo { get; set; }
    }

    public class Direccion
    {
        public string Departamento { get; set; }
        public string Municipio { get; set; }
        public string Complemento { get; set; }
    }

    public class SujetoExcluido
    {
        public string TipoDocumento { get; set; }
        public string NumDocumento { get; set; }
        public string Nombre { get; set; }
        public string? CodActividad { get; set; } // Catalgo de codigo de actividad desde la tabla
        public string? DescActividad { get; set; }
        public Direccion Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        /*
          Tabla  SujetoExcluido
          Id
          IdTipoDocumento --> obtener del catalogo TipoDocumentoIdentificacionReceptores
          NumDocumento
          Nombre
          IdCodActividad --> obtener del catalogo codigo de actividad economica
          Municipio: string
          Departamento: string
          Complemento: string es la direccion del cliente
          Telefono: opcional
          Correo: obligatorio
         */
    }

    public class CuerpoDocumento
    {
        public int NumItem { get; set; }
        public string? Codigo { get; set; } // nullable string since the value can be null
        public int TipoItem { get; set; }
        public decimal Cantidad { get; set; }
        public int UniMedida { get; set; }
       
        public string Descripcion { get; set; }
        public decimal PrecioUni { get; set; }
        public decimal MontoDescu { get; set; }
        public decimal Compra { get; set; }
        /// <summary>
        /// Solo se usara esta propiedad para cuestiones graficas y ver la unidad de medidad en la pantallas
        /// </summary>
        [JsonIgnore]
        public string UnidadMedida { get; set; }
        /*
          tabla se llama Producto
          Id
          Codigo
          IdTipoItem --> tomarlo de una tabla que ya tenga los datos
          IdUniMedida  --> tomarlo de una tabla que ya tenga los datos
          Descripcion
          PrecioUni
         */
    }

    public class Resumen
    {
        public decimal TotalCompra { get; set; }
        public decimal Descu { get; set; }
        public decimal TotalDescu { get; set; }
        public decimal SubTotal { get; set; }
        public decimal IvaRete1 { get; set; }
        public decimal ReteRenta { get; set; }
        public decimal TotalPagar { get; set; }
        public string TotalLetras { get; set; }
        public int CondicionOperacion { get; set; }
        public string? Observaciones { get; set; }
        public object[]? Pagos {  get; set; }
        [JsonIgnore]
        public int IsRenta { get; set; }
    }
}
