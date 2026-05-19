using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;

namespace DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica
{
    public interface IProductoBL
    {
        Task<int> CrearAsync(ProductoMantDTO pProductoMantDTO);
        Task<int> ModificarAsync(ProductoMantDTO pProductoMantDTO);
        Task<int> EliminarAsync(ProductoMantDTO pProductoMantDTO); 
        Task<int> ActivarAsync(ProductoMantDTO pProductoMantDTO); 

        Task<ProductoMantDTO> ObtenerPorIdAsync(ProductoMantDTO pProductoMantDTO);

        Task<PaginacionOutputDTO<List<ProductoMantDTO>>> BuscarAsync(ProductoBuscarDTO pProductoBuscarDTO);

        Task<List<ProductoMantDTO>> ObtenerTodosAsync(int? idSucursal = null, bool incluirInactivos = false);

        Task<List<ProductoAutocompleteDTO>> AutoCompleteProducto(string query, ProductoBuscarDTO pProductoBuscarDTO);

        Task<List<UnidadMedidaMantDTO>> ObtenerUnidadesPorProductoAsync(long idProducto);

        Task<List<UnidadMedidaMantDTO>> ObtenerUnidadesPrecioPorProductoAsync(long idProducto);

        Task<List<ProductoMantDTO>> ObtenerTodosVentaAsync(int? idSucursal = null, bool incluirInactivos = false);

        

    }
}
