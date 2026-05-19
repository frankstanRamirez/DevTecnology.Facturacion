using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.EN.FacturacionElectronica;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.EN.FacturacionElectronica.FEFSEENs;
using DevTecnology.Facturacion.BL.DTOs.ClienteDTOs;
using DevTecnology.Facturacion.EN;
using DevTecnology.Facturacion.BL.DTOs;

namespace DevTecnology.Facturacion.DAL.FacturacionElectronica.FEFSE
{
    public class SujetoExcluidoDAL : ISujetoExcluidoBL
    {
        private readonly ASCOBRADbContext _dbContext;

        public SujetoExcluidoDAL(ASCOBRADbContext context) => _dbContext = context;

       
       internal IQueryable<SujetoExcluido> QuerySelect(IQueryable<SujetoExcluido> query, SujetoExcluidoBuscarDTO pSujetoExcluido)
        {
            if (!string.IsNullOrWhiteSpace(pSujetoExcluido.Nombre_SujetoExcluido_Like))
                query = query.Where(s => s.Nombre.Contains(pSujetoExcluido.Nombre_SujetoExcluido_Like));

            if (!string.IsNullOrWhiteSpace(pSujetoExcluido.NumeroDocumento_SujetoExcluido_Like))
                query = query.Where(s => s.NumDocumento.Contains(pSujetoExcluido.NumeroDocumento_SujetoExcluido_Like));

            if (!string.IsNullOrWhiteSpace(pSujetoExcluido.Telefono_SujetoExcluido_Like))
                query = query.Where(s => s.Telefono.Contains(pSujetoExcluido.Telefono_SujetoExcluido_Like));

            query = query.OrderByDescending(s => s.Id); 
            if (pSujetoExcluido.Take > 0)
                query = query.Skip(pSujetoExcluido.Skip).Take(pSujetoExcluido.Take); 

            return query;
        }


        public async Task<PaginacionOutputDTO<List<SujetoExcluidoMantDTO>>> BuscarAsync(SujetoExcluidoBuscarDTO pSujetoExcluido)
        {
            if (pSujetoExcluido == null)
                throw new ArgumentNullException(nameof(pSujetoExcluido));

            var result = new PaginacionOutputDTO<List<SujetoExcluidoMantDTO>> { Data = new List<SujetoExcluidoMantDTO>() };

            var query = _dbContext.SujetoExcluidos.AsQueryable();

            // Agregar Include solo si se necesita el conteo
            if (pSujetoExcluido.IsCount)
            {
                query = query.Include(s => s.TipoDocumento)
                             .Include(s => s.CodActividad);
            }

            query = QuerySelect(query, pSujetoExcluido);

            // Obtener el conteo si se requiere
            if (pSujetoExcluido.IsCount)
            {
                result.Count = await query.CountAsync();
            }

            // Obtener los datos paginados
            var sujetos = await query.ToListAsync();

            // Mapear los resultados si existen
            if (sujetos.Count > 0)
            {
                result.Data = sujetos.Select(s => new SujetoExcluidoMantDTO
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    IdTipoDocumento = s.TipoDocumento?.Id ?? 0,
                    IdCodActividad = s.CodActividad?.Id ?? 0,
                    DescActividad = s.DescActividad,
                    NumDocumento = s.NumDocumento,
                    Telefono = s.Telefono,
                    Correo = s.Correo,
                    Departamento = s.Departamento,
                    Municipio = s.Municipio
                }).ToList();
            }

            return result;
        }



        public async Task<int> CrearAsync(SujetoExcluidoMantDTO pSujetoExcluido)
        {
            var sujeto = new SujetoExcluido
            {
                Nombre = pSujetoExcluido.Nombre,
                IdTipoDocumento = pSujetoExcluido.IdTipoDocumento,
                IdCodActividad = pSujetoExcluido.IdCodActividad,
                DescActividad = pSujetoExcluido.DescActividad,
                NumDocumento = pSujetoExcluido.NumDocumento,
                Telefono = pSujetoExcluido.Telefono,
                Correo = pSujetoExcluido.Correo,
                Departamento = pSujetoExcluido.Departamento, // Nuevo campo
                Municipio = pSujetoExcluido.Municipio, // Nuevo campo
                Complemento = pSujetoExcluido.Complemento
            };

            _dbContext.Add(sujeto);
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> EliminarAsync(SujetoExcluidoMantDTO pSujetoExcluido)
        {
            var sujeto = await _dbContext.SujetoExcluidos.FindAsync(pSujetoExcluido.Id);
            if (sujeto != null)
            {
                _dbContext.SujetoExcluidos.Remove(sujeto);
                return await _dbContext.SaveChangesAsync();
            }

            return 0;
        }

        public async Task<int> ModificarAsync(SujetoExcluidoMantDTO pSujetoExcluido)
        {
            var sujeto = await _dbContext.SujetoExcluidos.FindAsync(pSujetoExcluido.Id);

            if (sujeto != null)
            {
                sujeto.Nombre = pSujetoExcluido.Nombre;
                sujeto.IdTipoDocumento = pSujetoExcluido.IdTipoDocumento;
                sujeto.IdCodActividad = pSujetoExcluido.IdCodActividad;
                sujeto.DescActividad = pSujetoExcluido.DescActividad;
                sujeto.NumDocumento = pSujetoExcluido.NumDocumento;
                sujeto.Telefono = pSujetoExcluido.Telefono;
                sujeto.Correo = pSujetoExcluido.Correo;
                sujeto.Departamento = pSujetoExcluido.Departamento; // Nuevo campo
                sujeto.Municipio = pSujetoExcluido.Municipio; // Nuevo campo
                sujeto.Complemento = pSujetoExcluido.Complemento;

                _dbContext.Update(sujeto);
                return await _dbContext.SaveChangesAsync();
            }

            return 0;
        }

        public async Task<SujetoExcluidoMantDTO> ObtenerPorIdAsync(SujetoExcluidoMantDTO pSujetoExcluido)
        {
            var sujeto = await _dbContext.SujetoExcluidos
                .Include(s => s.TipoDocumento)
                .Include(s => s.CodActividad)
                .FirstOrDefaultAsync(s => s.Id == pSujetoExcluido.Id);

            if (sujeto != null)
            {
                return new SujetoExcluidoMantDTO
                {
                    Id = sujeto.Id,
                    Nombre = sujeto.Nombre,
                    IdTipoDocumento = sujeto.TipoDocumento.Id,
                    IdCodActividad = sujeto.CodActividad.Id,
                    DescActividad = sujeto.DescActividad,
                    NumDocumento = sujeto.NumDocumento,
                    Telefono = sujeto.Telefono,
                    Correo = sujeto.Correo,
                    Departamento = sujeto.Departamento,
                    Municipio = sujeto.Municipio,
                    Complemento = sujeto.Complemento,
                };
            }

            return null;
        }

        public async Task<List<SujetoExcluidoMantDTO>> ObtenerTodosAsync()
        {
            var sujetos = await _dbContext.SujetoExcluidos
                .Include(s => s.TipoDocumento)
                .Include(s => s.CodActividad)
                .ToListAsync();

            return sujetos.Select(s => new SujetoExcluidoMantDTO
            {
                Id = s.Id,
                Nombre = s.Nombre,
                IdTipoDocumento = s.TipoDocumento.Id,
                IdCodActividad = s.CodActividad.Id,
                DescActividad = s.DescActividad,
                NumDocumento = s.NumDocumento,
                Telefono = s.Telefono,
                Correo = s.Correo,
                Departamento = s.Departamento,
                Municipio = s.Municipio
            }).ToList();
        }

        public async Task<string> ObtenerOInsertarDescripcionPorCodigoAsync(string codigoActividad)
        {
            if (string.IsNullOrWhiteSpace(codigoActividad))
                throw new ArgumentException("El código de actividad no puede estar vacío.", nameof(codigoActividad));

            // Verificar si ya existe el código de actividad en la base de datos
            var actividad = await _dbContext.CodActividad
                .Where(ca => ca.Value == codigoActividad)
                .FirstOrDefaultAsync();

            if (actividad != null)
            {
                // Si ya existe, devolver el valor del código de actividad
                return actividad.Value;
            }

            // Si no existe, insertar el nuevo código de actividad
            var nuevaActividad = new CodActividad
            {
                Value = codigoActividad
            };

            _dbContext.CodActividad.Add(nuevaActividad);
            await _dbContext.SaveChangesAsync();

            // Retornar el valor recién insertado
            return nuevaActividad.Value;
        }

    }
}
