using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.VentaDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IVentaBL
    {
        public Task<VentaMantDTO> ObtenerVentaPorIdParaFE(Int64 id);
        public Task<VentaMantDTO> UpdateCorrelativo(VentaMantDTO pVenta, bool IsUpdate = false);
        public Task<long> GuardarVentaAsync(VentaMantDTO ventaMantDTO);
        public Task<PaginacionOutputDTO<List<VentaMantDTO>>> BuscarAsync(VentaBuscarDTO pventaBuscarDTO);
        public  Task<VentaMantDTO> ObtenerVentaPorIdAsync(int id);
        Task AnularVentaAsync(long idVenta);
        Task<int> ObtenerTotalVentasAnuladasHoyAsync(int idSucursal);
        public  Task<decimal> ObtenerTotalVentasHoyAsync(int? idSuc);
        public  Task MarcarVentaFacturadaAsync(long idVenta);


    }
}
