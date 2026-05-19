using DevTecnology.Facturacion.BL.DTOs.PedidoDTOs.MesaDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.DAL;
using DevTecnology.Facturacion.EN.PedidoENs;
using Microsoft.EntityFrameworkCore;

public class MesaTokenDAL : IMesaTokenBL
{
    private readonly ASCOBRADbContext dbContext;

    public MesaTokenDAL(ASCOBRADbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<MesaToken> ObtenerPorTokenFijoAsync(string tokenFijo)
    {
        return await dbContext.MesaTokens
            .Where(t => t.Token == tokenFijo && t.Activo)
            .FirstOrDefaultAsync();
    }

    public async Task<int> CrearAsync(MesaTokenDTO dto)
    {
        var token = new MesaToken
        {
            IdMesa = dto.IdMesa,
            Token = dto.Token,
            Activo = dto.Activo
        };

        dbContext.MesaTokens.Add(token);
        await dbContext.SaveChangesAsync();
        return token.Id;
    }

    public async Task CrearTokenDinamicoAsync(int idMesa, string tokenDinamico)
    {
        var dto = new MesaTokenDTO { IdMesa = idMesa, Token = tokenDinamico, Activo = true };
        await CrearAsync(dto);
    }

    public async Task<bool> DesactivarTokenAsync(string token)
    {
        var mesaToken = await dbContext.MesaTokens
            .Where(t => t.Token == token && t.Activo)
            .FirstOrDefaultAsync();

        if (mesaToken == null)
            return false;

        mesaToken.Activo = false;
        dbContext.MesaTokens.Update(mesaToken);
        await dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<string> ObtenerTokenActivoPorMesaAsync(int idMesa)
    {
        return await dbContext.MesaTokens
            .Where(mt => mt.IdMesa == idMesa && mt.Activo)
            .Select(mt => mt.Token)
            .FirstOrDefaultAsync();
    }

    public async Task MarcarTokenActivoAsync(int idMesa, string token)
    {
        var tokensMesa = await dbContext.MesaTokens
            .Where(mt => mt.IdMesa == idMesa && mt.Activo)
            .ToListAsync();

        foreach (var t in tokensMesa)
        {
            t.Activo = false;
        }

        var tokenActual = await dbContext.MesaTokens
            .FirstOrDefaultAsync(mt => mt.IdMesa == idMesa && mt.Token == token);

        if (tokenActual != null)
        {
            tokenActual.Activo = true;
        }
        else
        {
            var nuevoToken = new MesaToken
            {
                IdMesa = idMesa,
                Token = token,
                Activo = true
            };
            dbContext.MesaTokens.Add(nuevoToken);
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task<MesaToken?> ObtenerPorTokenDinamicoAsync(string tokenDinamico)
    {
        return await dbContext.MesaTokens
            .Where(t => t.Token == tokenDinamico && t.Activo)
            .FirstOrDefaultAsync();
    }
    public async Task<bool> ValidarTokenDinamicoAsync(int idMesa, string tokenDinamico)
    {
        var token = await ObtenerPorTokenDinamicoAsync(tokenDinamico);
        if (token == null) return false;

        return token.IdMesa == idMesa;
    }


}
