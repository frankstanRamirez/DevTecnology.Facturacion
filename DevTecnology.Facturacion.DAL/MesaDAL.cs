using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.PedidoENs;
using Microsoft.EntityFrameworkCore;
using static DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs.MesaMantDTO;

namespace DevTecnology.Facturacion.DAL
{
    public class MesaDAL : IMesaBL
    {
        private readonly ASCOBRADbContext dbContext;

        public MesaDAL(ASCOBRADbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<List<MesaMantDTO>> ObtenerMesasAsync()
        
        {
            return await dbContext.Mesas
                .Select(m => new MesaMantDTO
                {
                    Id = m.Id,
                    Codigo = m.Codigo,
                    Estado = (EstadoMesa)m.Estado,
                    Ubicacion = m.Ubicacion
                })
                .ToListAsync();
        }

        public async Task<MesaMantDTO?> ObtenerPorIdAsync(int id)
        {
            return await dbContext.Mesas
                .Where(m => m.Id == id)
                .Select(m => new MesaMantDTO
                {
                    Id = m.Id,
                    Codigo = m.Codigo,
                    Estado = (EstadoMesa)m.Estado,
                    Ubicacion = m.Ubicacion
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int> CrearAsync(MesaMantDTO dto)
        {
            var mesa = new Mesa
            {
                Codigo = dto.Codigo,
                Estado = (byte)dto.Estado,
                Ubicacion = dto.Ubicacion
            };

            dbContext.Mesas.Add(mesa);
            await dbContext.SaveChangesAsync();
            return mesa.Id;
        }

        public async Task<bool> ActualizarAsync(MesaMantDTO dto)
        {
            var mesa = await dbContext.Mesas.FindAsync(dto.Id);
            if (mesa == null) return false;

            mesa.Codigo = dto.Codigo;
            mesa.Estado = (byte)dto.Estado;
            mesa.Ubicacion = dto.Ubicacion;

            dbContext.Mesas.Update(mesa);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CambiarEstadoAsync(int idMesa, byte nuevoEstado)
        {
            var mesa = await dbContext.Mesas.FindAsync(idMesa);
            if (mesa == null) return false;

            mesa.Estado = nuevoEstado;
            dbContext.Mesas.Update(mesa);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var mesa = await dbContext.Mesas.FindAsync(id);
            if (mesa == null) return false;

            dbContext.Mesas.Remove(mesa);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
