using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class FEGOSVDataMantDTO
    {
        public long Id { get; set; }
        public string CodigoGeneracion { get; set; }
        public string SelloRecibido { get; set; }
        public String FhProcesamiento { get; set; }
        public DateTime FechaEmision { get; set; }
        public string Estado { get; set; }
        public string DocumentoFirmado { get; set; }
        public string DocumentoJSON { get; set; }
        public string RespuestaAPIGobJSON { get; set; }
        public string Comentario { get; set; }
        // Documento asociado
        public long IdRow { get; set; }
        public string Tabla { get; set; }
        /// <summary>
        /// 01= Factura
        /// 03 = Comprobante de crédito fiscal
        /// 14 =Factura de sujeto excluido
        /// </summary>
		public string? TipoDte { get; set; }
        /// <summary>
        /// 1= NO se realizado ninguna invalidacion o contigencia
        /// 2= SI se realizado una invalidacion 
        /// </summary>
        public byte Invalidacion { get; set; }
        // Campo cuando se guarda  una factura en contigencia, factura solo validas si estan en 1 y 4
        /// <summary>
        /// 1= NO se realizado ninguna  contigencia
        /// 2= Se ha guardado la factura sin sello, sin enviar datos al gobierno, sin enviar evento contigencia al gobierno para resolver
        /// 3= Evento de contigencia enviada, pendiente factura de obtener sello del gobierno
        /// 4= Evento de Contigencia enviada y factura obtuvo su sello del parte del gobierno
        /// </summary>
        public byte Contigencia { get; set; }
        public long? IdContigencia { get; set; }
        public int IdSucursal {  get; set; }
        public List<FEGOSVDataInvalidacionMantDTO>? FEGOSVDataInvalidaciones { get; set; }
	}
    public class FEGOSVDataSearchDTO : PaginacionInputDTO
    {
        public string CodigoGeneracion_Equal { get; set; }
        public string SelloRecibido_Equal { get; set; }
        public string Estado_Equal { get; set; }
        public string Tabla_Equal { get; set; }
        public string Comentario_Like { get; set; }
        public long IdRow_Equal { get; set; }
        public DateTime FechaEmision_Start { get; set; }
        public DateTime FechaEmision_End { get; set; }
		public string TipoDte_Equal { get; set; }
        public byte Invalidacion_Equal { get; set; }
        public byte Contigencia_Equal { get; set; }
    }
}
