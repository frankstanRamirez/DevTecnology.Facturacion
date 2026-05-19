using DevTecnology.Facturacion.BL.DTOs.CategoriaDTOs;
using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.DAL.Helpers;
using DevTecnology.Facturacion.EN;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.DAL
{
    public class CategoriaDAL : ICategoriaBL
    {
        private readonly ASCOBRADbContext dbContext;

        public CategoriaDAL(ASCOBRADbContext context) => dbContext = context;

        internal IQueryable<Categoria> QuerySelect(IQueryable<Categoria> query, CategoriaBuscarDTO filtro)
        {
            if (!string.IsNullOrWhiteSpace(filtro.Nombre_Like))
                query = query.Where(c => c.Nombre.Contains(filtro.Nombre_Like));

            query = query.OrderByDescending(c => c.Id);

            if (filtro.Take > 0)
                query = query.Skip(filtro.Skip).Take(filtro.Take);

            return query;
        }

        public async Task<List<CategoriaMantDTO>> ObtenerTodosAsync(CategoriaBuscarDTO filtro)
        {
            var categorias = await dbContext.Categorias.ToListAsync();

            return categorias?.Count > 0
                ? categorias.Select(c => new CategoriaMantDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre
                }).ToList()
                : new List<CategoriaMantDTO>();
        }

        public async Task<PaginacionOutputDTO<List<CategoriaMantDTO>>> BuscarAsync(CategoriaBuscarDTO filtro)
        {
            var result = new PaginacionOutputDTO<List<CategoriaMantDTO>>
            {
                Data = new List<CategoriaMantDTO>()
            };

            var select = QuerySelect(dbContext.Categorias.AsQueryable(), filtro);
            var categorias = await select.ToListAsync();

            if (categorias.Count > 0)
            {
                if (filtro.IsCount)
                {
                    filtro.Take = 0;
                    result.Count = await QuerySelect(dbContext.Categorias.AsQueryable(), filtro).CountAsync();
                }

                result.Data = categorias.Select(c => new CategoriaMantDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre
                }).ToList();
            }

            return result;
        }

        public async Task<CategoriaMantDTO> ObtenerPorIdAsync(int id)
        {
            var categoria = await dbContext.Categorias.FirstOrDefaultAsync(c => c.Id == id);
            return categoria != null
                ? new CategoriaMantDTO { Id = categoria.Id, Nombre = categoria.Nombre }
                : null;
        }

        public async Task<int> CrearAsync(CategoriaMantDTO dto)
        {
            bool existe = await dbContext.Categorias.AnyAsync(c => c.Nombre == dto.Nombre);
            if (existe)
                return 0;

            var categoria = new Categoria
            {
                Nombre = dto.Nombre
            };

            dbContext.Categorias.Add(categoria);
            await dbContext.SaveChangesAsync();
            return categoria.Id;
        }

        public async Task<bool> ActualizarAsync(CategoriaMantDTO dto)
        {
            var categoria = await dbContext.Categorias.FirstOrDefaultAsync(c => c.Id == dto.Id);
            if (categoria == null)
                return false;

            categoria.Nombre = dto.Nombre;
            dbContext.Categorias.Update(categoria);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var categoria = await dbContext.Categorias.FirstOrDefaultAsync(c => c.Id == id);
            if (categoria == null)
                return false;

            var result = await SafeDeleteHelper.TryDeleteAsync(async () =>
            {
                dbContext.Categorias.Remove(categoria);
                await dbContext.SaveChangesAsync();
            });

            return result.Success;
        }

        // Método para BL que devuelva todas sin filtros
        public async Task<IEnumerable<CategoriaMantDTO>> ObtenerCategoriasAsync()
        {
            var categorias = await dbContext.Categorias.ToListAsync();
            return categorias.Select(c => new CategoriaMantDTO
            {
                Id = c.Id,
                Nombre = c.Nombre
            });
        }
    }
}
