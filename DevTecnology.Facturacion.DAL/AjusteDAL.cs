using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.BodegaDTOs;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.DTOs.InventarioDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.InventarioENs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.InventarioDTOs.AjusteDetalleDTO;
using static DevTecnology.Facturacion.BL.DTOs.InventarioDTOs.InventarioMovimientoMantDTO;

namespace DevTecnology.Facturacion.DAL
{
    public class AjusteDAL : IAjusteBL
    {
        private readonly ASCOBRADbContext dbContext;
        public AjusteDAL(ASCOBRADbContext context) => dbContext = context;

        // Método interno para filtrar y paginar
        internal IQueryable<AjusteInventario> QuerySelect(IQueryable<AjusteInventario> pQuery, AjusteBuscarDTO pAjusteBuscar)
        {
            // Filtrar por nombre de producto
            if (!string.IsNullOrWhiteSpace(pAjusteBuscar.Nombre_Producto_Like))
            {
                pQuery = pQuery.Where(a => a.AjusteDetalles.Any(d => d.Producto != null &&
                d.Producto.Descripcion.Contains(pAjusteBuscar.Nombre_Producto_Like)));
            }

            // Filtrar por TipoAjuste
            if (!string.IsNullOrWhiteSpace(pAjusteBuscar.Tipo_Ajuste_Like))
            {
                if (Enum.TryParse<AjusteDetalleDTO.EnumTipoAjuste>(pAjusteBuscar.Tipo_Ajuste_Like, true, out var tipo))
                {
                    pQuery = pQuery.Where(a => a.AjusteDetalles.Any(d => d.TipoAjuste == tipo));
                }
            }
            pQuery = pQuery.OrderByDescending(a => a.Id).AsQueryable(); ;

            if (pAjusteBuscar.Take > 0)
                pQuery = pQuery.Skip(pAjusteBuscar.Skip).Take(pAjusteBuscar.Take);

            return pQuery;
        }

        // Obtener todos los ajustes
        public async Task<List<InventarioAjusteDTO>> ObtenerTodosAsync(AjusteBuscarDTO ajusteBuscarDTO)
        {
            var query = dbContext.InventarioAjustes
                .Include(a => a.Usuario)
                .Include(a => a.Sucursal)
                .Include(a => a.AjusteDetalles)
                    .ThenInclude(d => d.Producto)
                .Include(a => a.AjusteDetalles)
                    .ThenInclude(d => d.Bodega)
                .AsQueryable();

            query = QuerySelect(query, ajusteBuscarDTO);

            var ajustes = await query.ToListAsync();

            return ajustes.Select(MapToDTO).ToList();
        }

        // Obtener un ajuste por Id
        public async Task<InventarioAjusteDTO> ObtenerPorIdAsync(int idAjuste)
        {
            var ajuste = await dbContext.InventarioAjustes
                .Include(a => a.Usuario)
                .Include(a => a.Sucursal)
                .Include(a => a.AjusteDetalles)
                    .ThenInclude(d => d.Producto)
                .Include(a => a.AjusteDetalles)
                    .ThenInclude(d => d.Bodega)
                .FirstOrDefaultAsync(a => a.Id == idAjuste);

            return ajuste == null ? null : MapToDTO(ajuste);
        }

        // Buscar ajustes con paginación y conteo
        public async Task<PaginacionOutputDTO<List<InventarioAjusteDTO>>> BuscarAsync(AjusteBuscarDTO pAjusteBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<InventarioAjusteDTO>> { Data = new List<InventarioAjusteDTO>() };

            var query = dbContext.InventarioAjustes
                .Include(a => a.Usuario)
                .Include(a => a.Sucursal)
                .Include(a => a.AjusteDetalles)
                    .ThenInclude(d => d.Producto)
                .Include(a => a.AjusteDetalles)
                    .ThenInclude(d => d.Bodega)
                .AsQueryable();

            query = QuerySelect(query, pAjusteBuscarDTO);

            var ajustes = await query.ToListAsync();

            if (pAjusteBuscarDTO.IsCount)
            {
                var countQuery = dbContext.InventarioAjustes.AsQueryable();
                pAjusteBuscarDTO.Skip = 0;
                pAjusteBuscarDTO.Take = 0;
                result.Count = await QuerySelect(countQuery, pAjusteBuscarDTO).CountAsync();
            }

            result.Data = ajustes.Select(MapToDTO).ToList();
            return result;
        }

        // Mapear entidad a DTO
        private InventarioAjusteDTO MapToDTO(AjusteInventario a)
        {
            return new InventarioAjusteDTO
            {
                Id = a.Id,
                IdSucursal = a.IdSucursal,
                Fecha = a.Fecha,
                IdUsuario = a.IdUsuario,
                Usuario = a.Usuario == null ? null : new UsuarioMantDTO
                {
                    Id = a.Usuario.Id,
                    Nombre = a.Usuario.Nombre,
                },
                Sucursal = a.Sucursal == null ? null : new SucursalMantDTO
                {
                    Id = a.Sucursal.Id,
                    Nombre = a.Sucursal.Nombre,
                },
                AjusteDetalles = (a.AjusteDetalles ?? new List<AjusteDetalle>())
                    .Select(d => new AjusteDetalleDTO
                    {
                        Id = d.Id,
                        IdProducto = d.IdProducto,
                        IdBodega = d.IdBodega,
                        Cantidad = d.Cantidad,
                        TipoAjuste = d.TipoAjuste,
                        Motivo = d.Motivo,
                        Producto = d.Producto == null ? null : new ProductoMantDTO
                        {
                            Id = d.Producto.Id,
                            Descripcion = d.Producto.Descripcion
                        },
                        Bodega = d.Bodega == null ? null : new BodegaMantDTO
                        {
                            Id = d.Bodega.Id,
                            Nombre = d.Bodega.Nombre
                        }
                    }).ToList()
            };
        }
    }
}