using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.BL.DTOs.ProveedorDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.EN.ProveedorENs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public class ProveedorDAL: IProveedorBL
    {
        readonly ASCOBRADbContext dbContext;
        public ProveedorDAL(ASCOBRADbContext context) => dbContext = context;

        internal IQueryable<Proveedor> QuerySelect(IQueryable<Proveedor> pQuery, ProveedorBuscarDTO pProveedorBuscar)
        {
            if (!string.IsNullOrWhiteSpace(pProveedorBuscar.NRC))
                pQuery = pQuery.Where(s => s.NRC.Contains(pProveedorBuscar.NRC));

            if (!string.IsNullOrWhiteSpace(pProveedorBuscar.Nombre_Comercial_Like))
                pQuery = pQuery.Where(s => s.NombreComercial.Contains(pProveedorBuscar.Nombre_Comercial_Like));

            if (!string.IsNullOrWhiteSpace(pProveedorBuscar.Nombre_Like))
                pQuery = pQuery.Where(s => s.Nombre.Contains(pProveedorBuscar.Nombre_Like));

            if (pProveedorBuscar.NIT_Like != null)
                pQuery = pQuery.Where(s => s.NIT == pProveedorBuscar.NIT_Like);

            pQuery = pQuery.OrderByDescending(s => s.Id).AsQueryable();

            if (pProveedorBuscar.Estado == 1 || pProveedorBuscar.Estado == 0)
                pQuery = pQuery.Where(s => s.Estado == pProveedorBuscar.Estado);


            if (pProveedorBuscar.Take > 0)
                pQuery = pQuery.Skip(pProveedorBuscar.Skip).Take(pProveedorBuscar.Take).AsQueryable();

            return pQuery;
        }
        public async Task<PaginacionOutputDTO<List<ProveedorMantDTO>>> BuscarAsync(ProveedorBuscarDTO pProveedorBuscarDTO)
        {
            var result = new PaginacionOutputDTO<List<ProveedorMantDTO>>();

            result.Data = new List<ProveedorMantDTO>();
            var select = dbContext.Proveedores.AsQueryable();
            select = QuerySelect(select, pProveedorBuscarDTO);
            
            var proveedores = await select.ToListAsync();
            if (proveedores.Count > 0)
            {
                if (pProveedorBuscarDTO.IsCount)
                {
                    pProveedorBuscarDTO.Take = 0;
                    var selectCount = dbContext.Proveedores.AsQueryable();
                    result.Count = await QuerySelect(selectCount, pProveedorBuscarDTO).CountAsync();
                }

                proveedores.ForEach(s => result.Data.Add(new ProveedorMantDTO
                {
                    Id = s.Id,
                    NIT = s.NIT,
                    NRC = s.NRC,
                    IdCodActividad = s.IdCodActividad,
                    DescActividad = s.DescActividad,
                    NombreComercial = s.NombreComercial,
                    Municipio = s.Municipio,
                    Complemento = s.Complemento,
                    Departamento = s.Departamento,
                    CodEstable = s.CodEstable,
                    CodPuntoVenta = s.CodPuntoVenta,
                    CodEstableMH = s.CodEstableMH,
                    CodPuntoVentaMH = s.CodEstableMH,
                    Correo = s.Correo,
                    Nombre = s.Nombre,
                    Telefono = s.Telefono,
                    TipoEstablecimiento = s.Telefono,
                    Estado = s.Estado
                   
                }));
            }
            return result;
        }
        public async Task<int> CrearAsync(ProveedorMantDTO pProveedor)
        {
           
            bool proveedorExistente = await dbContext.Proveedores.AnyAsync(c => c.Nombre == pProveedor.Nombre);
            if (proveedorExistente)
            {
                return 0;
            }
          

            Proveedor proveedor = new Proveedor()
            {
                Nombre = pProveedor.Nombre,
                Departamento = pProveedor.Departamento,
                Correo = pProveedor.Correo,
                NIT = pProveedor.NIT,
                NRC = pProveedor.NRC,
                IdCodActividad = pProveedor.IdCodActividad,
                DescActividad = pProveedor.DescActividad,
                NombreComercial = pProveedor.NombreComercial,
                Municipio = pProveedor.Municipio,
                Complemento = pProveedor.Complemento,
                CodEstable = pProveedor.CodEstable,
                CodEstableMH = pProveedor.CodEstableMH,
                CodPuntoVenta = pProveedor.CodPuntoVenta,
                CodPuntoVentaMH = pProveedor.CodPuntoVentaMH,
                Telefono = pProveedor.Telefono,
                TipoEstablecimiento = pProveedor.TipoEstablecimiento,
                Estado = (byte)1
            };


            dbContext.Add(proveedor);
            return await dbContext.SaveChangesAsync();
        }
        public async Task<int> EliminarAsync(ProveedorMantDTO pProveedor)
        {

            var proveedor = await dbContext.Proveedores.Where(s => s.Id == pProveedor.Id)
              .FirstOrDefaultAsync();
            if (proveedor != null && proveedor.Id != 0)
            {
                proveedor.Estado = 0;
                dbContext.Proveedores.Update(proveedor);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }
        public async Task<int> ModificarAsync(ProveedorMantDTO pProveedorMantDTO)
        {
            var proveedor = await dbContext.Proveedores
                .FirstOrDefaultAsync(p => p.Id == pProveedorMantDTO.Id);

            if (proveedor != null && proveedor.Id != 0)
            {
                proveedor.Nombre = pProveedorMantDTO.Nombre;
                proveedor.Departamento = pProveedorMantDTO.Departamento;
                proveedor.Correo = pProveedorMantDTO.Correo;
                proveedor.NIT = pProveedorMantDTO.NIT;
                proveedor.NRC = pProveedorMantDTO.NRC;
                proveedor.IdCodActividad = pProveedorMantDTO.IdCodActividad;
                proveedor.DescActividad = pProveedorMantDTO.DescActividad;
                proveedor.NombreComercial = pProveedorMantDTO.NombreComercial;
                proveedor.Municipio = pProveedorMantDTO.Municipio;
                proveedor.Complemento = pProveedorMantDTO.Complemento;
                proveedor.CodEstable = pProveedorMantDTO.CodEstable;
                proveedor.CodEstableMH = pProveedorMantDTO.CodEstableMH;
                proveedor.CodPuntoVenta = pProveedorMantDTO.CodPuntoVenta;
                proveedor.CodPuntoVentaMH = pProveedorMantDTO.CodPuntoVentaMH;
                proveedor.Telefono = pProveedorMantDTO.Telefono;
                proveedor.TipoEstablecimiento = pProveedorMantDTO.TipoEstablecimiento;
                proveedor.Estado = pProveedorMantDTO.Estado;

                dbContext.Update(proveedor);
                return await dbContext.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }
        public async Task<ProveedorMantDTO> ObtenerPorIdAsync(ProveedorMantDTO pProveedorMantDTO)
        {
            var proveedor = await dbContext.Proveedores
                //.Include(s => s.AlgunaRelacion) // Incluye si tienes relaciones hijas
                .FirstOrDefaultAsync(p => p.Id == pProveedorMantDTO.Id);

            if (proveedor != null && proveedor.Id != 0)
            {
                return new ProveedorMantDTO
                {
                    Id = proveedor.Id,
                    Nombre = proveedor.Nombre,
                    Departamento = proveedor.Departamento,
                    Correo = proveedor.Correo,
                    NIT = proveedor.NIT,
                    NRC = proveedor.NRC,
                    IdCodActividad = proveedor.IdCodActividad,
                    DescActividad = proveedor.DescActividad,
                    NombreComercial = proveedor.NombreComercial,
                    Municipio = proveedor.Municipio,
                    Complemento = proveedor.Complemento,
                    CodEstable = proveedor.CodEstable,
                    CodEstableMH = proveedor.CodEstableMH,
                    CodPuntoVenta = proveedor.CodPuntoVenta,
                    CodPuntoVentaMH = proveedor.CodPuntoVentaMH,
                    Telefono = proveedor.Telefono,
                    TipoEstablecimiento = proveedor.TipoEstablecimiento,
                    Estado = proveedor.Estado
                };
            }
            else
            {
                return new ProveedorMantDTO();
            }
        }
        public async Task<ProveedorMantDTO> ObtenerPorNITAsync(ProveedorMantDTO pProveedorMantDTO)
        {
            var proveedor = await dbContext.Proveedores
                .FirstOrDefaultAsync(p => p.NIT == pProveedorMantDTO.NIT);

            if (proveedor != null && proveedor.NIT != null)
            {
                return new ProveedorMantDTO
                {
                    Id = proveedor.Id,
                    Nombre = proveedor.Nombre,
                    Departamento = proveedor.Departamento,
                    Correo = proveedor.Correo,
                    NIT = proveedor.NIT,
                    NRC = proveedor.NRC,
                    IdCodActividad = proveedor.IdCodActividad,
                    DescActividad = proveedor.DescActividad,
                    NombreComercial = proveedor.NombreComercial,
                    Municipio = proveedor.Municipio,
                    Complemento = proveedor.Complemento,
                    CodEstable = proveedor.CodEstable,
                    CodEstableMH = proveedor.CodEstableMH,
                    CodPuntoVenta = proveedor.CodPuntoVenta,
                    CodPuntoVentaMH = proveedor.CodPuntoVentaMH,
                    Telefono = proveedor.Telefono,
                    TipoEstablecimiento = proveedor.TipoEstablecimiento,
                    Estado = proveedor.Estado

                };
            }
            else
            {
                return new ProveedorMantDTO();
            }
        }
        public async Task<List<ProveedorMantDTO>> ObtenerTodosAsync(ProveedorBuscarDTO proveedorBuscarDTO)
        {
            var proveedores = await dbContext.Proveedores
                .Where(s => s.Estado == proveedorBuscarDTO.Estado) 
                .ToListAsync();

            if (proveedores != null && proveedores.Count > 0)
            {
                var list = new List<ProveedorMantDTO>();

                proveedores.ForEach(s => list.Add(new ProveedorMantDTO
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Departamento = s.Departamento,
                    Correo = s.Correo,
                    NIT = s.NIT,
                    NRC = s.NRC,
                    IdCodActividad = s.IdCodActividad,
                    DescActividad = s.DescActividad,
                    NombreComercial = s.NombreComercial,
                    Municipio = s.Municipio,
                    Complemento = s.Complemento,
                    CodEstable = s.CodEstable,
                    CodEstableMH = s.CodEstableMH,
                    CodPuntoVenta = s.CodPuntoVenta,
                    CodPuntoVentaMH = s.CodPuntoVentaMH,
                    Telefono = s.Telefono,
                    TipoEstablecimiento = s.TipoEstablecimiento,
                    Estado = s.Estado
                }));

                return list;
            }
            else
            {
                return new List<ProveedorMantDTO>();
            }
        }

        public async Task<int> ActivarAsync(ProveedorMantDTO pProveedorMantDTO)
        {
            var proveedores = await dbContext.Proveedores.FirstOrDefaultAsync(s => s.Id == pProveedorMantDTO.Id);

            if (proveedores != null)
            {
                proveedores.Estado = 1;
                dbContext.Proveedores.Update(proveedores);
                return await dbContext.SaveChangesAsync();
            }
            else
            {
                return 0;
            }
        }

    }
}
