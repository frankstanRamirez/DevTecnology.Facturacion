using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    [Table("traslado_bodega")]
    public class TrasladoBodega
    {

        public int Id { get; set; }
        [Column("IdBodegaOrigen")]
        public int IdBodegaOrigen { get; set; }
        [Column("IdBodegaDestino")]
        public int IdBodegaDestino { get; set; }
        public string Referencia { get; set; }
        public string Observaciones { get; set; }
        public string Motivo { get; set; }
        public int IdUsuario { get; set; }
        public DateTime FechaTraslado { get; set; }

        // Relaciones
        public virtual Bodega BodegaOrigen { get; set; }
        public virtual Bodega BodegaDestino { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<TrasladoBodegaDetalle> Detalles { get; set; }
    }
}
