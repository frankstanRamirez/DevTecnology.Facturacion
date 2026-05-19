using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.FacturacionElectronica
{
    public class FEGOSVData
    {
        public long Id { get; set; }
        public string? CodigoGeneracion { get; set; }
        public string? SelloRecibido { get; set; }
        public string? FhProcesamiento { get; set; }
        public DateTime FechaEmision { get; set; }
        public string? Estado { get; set; }
        public string? DocumentoFirmado { get; set; }
        public string? DocumentoJSON { get; set; }
        public string? RespuestaAPIGobJSON { get; set; }
        public string? Comentario { get; set; }
        // Documento asociado
        public long IdRow { get; set; }
        public string? Tabla { get; set; }

        public string? TipoDte {  get; set; }

        // Campo cuando se invalide una factura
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
        public List<FEGOSVDataInvalidacion>? FEGOSVDataInvalidaciones { get; set; }

    }
}
