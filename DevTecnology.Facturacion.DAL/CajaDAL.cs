using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.CajaDTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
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
    public class CajaDAL : ICajaBL
    {
        private readonly ASCOBRADbContext dbContext;

        public CajaDAL(ASCOBRADbContext context) => dbContext = context;
        internal IQueryable<Caja> QuerySelect(IQueryable<Caja> pQuery, CajaBuscarDTO pCaja)
        {
            if (pCaja == null)
                return pQuery.OrderByDescending(c => c.Id);

            if (!string.IsNullOrWhiteSpace(pCaja.Nombre_Caja_Like))
                pQuery = pQuery.Where(c => c.Descripcion.Contains(pCaja.Nombre_Caja_Like));

            if (!string.IsNullOrWhiteSpace(pCaja.Activa_Caja_Like))
            {
                // "1" = activas, "0" = inactivas
                if (pCaja.Activa_Caja_Like == "1")
                    pQuery = pQuery.Where(c => c.Activa == true);
                else if (pCaja.Activa_Caja_Like == "0")
                    pQuery = pQuery.Where(c => c.Activa == false);
            }

            if (pCaja.IdSucursal.HasValue && pCaja.IdSucursal.Value > 0)
                pQuery = pQuery.Where(c => c.IdSucursal == pCaja.IdSucursal.Value);

            pQuery = pQuery.OrderByDescending(c => c.Id).AsQueryable();

            if (pCaja.Take > 0)
                pQuery = pQuery.Skip(pCaja.Skip).Take(pCaja.Take).AsQueryable();

            return pQuery;
        }

        public async Task<int> ModificarCajaAsycn(CajaMantDTO pCajaMantDTO)
        {
            var caja = await dbContext.Cajas
                .FirstOrDefaultAsync(c => c.Id == pCajaMantDTO.Id);
            if (caja != null)
            {
                caja.Descripcion = pCajaMantDTO.Descripcion;
                caja.Ubicacion = pCajaMantDTO.Ubicacion;
                caja.Activa = pCajaMantDTO.Activa;

                dbContext.Cajas.Update(caja);
                return await dbContext.SaveChangesAsync();
            }
            throw new NotImplementedException();
        }
        public async Task<int> CrearCajaAsync(CajaMantDTO pCajaMantDTO)
        {
            bool cajaExistente = await dbContext.Cajas
                .AnyAsync(c => c.Descripcion == pCajaMantDTO.Descripcion
                      && c.IdSucursal == pCajaMantDTO.IdSucursal);

            if (cajaExistente)
            {
                return 0;
            }

            Caja caja = new Caja()
            {
                IdSucursal = pCajaMantDTO.IdSucursal,
                Descripcion = pCajaMantDTO.Descripcion,
                Ubicacion = pCajaMantDTO.Ubicacion,
                Activa = true
            };

            dbContext.Cajas.Add(caja);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<PaginacionOutputDTO<List<CajaMantDTO>>> BuscarAsync(CajaBuscarDTO pCajaBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<CajaMantDTO>>();
            result.Data = new List<CajaMantDTO>();

            var select = dbContext.Cajas
                .Include(c => c.Sucursal)
                .AsQueryable();

            select = QuerySelect(select, pCajaBuscarDTO);
            var cajas = await select.ToListAsync();

            if (cajas.Count > 0)
            {
                if (pCajaBuscarDTO.IsCount)
                {
                    pCajaBuscarDTO.Take = 0;
                    var SelectCount = dbContext.Cajas.AsQueryable();
                    result.Count = await QuerySelect(SelectCount, pCajaBuscarDTO).CountAsync();
                }

                cajas.ForEach(c => result.Data.Add(new CajaMantDTO
                {
                    Id = c.Id,
                    IdSucursal = c.IdSucursal,
                    Descripcion = c.Descripcion,
                    Ubicacion = c.Ubicacion,
                    Sucursal = c.Sucursal != null ? new SucursalMantDTO
                    {
                        Id = c.Sucursal.Id,
                        Nombre = c.Sucursal.Nombre
                    } : null
                }));
            }
            return result;
        }
        public async Task<CajaMantDTO> ObtenerCajaPorIdAsync(CajaMantDTO pCajaMantDTO)
        {
            var caja = await dbContext.Cajas
                .Include(s => s.Sucursal)
                .FirstOrDefaultAsync(c => c.Id == pCajaMantDTO.Id);

            if (caja != null)
            {
                return new CajaMantDTO
                {
                    Id = caja.Id,
                    IdSucursal = caja.IdSucursal,
                    Descripcion = caja.Descripcion,
                    Ubicacion = caja.Ubicacion,
                    Activa = caja.Activa,
                    Sucursal = caja.Sucursal != null ? new SucursalMantDTO
                    {
                        Id = caja.Sucursal.Id,
                        Nombre = caja.Sucursal.Nombre
                    } : null
                };
            }
            else
                return new CajaMantDTO();
        }

        public async Task<List<CajaMantDTO>> ObtenerCajasAsync(CajaBuscarDTO pcajaBucarDTO)
        {
            IQueryable<Caja> query = dbContext.Cajas;

            if (pcajaBucarDTO != null && pcajaBucarDTO.IdSucursal > 0)
                query = query.Where(c => c.IdSucursal == pcajaBucarDTO.IdSucursal);

            var cajas = await query.ToListAsync();

            if (cajas != null && cajas.Count > 0)
            {
                return cajas.Select(c => new CajaMantDTO
                {
                    Id = c.Id,
                    Descripcion = c.Descripcion,
                    Ubicacion = c.Ubicacion,
                    Activa = c.Activa
                }).ToList();
            }

            return new List<CajaMantDTO>();
        }

        public async Task<List<CajaMantDTO>> ObtenerCajasPorSucursalAsync(int idSucursal)
        {
            var cajas = await dbContext.Cajas
                .Where(c => c.IdSucursal == idSucursal)
                .Include(c => c.Sucursal)
                .ToListAsync();
            return cajas.Select(c => new CajaMantDTO
            {
                Id = c.Id,
                IdSucursal = c.IdSucursal,
                Descripcion = c.Descripcion,
                Ubicacion = c.Ubicacion,
                Activa = c.Activa,
                Sucursal = new SucursalMantDTO
                {
                    Id = c.Sucursal.Id,
                    Nombre = c.Sucursal.Nombre,
                    IdSucursal = c.Sucursal.Id
                }
            }).ToList();
        }
    }
}
