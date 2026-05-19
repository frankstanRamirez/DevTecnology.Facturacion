using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CompraDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface ICompraBL
    {
        public Task<CompraMantDTO> UpdateCorrelativo(CompraMantDTO pCompra, bool IsUpdate = false);
        public Task<long> GuardarCompraAsync(CompraMantDTO compraMantDTO);
        public Task<decimal> ObtenerTotalCompraHoyAsync();
        public Task<CompraMantDTO> ObtenerCompraPorIdAsync(int id);
        Task AnularCompraAsync(long idCompra);
        Task<decimal> ObtenerTotalComprasAnuladasHoyAsync();
        Task<PaginacionOutputDTO<List<CompraMantDTO>>> BuscarAsync(CompraBuscarDTO pCompra);
        public Task<long> ImportarCompraJsonAsync(FacturaDTO dte, int sucursalId);
        Task<PaginacionOutputDTO<List<LibroCompraDTO>>> GenerarLibroComprasAsync(CompraBuscarDTO pCompra);
    }
}
