using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Contigencias
{
    public class ReporteContingencia
    {
        public Identificacion Identificacion { get; set; }
        public Emisor Emisor { get; set; }
        public List<DetalleDTE> DetalleDTE { get; set; }
        public Motivo Motivo { get; set; }
    }

    public class Identificacion
    {
        public int Version { get; set; } = 3;
        public string Ambiente { get; set; } = "";
        public string CodigoGeneracion { get; set; } = "";
        public string FTransmision { get; set; }= "";
        public string HTransmision { get; set; } = "";
    }

    public class Emisor
    {
        public void AsignarInfoConfig(EmisorConfigDTO emisorConfigDTO) {
            Nit = emisorConfigDTO.NIT;
            Nombre = emisorConfigDTO.Nombre;
            TipoEstablecimiento = emisorConfigDTO.TipoEstablecimiento;
            CodEstableMH = emisorConfigDTO.CodEstableMH;
            CodPuntoVenta = emisorConfigDTO.CodPuntoVenta;
            Telefono = emisorConfigDTO.Telefono;
            Correo = emisorConfigDTO.Correo;
        }     
        public string Nit { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string NombreResponsable { get; set; } = "";
        public string TipoDocResponsable { get; set; } = "";
        public string NumeroDocResponsable { get; set; } = "";
        public string TipoEstablecimiento { get; set; } = "";
        public string? CodEstableMH { get; set; }
        public string? CodPuntoVenta { get; set; }
        public string Telefono { get; set; } = "";
        public string Correo { get; set; } = "";
    }

    public class DetalleDTE
    {
        public int NoItem { get; set; }
        public string CodigoGeneracion { get; set; } = "";
        public string TipoDoc { get; set; } = "";
        [JsonIgnore]
        public long IdFactura { get; set; }
        [JsonIgnore]
        public string ComentarioFactura { get; set; } = "";
        [JsonIgnore]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime FechaEmisionDTE { get; set; }
    }

    public class Motivo
    {       
        public string FInicio { get; set; } = "";
        public string FFin { get; set; } = "";
        public string HInicio { get; set; } = "";
        public string HFin { get; set; } = "";
        [Required(ErrorMessage = "Tipo de invalidacion")]
        public int TipoContingencia { get; set; }      
        public string? MotivoContingencia { get; set; }

        [JsonIgnore]
        [Required(ErrorMessage = "Fecha inicio es obligatoria")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime FechaInicio { get; set; }
        [JsonIgnore]
        [Required(ErrorMessage = "Fecha fin es obligatoria")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime FechaFin { get; set; }
    }
}
