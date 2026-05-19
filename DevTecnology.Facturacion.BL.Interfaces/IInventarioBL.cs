using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IInventarioBL
    {
        Task<int> GuardarInventarioYMovimientoAsync(InventarioMantDTO pInventario);
        public Task ActualizarInventarioPorVentaAsync(InventarioMantDTO pInventario);
        public Task<List<InventarioReporteDTO>> ObtenerReporteInventarioAsync(InventarioFiltroDTO inventarioReporteDTO);
        public Task ActualizarInventarioPorCompraAsync(InventarioMantDTO pInventario);
        public Task RestarInventarioPorCompraAnuladaAsync(InventarioMantDTO pInventario);
        Task DevolverInventarioPorAnulacionVentaAsync(InventarioMantDTO inventarioDTO);
        public Task<List<InventarioVendidoDTO>> ObtenerReporteInventarioConComponentesAsync(DateTime desde, DateTime hasta);
        public Task<bool> TrasladarInventarioAsync(TrasladoBodegaDTO traslado);
        Task<List<KardexProductoDTO>> ObtenerKardexAsync(int idProducto, int? idBodega = null, DateTime? desde = null, DateTime? hasta = null);
        Task<bool> AjusteInventarioAsync(InventarioAjusteDTO inventarioDTO, int idUsuario);
    }
}
