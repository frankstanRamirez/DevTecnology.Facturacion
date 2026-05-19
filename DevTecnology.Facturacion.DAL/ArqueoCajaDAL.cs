using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.DTOs.UsuarioDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.CajaENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public class ArqueoCajaDAL : IArqueoCajaBL
    {
        readonly ASCOBRADbContext dbContext;
        public ArqueoCajaDAL(ASCOBRADbContext context) => dbContext = context;

        internal IQueryable<ArqueoCaja> QuerySelect(IQueryable<ArqueoCaja> pQuery, ArqueoCajaBuscarDTO pArqueoBuscar)
        {

            if (pArqueoBuscar == null)
                return pQuery.OrderByDescending(a => a.Id);
            //if (!string.IsNullOrWhiteSpace(pArqueoBuscar.Usuario_Like))
            //    pQuery = pQuery.Where(a => a.Usuario.Nombre.Contains(pArqueoBuscar.Usuario_Like));

            if (pArqueoBuscar.Estado_Like.HasValue)
                pQuery = pQuery.Where(a => a.Tipo == pArqueoBuscar.Estado_Like);

            if (pArqueoBuscar.FechaDesde_Like.HasValue)
            {
                var fechaDesde = pArqueoBuscar.FechaDesde_Like.Value.Date;
                pQuery = pQuery.Where(a => a.FechaHora >= fechaDesde);
            }

            if (pArqueoBuscar.FechaHasta_Like.HasValue)
            {
                var fechaHasta = pArqueoBuscar.FechaHasta_Like.Value.Date.AddDays(1).AddTicks(-1);
                pQuery = pQuery.Where(a => a.FechaHora <= fechaHasta);
            }

            if (pArqueoBuscar.IdUsuario.HasValue)
                pQuery = pQuery.Where(a => a.IdUsuario == pArqueoBuscar.IdUsuario.Value);

            //if (pArqueoBuscar.IdSucursal.HasValue)
            //    pQuery = pQuery.Where(a => a.TurnoCaja.Caja.IdSucursal == pArqueoBuscar.IdSucursal.Value);

            pQuery = pQuery.OrderByDescending(a => a.Id);

            // Paginación
            if (pArqueoBuscar.Take > 0)
                pQuery = pQuery.Skip(pArqueoBuscar.Skip).Take(pArqueoBuscar.Take);

            return pQuery;
        }

        public async Task<PaginacionOutputDTO<List<ArqueoCajaDTO>>> BuscarAsync(ArqueoCajaBuscarDTO pArqueoBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<ArqueoCajaDTO>>();
            result.Data = new List<ArqueoCajaDTO>();

            var select = dbContext.ArqueoCajas
                .Include(a => a.TurnoCaja)
                    .ThenInclude(t => t.Caja)
                        .ThenInclude(c => c.Sucursal)
                .Include(a => a.TurnoCaja)
                    .ThenInclude(t => t.Usuario)
                .Include(a => a.Usuario)
                .AsQueryable();

            select = QuerySelect(select, pArqueoBuscarDTO);

            var arqueos = await select.ToListAsync();

            if (arqueos.Count > 0)
            {
                if (pArqueoBuscarDTO.IsCount)
                {
                    pArqueoBuscarDTO.Take = 0;
                    var selectCount = dbContext.ArqueoCajas.AsQueryable();
                    result.Count = await QuerySelect(selectCount, pArqueoBuscarDTO).CountAsync();
                }

                arqueos.ForEach(a => result.Data.Add(new ArqueoCajaDTO
                {
                    Id = a.Id,
                    IdTurno = a.IdTurno,
                    FechaHora = a.FechaHora,
                    IdUsuario = a.IdUsuario,
                    MontoEsperado = a.MontoEsperado,
                    MontoContado = a.MontoContado,
                    Diferencia = a.Diferencia,
                    Tipo = a.Tipo,
                    Observacion = a.Observacion,
                    Usuario = new UsuarioMantDTO
                    {
                        Id = a.Usuario.Id,
                        Nombre = a.Usuario.Nombre,
                        Apellido = a.Usuario.Apellido
                    },
                    TurnoCaja = new TurnoCajaMantDTO
                    {
                        Id = a.TurnoCaja.Id,
                        IdCaja = a.TurnoCaja.IdCaja,
                        Caja = new CajaMantDTO
                        {
                            Id = a.TurnoCaja.Caja.Id,
                            Descripcion = a.TurnoCaja.Caja.Descripcion,
                            Ubicacion = a.TurnoCaja.Caja.Ubicacion,
                            Sucursal =  new SucursalMantDTO
                            {
                                Id = a.TurnoCaja.Caja.Sucursal.Id,
                                Nombre = a.TurnoCaja.Caja.Sucursal.Nombre,
                                Direccion = a.TurnoCaja.Caja.Sucursal.Direccion,
                                Telefono = a.TurnoCaja.Caja.Sucursal.Telefono,
                            }
                        },
                        Usuario = new UsuarioMantDTO
                        {
                            Id = a.TurnoCaja.Usuario.Id,
                            Nombre = a.TurnoCaja.Usuario.Nombre,
                            Apellido = a.TurnoCaja.Usuario.Apellido
                        }
                    }
                }));
            }

            return result;
        }

        public async Task<List<ArqueoCajaDTO>> ObtenerTodosAsync(ArqueoCajaBuscarDTO pArqueoBuscarDTO)
        {
            //var arqueos = await dbContext.ArqueoCajas
            //    .ToListAsync();
            var select = dbContext.ArqueoCajas.AsQueryable();
            select = QuerySelect(select, pArqueoBuscarDTO);

            var arqueos = await select.ToListAsync();

            if (arqueos != null && arqueos.Count > 0)
            {
                var list = new List<ArqueoCajaDTO>();

                arqueos.ForEach(a => list.Add(new ArqueoCajaDTO
                {
                    Id = a.Id,
                    IdTurno = a.IdTurno,
                    FechaHora = a.FechaHora,
                    IdUsuario = a.IdUsuario,
                    MontoEsperado = a.MontoEsperado,
                    MontoContado = a.MontoContado,
                    Diferencia = a.Diferencia,
                    Tipo = a.Tipo,
                    Observacion = a.Observacion
                }));

                return list;
            }
            else
            {
                return new List<ArqueoCajaDTO>();
            }
        }
    }
}
