using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Anulacion
{
    public class Identificacion
    {       
        public int Version { get; set; }      
        public string Ambiente { get; set; }       
        public string CodigoGeneracion { get; set; }       
        public string FecAnula { get; set; }       
        public string HorAnula { get; set; }
    }
    public class Emisor
    {       
        public Emisor() { }
        public Emisor(EmisorConfigDTO emisorConfig) {
            Nit = emisorConfig.NIT;
            Nombre=emisorConfig.Nombre;
            NomEstablecimiento = emisorConfig.NombreComercial;
            TipoEstablecimiento = emisorConfig.TipoEstablecimiento;           
            CodEstableMH = emisorConfig.CodEstableMH;
            CodEstable = emisorConfig.CodEstable;
            CodPuntoVentaMH = emisorConfig.CodPuntoVentaMH;
            CodPuntoVenta = emisorConfig.CodPuntoVenta;
            Telefono = emisorConfig.Telefono;
            Correo = emisorConfig.Correo;
        }
        public string Nit { get; set; }       
        public string Nombre { get; set; }
        public string TipoEstablecimiento { get; set; }
        public string NomEstablecimiento { get; set; }
        public string CodEstableMH { get; set; }
        public string CodEstable { get; set; }
        public string CodPuntoVentaMH { get; set; }
        public string CodPuntoVenta { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
    }

    public class Documento
    {       
        public string TipoDte { get; set; }
        public string CodigoGeneracion { get; set; }
        public string SelloRecibido { get; set; }
        public string NumeroControl { get; set; }
        public string FecEmi { get; set; }
        public decimal? MontoIva { get; set; }
        public string CodigoGeneracionR { get; set; }
        public string TipoDocumento { get; set; }
       
        public string NumDocumento { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
    }

    public class Motivo
    {
        [Required(ErrorMessage = "Tipo de invalidacion")]
        public int TipoAnulacion { get; set; }       
        public string? MotivoAnulacion { get; set; }
        [Required(ErrorMessage = "Nombre es obligatorio")]
        public string NombreResponsable { get; set; }
        [Required(ErrorMessage = "Tipo de documento es obligatorio")]
        public string TipDocResponsable { get; set; }
        [Required(ErrorMessage = "Numero documento es obligatorio")]
        public string NumDocResponsable { get; set; }
        [Required(ErrorMessage = "Nombre es obligatorio")]
        public string NombreSolicita { get; set; }
        [Required(ErrorMessage = "Tipo de documento es obligatorio")]
        public string TipDocSolicita { get; set; }
        [Required(ErrorMessage = "Numero documento es obligatorio")]
        public string NumDocSolicita { get; set; }
    }
    public class AnulacionFactura
    {
        public Identificacion Identificacion { get; set; }

        public Emisor Emisor { get; set; }

        public Documento Documento { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Sello { get; set; } = null;
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Firma { get; set; } = null;
        public Motivo Motivo { get; set; }
        [JsonIgnore]
        public long IdFactura { get; set; }
        [JsonIgnore]
        public string? CodigoGeneracionAnular { get; set; }
        [JsonIgnore]
        public string? SelloAnular { get; set; }
        [JsonIgnore]
        public DateTime FechaEmisionAnular { get; set; }
        [JsonIgnore]
        public string? TipoDTE { get;set; }
    }
}
