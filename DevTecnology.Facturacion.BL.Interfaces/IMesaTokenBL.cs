using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs;
using DevTecnology.Facturacion.EN.PedidoENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IMesaTokenBL
    {
        public Task<MesaToken> ObtenerPorTokenFijoAsync(string tokenFijo);

        Task<int> CrearAsync(MesaTokenDTO dto);
        Task<bool> DesactivarTokenAsync(string token);
        Task<string> ObtenerTokenActivoPorMesaAsync(int idMesa);
        Task MarcarTokenActivoAsync(int idMesa, string token);
        Task CrearTokenDinamicoAsync(int idMesa, string tokenDinamico);
        Task<MesaToken?> ObtenerPorTokenDinamicoAsync(string tokenDinamico);

        public Task<bool> ValidarTokenDinamicoAsync(int idMesa, string tokenDinamico);

    }

}
