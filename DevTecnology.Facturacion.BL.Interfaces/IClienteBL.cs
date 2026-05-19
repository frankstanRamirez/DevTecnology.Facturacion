using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IClienteBL
    {

        public Task<int> CrearAsync(ClienteMantDTO pClienteMantDTO);
        public Task<bool> VerificarExistenciaClienteAsync(ClienteMantDTO pClienteMantDTO);
        public Task<int> ModificarAsync(ClienteMantDTO pClienteMantDTO);
        public Task<int> EliminarAsync(ClienteMantDTO pClienteMantDTO);
        public Task<ClienteMantDTO> ObtenerPorIdAsync(ClienteMantDTO pClienteMantDTO);
        public Task<PaginacionOutputDTO<List<ClienteMantDTO>>> BuscarAsync(ClienteBuscarDTO pClienteBuscarDTO);
        public Task<ClienteMantDTO> ObtenerPorDUIAsync(ClienteMantDTO pClienteMantDTO);
        Task<int> ActivarAsync(ClienteMantDTO pClienteMantDTO);
        public Task<List<DepartamentoDTO>> ObtenerDepartamentosAsync();
        public Task<List<MunicipioDTO>> ObtenerMunicipiosPorDepartamentoAsync(string pDep);
        public Task<ClienteMantDTO> UpdateCorrelativo(ClienteMantDTO pClienteMantDTO, bool IsUpdate = false);
        Task<int> ContarClientesActivosAsync();
        Task<ClienteMantDTO> ObtenerClienteVariosAsync();
        public Task<List<ClienteMantDTO>> ObtenerTodosAsync(ClienteBuscarDTO clienteBuscarDTO);

    }
}
