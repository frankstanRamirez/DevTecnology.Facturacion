using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs
{
    public class ProductoAutocompleteDTO
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public byte TipoImpuesto { get; set; }

    }
}
