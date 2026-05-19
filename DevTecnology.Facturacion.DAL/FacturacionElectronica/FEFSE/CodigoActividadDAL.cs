using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica.FEFSEDTOs;
using DevTecnology.Facturacion.BL.Interfaces.FacturacionElectronica;
using DevTecnology.Facturacion.DAL;
using Microsoft.EntityFrameworkCore;

public class CodigoActividadDAL : ICodigoActividadBL
{
    private readonly ASCOBRADbContext _dbContext;

    public CodigoActividadDAL(ASCOBRADbContext context) => _dbContext = context;

    public async Task<List<CodigoActividadMantDTO>> ObtenerCodigosAsync()
    {
        var codigoActividad = await _dbContext.CodActividad.ToListAsync();
        if (codigoActividad != null && codigoActividad.Count > 0)
        {
            var list = new List<CodigoActividadMantDTO>();
            codigoActividad.ForEach(s => list.Add(new CodigoActividadMantDTO
            {
                Id = s.Id,
                Value = s.Value,
            }));
            return list;
        }
        else
            return new List<CodigoActividadMantDTO>();
    }
   
   public async Task<string> ObtenerDescripcionPorCodigoAsync(string codigoActividad)
    {
        try
        {
            var actividad = await _dbContext.CodActividad
                                           .Where(c => c.Id == int.Parse(codigoActividad))
                                           .FirstOrDefaultAsync();

            if (actividad != null)
            {
                return actividad.Value;
            }
            else
            {
                
                return "Descripción no encontrada";
            }
        }
        catch (Exception ex)
        {
            
            return $"Error al obtener la descripción: {ex.Message}";
        }
    }



}
