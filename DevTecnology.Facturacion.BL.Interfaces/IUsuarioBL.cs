using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.PermisoDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;

namespace DevTecnology.Facturacion.BL.Interfaces
{
    public interface IUsuarioBL
    {
        public Task<int> CrearAsync(UsuarioMantDTO pUsuario);
        public Task<int> ModificarAsync(UsuarioMantDTO pUsuario);
        public Task<int> EliminarAsync(UsuarioMantDTO pUsuario);
        public Task<UsuarioMantDTO> ObtenerPorIdAsync(UsuarioMantDTO pUsuario);
        public Task<PaginacionOutputDTO<List<UsuarioMantDTO>>> BuscarAsync(UsuarioBuscarDTO pUsuario);

        public Task<UsuarioMantDTO> LoginAsync(UsuarioLoginDTO pUsuario);
        public Task<int> CambiarPasswordAsync(UsuarioCambiarPasswordDTO pUsuario);
        public Task<UsuarioMantDTO> ObtenerPorDUIAsync(UsuarioMantDTO pUsuario);
        public Task<bool> UsuarioPuedeAccederSucursalAsync(int idUsuario, int idSucursalSolicitada);
        Task<List<SucursalMantDTO>> ObtenerTodasSucursalesAsync();
        public Task<List<PermisoDTO>> ObtenerTodosPermisosAsync();
        Task AsignarSucursalesUsuarioAsync(int idUsuario, List<int> sucursalesSeleccionadas);
        Task RemoverSucursalesUsuarioAsync(int idUsuario);
        Task<List<int>> ObtenerIdsSucursalesPorUsuarioAsync(int idUsuario);
        public Task<List<int>> ObtenerPermisosUsuarioAsync(int idUsuario);



    }
}
