using DevTecnology.Facturacion.BL.Interfaces;

using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.DTOs;
using Microsoft.EntityFrameworkCore;
using DevTecnology.Facturacion.EN.FacturacionElectronica;
using DevTecnology.Facturacion.BL.DTOs.FacturacionElectronica;
namespace DevTecnology.Facturacion.DAL.FacturacionElectronica
{
    internal class FEGOSVDataDAL : IFEGOSVDataBL
    {
        readonly ASCOBRADbContext dbContext;
        public FEGOSVDataDAL(ASCOBRADbContext context) => dbContext = context;
        internal IQueryable<FEGOSVData> QuerySelect(IQueryable<FEGOSVData> pQuery, FEGOSVDataSearchDTO pSearch)
        {
            if (!string.IsNullOrWhiteSpace(pSearch.Comentario_Like))
                pQuery = pQuery.Where(s => s.Comentario.Contains(pSearch.Comentario_Like));
            if (!string.IsNullOrWhiteSpace(pSearch.CodigoGeneracion_Equal))
                pQuery = pQuery.Where(s => s.CodigoGeneracion == pSearch.CodigoGeneracion_Equal);
            if (!string.IsNullOrWhiteSpace(pSearch.SelloRecibido_Equal))
                pQuery = pQuery.Where(s => s.SelloRecibido == pSearch.SelloRecibido_Equal);
            if (!string.IsNullOrWhiteSpace(pSearch.Estado_Equal))
                pQuery = pQuery.Where(s => s.Estado == pSearch.Estado_Equal);
            if (!string.IsNullOrWhiteSpace(pSearch.Tabla_Equal))
                pQuery = pQuery.Where(s => s.Tabla == pSearch.Tabla_Equal);
            if (!string.IsNullOrWhiteSpace(pSearch.TipoDte_Equal))
                pQuery = pQuery.Where(s => s.TipoDte == pSearch.TipoDte_Equal);
            if (pSearch.IdRow_Equal > 0)
                pQuery = pQuery.Where(s => s.IdRow == pSearch.IdRow_Equal);
            if (pSearch.Invalidacion_Equal > 0)
                pQuery = pQuery.Where(s => s.Invalidacion == pSearch.Invalidacion_Equal);
            if (pSearch.Contigencia_Equal > 0)
                pQuery = pQuery.Where(s => s.Contigencia == pSearch.Contigencia_Equal);
            pQuery = pQuery.OrderByDescending(s => s.Id).AsQueryable();
            if (pSearch.FechaEmision_Start.Year > 1000 && pSearch.FechaEmision_End.Year > 1000)
            {
                DateTime startDateWithoutTime = pSearch.FechaEmision_Start;
                DateTime endDateWithoutTime = pSearch.FechaEmision_End;
                // DateTime endDateWithoutTime = pSearch.FechaEmision_Start.Date;
                if (endDateWithoutTime.Hour == 0 && endDateWithoutTime.Minute == 0)
                    endDateWithoutTime = pSearch.FechaEmision_End.Date.AddDays(1).AddSeconds(-1);
                pQuery = pQuery.Where(s => s.FechaEmision >= startDateWithoutTime && s.FechaEmision <= endDateWithoutTime);
            }
            if (pSearch.Take > 0)
                pQuery = pQuery.Skip(pSearch.Skip).Take(pSearch.Take).AsQueryable();
            return pQuery;
        }
        private List<FEGOSVDataInvalidacionMantDTO> AsignarInvalidaciones(FEGOSVData fEGOSVData)
        {
            List<FEGOSVDataInvalidacionMantDTO> list = null;
            if (fEGOSVData != null && fEGOSVData.FEGOSVDataInvalidaciones != null && fEGOSVData.FEGOSVDataInvalidaciones.Count > 0)
            {
                list = new List<FEGOSVDataInvalidacionMantDTO>();
                foreach (var item in fEGOSVData.FEGOSVDataInvalidaciones)
                {
                    var entidad = new FEGOSVDataInvalidacionMantDTO
                    {
                        Id = item.Id,
                        CodigoGeneracion = item.CodigoGeneracion,
                        DocumentoFirmado = item.DocumentoFirmado,
                        DocumentoJSON = item.DocumentoJSON,
                        Estado = item.Estado,
                        FechaEmision = item.FechaEmision,
                        FhProcesamiento = item.FhProcesamiento,
                        IdFEGOSV = item.IdFEGOSV,
                        RespuestaAPIGobJSON = item.RespuestaAPIGobJSON,
                        SelloRecibido = item.SelloRecibido
                    };
                    list.Add(entidad);
                }
            }
            return list;
        }
        public async Task<PaginacionOutputDTO<List<FEGOSVDataMantDTO>>> BuscarAsync(FEGOSVDataSearchDTO pFEGOSVDataSearchDTO)
        {
            var result = new PaginacionOutputDTO<List<FEGOSVDataMantDTO>>();
            result.Data = new List<FEGOSVDataMantDTO>();
            var select = dbContext.FEGOSVData.AsQueryable();
            select = select.Include(s => s.FEGOSVDataInvalidaciones);
            select = QuerySelect(select, pFEGOSVDataSearchDTO);
            var datos = await select.ToListAsync();
            if (datos.Count > 0)
            {
                if (pFEGOSVDataSearchDTO.IsCount)
                {
                    pFEGOSVDataSearchDTO.Take = 0;
                    var selectCount = dbContext.FEGOSVData.AsQueryable();
                    result.Count = await QuerySelect(selectCount, pFEGOSVDataSearchDTO).CountAsync();
                }
                datos.ForEach(s => result.Data.Add(new FEGOSVDataMantDTO
                {
                    Id = s.Id,
                    CodigoGeneracion = s.CodigoGeneracion,
                    Comentario = s.Comentario,
                    DocumentoFirmado = s.DocumentoFirmado,
                    DocumentoJSON = s.DocumentoJSON,
                    Estado = s.Estado,
                    FechaEmision = s.FechaEmision,
                    FhProcesamiento = s.FhProcesamiento,
                    IdRow = s.IdRow,
                    RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                    SelloRecibido = s.SelloRecibido,
                    Tabla = s.Tabla,
                    TipoDte = s.TipoDte,
                    Invalidacion = s.Invalidacion,
                    Contigencia = s.Contigencia,
                    IdContigencia=s.IdContigencia,
                    FEGOSVDataInvalidaciones = AsignarInvalidaciones(s)
                }));
            }
            return result;
        }

        public async Task<Int64> CrearAsync(FEGOSVDataMantDTO s)
        {
            FEGOSVData fEGOSVData = new FEGOSVData()
            {
                CodigoGeneracion = s.CodigoGeneracion,
                Comentario = s.Comentario,
                DocumentoFirmado = s.DocumentoFirmado,
                DocumentoJSON = s.DocumentoJSON,
                Estado = s.Estado,
                FechaEmision = s.FechaEmision,
                FhProcesamiento = s.FhProcesamiento,
                IdRow = s.IdRow,
                RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                SelloRecibido = s.SelloRecibido,
                Tabla = s.Tabla,
                TipoDte = s.TipoDte,
                Invalidacion = 1,
                Contigencia = s.Contigencia != (byte)2 ? (byte)1 : s.Contigencia
            };

            dbContext.FEGOSVData.Add(fEGOSVData);

            if (s.TipoDte == "01")
            {
                var correlativo = await dbContext.Correlativos.Where(x => x.Tipo == 5 && x.IdSucursal == s.IdSucursal).FirstOrDefaultAsync();
                correlativo.Valor++;
                dbContext.Update(correlativo);
            }
            else if (s.TipoDte == "14")
            {
                var correlativo = await dbContext.Correlativos.Where(x => x.Tipo == 6 && x.IdSucursal == s.IdSucursal).FirstOrDefaultAsync();
                correlativo.Valor++;
                dbContext.Update(correlativo);
            }
            else if (s.TipoDte == "03")
            {
                var correlativo = await dbContext.Correlativos.Where(x => x.Tipo == 9 && x.IdSucursal == s.IdSucursal).FirstOrDefaultAsync();
                correlativo.Valor++;
                dbContext.Update(correlativo);
            }
            else if (s.TipoDte == "05")
            {
                var correlativo = await dbContext.Correlativos.Where(x => x.Tipo == 11 && x.IdSucursal == s.IdSucursal).FirstOrDefaultAsync();
                correlativo.Valor++;
                dbContext.Update(correlativo);
            }

            await dbContext.SaveChangesAsync();

            return fEGOSVData.Id; 
        }


        public async Task<int> EliminarAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO)
        {
            var entidad = await dbContext.FEGOSVData.FirstOrDefaultAsync(s => s.Id == pFEGOSVDataMantDTO.Id);
            if (entidad != null && entidad.Id != 0)
            {
                dbContext.FEGOSVData.Remove(entidad);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }

        public async Task<int> ModificarAsync(FEGOSVDataMantDTO s)
        {
            var entidad = await dbContext.FEGOSVData.FirstOrDefaultAsync(x => x.Id == s.Id);
            if (entidad != null && entidad.Id != 0)
            {
                entidad.CodigoGeneracion = s.CodigoGeneracion;
                entidad.Comentario = s.Comentario;
                entidad.DocumentoFirmado = s.DocumentoFirmado;
                entidad.DocumentoJSON = s.DocumentoJSON;
                entidad.Estado = s.Estado;
                entidad.FechaEmision = s.FechaEmision;
                entidad.FhProcesamiento = s.FhProcesamiento;
                entidad.IdRow = s.IdRow;
                entidad.RespuestaAPIGobJSON = s.RespuestaAPIGobJSON;
                entidad.SelloRecibido = s.SelloRecibido;
                entidad.Tabla = s.Tabla;
                entidad.TipoDte = s.TipoDte;
                entidad.Contigencia = s.Contigencia;
                entidad.Invalidacion = s.Invalidacion;
                if (s.IdContigencia != 0)
                    entidad.IdContigencia = s.IdContigencia;
                dbContext.Update(entidad);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }

        public async Task<FEGOSVDataMantDTO> ObtenerPorIdAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO)
        {
            var s = await dbContext.FEGOSVData
                .Where(s => s.Id == pFEGOSVDataMantDTO.Id)
                .Include(s => s.FEGOSVDataInvalidaciones)
                .FirstOrDefaultAsync();
            if (s != null && s.Id != 0)
            {
                return new FEGOSVDataMantDTO
                {
                    Id = s.Id,
                    CodigoGeneracion = s.CodigoGeneracion,
                    Comentario = s.Comentario,
                    DocumentoFirmado = s.DocumentoFirmado,
                    DocumentoJSON = s.DocumentoJSON,
                    Estado = s.Estado,
                    FechaEmision = s.FechaEmision,
                    FhProcesamiento = s.FhProcesamiento,
                    IdRow = s.IdRow,
                    RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                    SelloRecibido = s.SelloRecibido,
                    Tabla = s.Tabla,
                    TipoDte = s.TipoDte,
                    Invalidacion = s.Invalidacion,
                    Contigencia = s.Contigencia,
                    IdContigencia = s.IdContigencia,
                    FEGOSVDataInvalidaciones = AsignarInvalidaciones(s)
                };
            }
            else
                return new FEGOSVDataMantDTO();
        }
        public async Task<FEGOSVDataMantDTO> ObtenerDTEPorIdAsync(FEGOSVDataMantDTO pFEGOSVDataMantDTO)
        {
            var s = await dbContext.FEGOSVData
             .Where(s => s.IdRow == pFEGOSVDataMantDTO.Id && s.Tabla == "ventas")
             .Include(s => s.FEGOSVDataInvalidaciones)
             .FirstOrDefaultAsync();

            if (s != null && s.Id != 0)
            {
                return new FEGOSVDataMantDTO
                {
                    Id = s.Id,
                    CodigoGeneracion = s.CodigoGeneracion,
                    Comentario = s.Comentario,
                    DocumentoFirmado = s.DocumentoFirmado,
                    DocumentoJSON = s.DocumentoJSON,
                    Estado = s.Estado,
                    FechaEmision = s.FechaEmision,
                    FhProcesamiento = s.FhProcesamiento,
                    IdRow = s.IdRow,
                    RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                    SelloRecibido = s.SelloRecibido,
                    Tabla = s.Tabla,
                    TipoDte = s.TipoDte,
                    Invalidacion = s.Invalidacion,
                    Contigencia = s.Contigencia,
                    IdContigencia = s.IdContigencia,
                    FEGOSVDataInvalidaciones = AsignarInvalidaciones(s)
                };
            }
            else
                return new FEGOSVDataMantDTO();
        }
        public async Task<int> ObtenerCorrelativo(string tipoDTE, int IdSucursal)
        {
            int opcion = 0;
            if (tipoDTE == "01")
                opcion = 5;
            if (tipoDTE == "03")
                opcion = 9;
            else if (tipoDTE == "14")
                opcion = 6;
            else if (tipoDTE == "05")
                opcion = 11;
            var correlativo = await dbContext.Correlativos.Where(s => s.Tipo == opcion && s.IdSucursal == IdSucursal).FirstOrDefaultAsync();
            return correlativo.Valor;
        }

        public async Task<int> InvalidarAsync(FEGOSVDataInvalidacionMantDTO s)
        {
            FEGOSVDataInvalidacion fEGOSVDataInvalidacion = new FEGOSVDataInvalidacion()
            {
                CodigoGeneracion = s.CodigoGeneracion,
                DocumentoFirmado = s.DocumentoFirmado,
                DocumentoJSON = s.DocumentoJSON,
                Estado = s.Estado,
                FechaEmision = s.FechaEmision,
                FhProcesamiento = s.FhProcesamiento,
                RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                SelloRecibido = s.SelloRecibido,
                IdFEGOSV = s.IdFEGOSV
            };
            dbContext.Add(fEGOSVDataInvalidacion);
            var fegosvdata = await dbContext.FEGOSVData
               .Where(f => f.Id == s.IdFEGOSV)
               .FirstOrDefaultAsync();
            fegosvdata.Invalidacion = 2;
            dbContext.Update(fegosvdata);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> CrearContigenciaAsync(FEGOSVDataContigenciaMantDTO s)
        {
            int result = 0;
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    FEGOSVDataContigencia fEGOSVDataContigencia = new FEGOSVDataContigencia()
                    {
                        DocumentoFirmado = s.DocumentoFirmado,
                        DocumentoJSON = s.DocumentoJSON,
                        Estado = s.Estado,
                        FechaEmision = s.FechaEmision,
                        FhProcesamiento = s.FhProcesamiento,
                        RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                        SelloRecibido = s.SelloRecibido,
                    };

                    dbContext.Add(fEGOSVDataContigencia);
                    result = await dbContext.SaveChangesAsync(); // Guarda la contingencia
                    if (s.Facturas == null || s.Facturas.Count == 0)
                        throw new Exception("ERROR: No se logro obtener la lista de facturas a resolver contigencia");
                    foreach (var item in s.Facturas)
                    {
                        var factura = await dbContext.FEGOSVData
                            .Where(f => f.Id == item.Id)
                            .FirstOrDefaultAsync();

                        if (factura != null && factura.Id > 0)
                        {
                            factura.Contigencia = 3;
                            factura.IdContigencia = fEGOSVDataContigencia.Id;
                            dbContext.Update(factura);
                        }
                    }

                    result = await dbContext.SaveChangesAsync(); // Guarda las actualizaciones de facturas

                    transaction.Commit(); // Confirma la transacción si todo fue exitoso
                }
                catch (Exception ex)
                {
                    transaction.Rollback(); // Revierte la transacción en caso de error                 
                    throw ex; // Re-lanza la excepción para que se maneje en un nivel superior si es necesario
                }
            }
            return result;
        }
        public async Task<FEGOSVDataContigenciaMantDTO> ObtenerContigenciaPorSelloRecibido(string sello) {
            var s = await dbContext.FEGOSVDataContigencia
                   .Where(s => s.SelloRecibido == sello)                   
                   .FirstOrDefaultAsync();
            if (s != null && s.Id != 0)
            {
                return new FEGOSVDataContigenciaMantDTO
                {
                    Id = s.Id,                  
                    DocumentoFirmado = s.DocumentoFirmado,
                    DocumentoJSON = s.DocumentoJSON,
                    Estado = s.Estado,
                    FechaEmision = s.FechaEmision,
                    FhProcesamiento = s.FhProcesamiento,                  
                    RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                    SelloRecibido = s.SelloRecibido                  
                };
            }
            else
                return new FEGOSVDataContigenciaMantDTO();
        }
        public async Task<FEGOSVDataContigenciaMantDTO> ObtenerContigenciaPorId(long id)
        {
            var s = await dbContext.FEGOSVDataContigencia
                   .Where(s => s.Id == id)
                   .FirstOrDefaultAsync();
            if (s != null && s.Id != 0)
            {
                return new FEGOSVDataContigenciaMantDTO
                {
                    Id = s.Id,
                    DocumentoFirmado = s.DocumentoFirmado,
                    DocumentoJSON = s.DocumentoJSON,
                    Estado = s.Estado,
                    FechaEmision = s.FechaEmision,
                    FhProcesamiento = s.FhProcesamiento,
                    RespuestaAPIGobJSON = s.RespuestaAPIGobJSON,
                    SelloRecibido = s.SelloRecibido
                };
            }
            else
                return new FEGOSVDataContigenciaMantDTO();
        }
        public async Task<int> ActualizarDatosDespuesDeContigenciayObtenerSelloAsync(FEGOSVDataMantDTO s)
        {
            var entidad = await dbContext.FEGOSVData.FirstOrDefaultAsync(f => f.Id == s.Id);
            if (entidad != null && entidad.Id != 0 && s.Id == entidad.Id)
            {
                entidad.DocumentoFirmado = s.DocumentoFirmado;
                entidad.DocumentoJSON = s.DocumentoJSON;
                entidad.Estado = s.Estado;
                entidad.FhProcesamiento = s.FhProcesamiento;
                entidad.RespuestaAPIGobJSON = s.RespuestaAPIGobJSON;
                entidad.SelloRecibido = s.SelloRecibido;
                entidad.Contigencia = 4; // Se colocara que la factura se resolvio con una contigencia y se recibio el sello               
                dbContext.Update(entidad);
                return await dbContext.SaveChangesAsync();
            }
            else
                return 0;
        }
    }
}
