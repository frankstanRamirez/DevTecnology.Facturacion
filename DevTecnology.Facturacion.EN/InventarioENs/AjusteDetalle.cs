using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.InventarioDTOs.AjusteDetalleDTO;

namespace DevTecnology.Facturacion.EN.InventarioENs
{
    public class AjusteDetalle
    {
        public int Id { get; set; }
        public int IdAjuste { get; set; }
        public int IdProducto { get; set; }
        public int IdBodega { get; set; }
        public decimal Cantidad { get; set; }
        public string Motivo { get; set; }
        public EnumTipoAjuste TipoAjuste { get; set; }

        public virtual AjusteInventario? Ajuste { get; set; }
        public virtual Producto? Producto { get; set; }
        public virtual Bodega? Bodega { get; set; }
    }
}
