using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.SucursalDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public class SucursalDAL : ISucursalBL
    {
        readonly ASCOBRADbContext dbContext;
        public SucursalDAL(ASCOBRADbContext pDb)
        {
            dbContext = pDb;
        }

        internal IQueryable<Sucursal> QuerySelect(IQueryable<Sucursal> pQuery, SucursalBuscarDTO pSucursal)
        {
            if (!string.IsNullOrWhiteSpace(pSucursal.Codigo_Sucursal_Like))
                pQuery = pQuery.Where(s => s.Codigo.Contains(pSucursal.Codigo_Sucursal_Like));

            if (!string.IsNullOrWhiteSpace(pSucursal.Nombre_Sucursal_Like))
                pQuery = pQuery.Where(s => s.Nombre.Contains(pSucursal.Nombre_Sucursal_Like));

            pQuery = pQuery.OrderByDescending(s => s.Id).AsQueryable();
            if (pSucursal.Take > 0)
                pQuery = pQuery.Skip(pSucursal.Skip).Take(pSucursal.Take).AsQueryable();
            return pQuery;
        }

        public async Task<List<SucursalMantDTO>> ObtenerTodosAsync()
        {
            var sucursales = await dbContext.Sucursales.ToListAsync();

            if (sucursales != null && sucursales.Count > 0)
            {
                var list = new List<SucursalMantDTO>();

                sucursales.ForEach(s => list.Add(new SucursalMantDTO
                {
                    Id = s.Id,
                    Codigo = s.Codigo,
                    Nombre = s.Nombre,
                    Direccion = s.Direccion,
                    Telefono = s.Telefono,
                    LogoBytes = s?.LogoBytes, 
                }));
                return list;
            }
            else
            return new List<SucursalMantDTO>();
        }

        public async Task<PaginacionOutputDTO<List<SucursalMantDTO>>> BuscarAsync(SucursalBuscarDTO pSucursalBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<SucursalMantDTO>>
            {
                Data = new List<SucursalMantDTO>()
            };

            var select = dbContext.Sucursales.AsQueryable();
            select = QuerySelect(select, pSucursalBuscarDTO);
            var sucursales = await select.ToListAsync();

            if (sucursales.Count > 0)
            {
                if (pSucursalBuscarDTO.IsCount)
                {
                    pSucursalBuscarDTO.Take = 0;
                    var selectCount = dbContext.Sucursales.AsQueryable();
                    result.Count = await QuerySelect(selectCount, pSucursalBuscarDTO).CountAsync();
                }

                sucursales.ForEach(s => result.Data.Add(new SucursalMantDTO
                {
                    Id = s.Id,
                    Codigo = s.Codigo,
                    Nombre = s.Nombre,
                    Direccion = s.Direccion,
                    Telefono = s.Telefono,
                    LogoBytes = s?.LogoBytes, 
                }));
            }
            return result;
        }
        public async Task<List<SucursalMantDTO>> ObtenerSucursalesPorUsuarioAsync(int idUsuario)
        {
            return await dbContext.UsuarioSucursales
                .Where(us => us.IdUsuario == idUsuario)
                .Join(dbContext.Sucursales,
                      us => us.IdSucursal,
                      s => s.Id,
                      (us, s) => new SucursalMantDTO
                      {
                          Id = s.Id,
                          Codigo = s.Codigo,
                          Nombre = s.Nombre,
                          Direccion = s.Direccion,
                          Telefono = s.Telefono,
                          LogoBytes = s.LogoBytes, 
                      })
                .ToListAsync();
        }
        public async Task<SucursalMantDTO?> ObtenerPorIdAsync(int? id)
        {
            if (id == null)
                return null;

            var sucursal = await dbContext.Sucursales
                .FirstOrDefaultAsync(s => s.Id == id.Value);

            if (sucursal == null)
                return null;

            return new SucursalMantDTO
            {
                Id = sucursal.Id,
                Codigo = sucursal.Codigo,
                Nombre = sucursal.Nombre,
                Direccion = sucursal.Direccion,
                Telefono = sucursal.Telefono,
                LogoBytes = sucursal.LogoBytes, 
            };
        }
        public async Task<int> CrearAsync(SucursalMantDTO pSucursalMantDTO)
        {
            bool sucursalExistente = await dbContext.Sucursales
                .AnyAsync(s => s.Nombre == pSucursalMantDTO.Nombre);

            if (sucursalExistente)
            {
                throw new InvalidOperationException("Ya existe una sucursal con ese nombre.");
            }

            bool codigoExistente = await dbContext.Sucursales
                .AnyAsync(s => s.Codigo == pSucursalMantDTO.Codigo);

            if (codigoExistente)
            {
                throw new InvalidOperationException("Ya existe una sucursal con ese código.");
            }

            var sucursal = new Sucursal
            {
                Codigo = pSucursalMantDTO.Codigo,
                Nombre = pSucursalMantDTO.Nombre,
                Direccion = pSucursalMantDTO.Direccion,
                Telefono = pSucursalMantDTO.Telefono,
                LogoBytes = pSucursalMantDTO?.LogoBytes, 
            };

            dbContext.Add(sucursal);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> ModificarAsync(SucursalMantDTO pSucursalMantDTO)
        {
            var sucursal = await dbContext.Sucursales
                .FirstOrDefaultAsync(s => s.Id == pSucursalMantDTO.Id);

            if (sucursal == null)
                return 0;

            bool nombreDuplicado = await dbContext.Sucursales
                .AnyAsync(s => s.Nombre == pSucursalMantDTO.Nombre && s.Id != pSucursalMantDTO.Id);

            if (nombreDuplicado)
            {
                throw new InvalidOperationException("Ya existe otra sucursal con ese nombre.");
            }

            bool codigoDuplicado = await dbContext.Sucursales
                .AnyAsync(s => s.Codigo == pSucursalMantDTO.Codigo && s.Id != pSucursalMantDTO.Id);

            if (codigoDuplicado)
            {
                throw new InvalidOperationException("Ya existe otra sucursal con ese código.");
            }
            sucursal.Codigo = pSucursalMantDTO.Codigo;
            sucursal.Nombre = pSucursalMantDTO.Nombre;
            sucursal.Direccion = pSucursalMantDTO.Direccion;
            sucursal.Telefono = pSucursalMantDTO.Telefono;

            if (pSucursalMantDTO.LogoBytes != null)
            {
                sucursal.LogoBytes = pSucursalMantDTO.LogoBytes;
            }
            else if (pSucursalMantDTO.LogoBytes == null &&
                     string.IsNullOrEmpty(pSucursalMantDTO.ImagenBase64))
            {
                sucursal.LogoBytes = null;
            }
            
            dbContext.Sucursales.Update(sucursal);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> EliminarAsync(int id)
        {
            var sucursal = await dbContext.Sucursales
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sucursal == null)
                return 0;

            bool tieneUsuarios = await dbContext.UsuarioSucursales
                .AnyAsync(us => us.IdSucursal == id);

            if (tieneUsuarios)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar la sucursal porque tiene usuarios asociados.");
            }

            dbContext.Sucursales.Remove(sucursal);
            return await dbContext.SaveChangesAsync();
        }
    }
}