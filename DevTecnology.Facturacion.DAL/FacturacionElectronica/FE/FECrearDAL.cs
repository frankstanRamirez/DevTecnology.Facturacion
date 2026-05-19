using DevTecnology.Facturacion.BL.DTOs;
using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using DevTecnology.Facturacion.EN.FEENs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DevTecnology.Facturacion.BL.DTOs.FEDTOs.ResumenFEDTO;

namespace DevTecnology.Facturacion.DAL
{
    internal partial class FEDAL : IFEBL
    {
        readonly ASCOBRADbContext dbContext;
        public FEDAL(ASCOBRADbContext context) => dbContext = context;
        public async Task<int> CrearAsync(FEMantDTO pFE)
        {

            try
            {
                FE fe = new FE();
                dbContext.Add(fe);
                pFE.Receptor ??= new ReceptorFEDTO();

                fe.ReceptorFE = new ReceptorFE
                {
                    IdFE = fe.Id,
                    Telefono = pFE.Receptor.Telefono,
                    NumDocumento = pFE.Receptor.NumDocumento,
                    Correo = pFE.Receptor.Correo,
                    Nombre = pFE.Receptor.Nombre,
                    NRC = pFE.Receptor.NRC,
                    CodActividad = pFE.Receptor.CodActividad,
                    DescActividad = pFE.Receptor.DescActividad,
                    TipoDocumento = pFE.Receptor.TipoDocumento
                };
                dbContext.Add(fe.ReceptorFE);

                pFE.Apendice ??= new ApendiceFEDTO();
                fe.ApendiceFE = new ApendiceFE
                {
                    IdFE = fe.Id,
                    Campo = pFE.Apendice.Campo,
                    Etiqueta = pFE.Apendice.Etiqueta,
                    Valor = pFE.Apendice.Valor
                };
                dbContext.Add(fe.ApendiceFE);

                pFE.CuerpoDocumento ??= new CuerpoDocumentoFEDTO();
                fe.CuerpoDocumentoFE = new CuerpoDocumentoFE
                {
                    IdFE = fe.Id,
                    NumItem = pFE.CuerpoDocumento.NumItem,
                    TipoItem = pFE.CuerpoDocumento.TipoItem,
                    NumeroDocumento = pFE.CuerpoDocumento.NumeroDocumento,
                    Cantidad = pFE.CuerpoDocumento.Cantidad,
                    Codigo = pFE.CuerpoDocumento.Codigo,
                    CodTributo = pFE.CuerpoDocumento.CodTributo,
                    UniMedida = pFE.CuerpoDocumento.UniMedida,
                    Descripcion = pFE.CuerpoDocumento.Descripcion,
                    PrecioUni = pFE.CuerpoDocumento.PrecioUni,
                    MontoDescu = pFE.CuerpoDocumento.MontoDescu,
                    VentaNoSuj = pFE.CuerpoDocumento.VentaNoSuj,
                    VentaExenta = pFE.CuerpoDocumento.VentaExenta,
                    VentaGravada = pFE.CuerpoDocumento.VentaGravada,
                    Tributo = pFE.CuerpoDocumento.Tributo,
                    PSV = pFE.CuerpoDocumento.PSV,
                    NoGravado = pFE.CuerpoDocumento.NoGravado,
                    IvaItem = pFE.CuerpoDocumento.IvaItem
                };
                dbContext.Add(fe.CuerpoDocumentoFE);

                pFE.DocumentoRelacionado ??= new DocumentoRelacionadoFEDTO();
                fe.DocumentoRelacionadoFE = new DocumentoRelacionadoFE
                {
                    IdFE = fe.Id,
                    FechaEmision = DateTime.Parse(pFE.DocumentoRelacionado.FechaEmision),
                    NumeroDocumento = pFE.DocumentoRelacionado.NumeroDocumento,
                   // TipoDocumento = pFE.DocumentoRelacionado.TipoDocumento,
                    TipoGeneracion = (TipoGeneracion)pFE.DocumentoRelacionado.TipoGeneracion,
                };
                dbContext.Add(fe.DocumentoRelacionadoFE);


                pFE.Extension ??= new ExtensionFEDTO();
                fe.ExtensionFE = new ExtensionFE
                {
                    IdFE = fe.Id,
                    NombEntrega = pFE.Extension.NombEntrega,
                    DocuEntrega = pFE.Extension.DocuEntrega,
                    NombRecibe = pFE.Extension.NombRecibe,
                    DocuRecibe = pFE.Extension.DocuRecibe,
                    Observaciones = pFE.Extension.Observaciones,
                    PlacaVehiculo = pFE.Extension.PlacaVehiculo,
                };
                dbContext.Add(fe.ExtensionFE);


                pFE.Identificacion ??= new IdentificacionFEDTO();
                fe.IdentificacionFE = new IdentificacionFE
                {
                    IdFE = fe.Id,
                    Version = pFE.Identificacion.Version,
                    //Ambiente = (Ambiente) pFE.Identificacion.Ambiente,
                    TipoDte = pFE.Identificacion.TipoDte,
                    NumeroControl = pFE.Identificacion.NumeroControl,
                    CodigoGeneracion = pFE.Identificacion.CodigoGeneracion,
                    TipoModelo = (TipoModelo) pFE.Identificacion.TipoModelo,
                    TipoOperacion = (TipoOperacion) pFE.Identificacion.TipoOperacion,
                    FecEmi = DateTime.Parse(pFE.Identificacion.FecEmi),
                    HorEmi = pFE.Identificacion.HorEmi,
                    TipoMoneda = Enum.Parse<TipoMoneda>( pFE.Identificacion.TipoMoneda),
                    MotivoContin = pFE.Identificacion.MotivoContin,
                    TipoContingencia = pFE.Identificacion.TipoContingencia,
                };
                dbContext.Add(fe.IdentificacionFE);


                pFE.IdentificacionConfig ??= new IdentificacionConfigDTO();
                //fe.IdentificacionConfig = new IdentificacionConfig
                //{
                //    IdFE = fe.Id,
                //    Version = pFE.Identificacion.Version,
                //    Ambiente = (Ambiente)pFE.Identificacion.Ambiente,
                //    TipoDte = pFE.Identificacion.TipoDte,
                //    NumeroControl = pFE.Identificacion.NumeroControl,
                //    CodigoGeneracion = pFE.Identificacion.CodigoGeneracion,
                //    TipoModelo = (TipoModelo)pFE.Identificacion.TipoModelo,
                //    TipoOperacion = (TipoOperacion)pFE.Identificacion.TipoOperacion,
                //    FecEmi = DateTime.Parse(pFE.Identificacion.FecEmi),
                //    HorEmi = pFE.Identificacion.HorEmi,
                //    TipoMoneda = Enum.Parse<TipoMoneda>(pFE.Identificacion.TipoMoneda),
                //    MotivoContin = pFE.Identificacion.MotivoContin,
                //    TipoContingencia = pFE.Identificacion.TipoContingencia,
                //};
                dbContext.Add(fe.IdentificacionConfig);



                pFE.OtrosDocumentos ??= new OtrosDocumentosFEDTO();
                fe.OtrosDocumentosFE = new OtrosDocumentosFE
                {
                    IdFE = fe.Id,
                    CodDocAsociado = pFE.OtrosDocumentos.CodDocAsociado,
                    DescDocumento = pFE.OtrosDocumentos.DescDocumento,
                    DetalleDocumento = pFE.OtrosDocumentos.DetalleDocumento,
                };
                dbContext.Add(fe.OtrosDocumentosFE);


                pFE.EmisorConfig ??= new EmisorConfigDTO();
                //fe.EmisorConfig = new EmisorConfig
                //{
                //    IdFE = fe.Id,
                //    NIT = pFE.EmisorConfig.NIT,
                //    NRC = pFE.EmisorConfig.NRC,
                //    Nombre = pFE.EmisorConfig.Nombre,
                //    CodActividad = pFE.EmisorConfig.CodActividad,
                //    DescActividad = pFE.EmisorConfig.DescActividad,
                //    NombreComercial = pFE.EmisorConfig.NombreComercial,
                //    TipoEstablecimiento = (TipoEstablecimiento) pFE.EmisorConfig.TipoEstablecimiento,
                //    Telefono = pFE.EmisorConfig.Telefono,
                //    Correo = pFE.EmisorConfig.Telefono,
                //    CodEstableMH = pFE.EmisorConfig.CodEstableMH,
                //    CodEstable = pFE.EmisorConfig.CodEstable,
                //    CodPuntoVentaMH = pFE.EmisorConfig.CodEstableMH,
                //    CodPuntoVenta = pFE.EmisorConfig.CodPuntoVenta,
                //};
                dbContext.Add(fe.EmisorConfig);


                pFE.Emisor ??= new EmisorFEDTO();
                fe.EmisorFE = new EmisorFE
                {
                    IdFE = fe.Id,
                    NIT = pFE.EmisorConfig.NIT,
                    NRC = pFE.EmisorConfig.NRC,
                    Nombre = pFE.EmisorConfig.Nombre,
                    CodActividad = pFE.EmisorConfig.CodActividad,
                    DescActividad = pFE.EmisorConfig.DescActividad,
                    NombreComercial = pFE.EmisorConfig.NombreComercial,
                    //TipoEstablecimiento = (TipoEstablecimiento)pFE.EmisorConfig.TipoEstablecimiento,
                    Telefono = pFE.EmisorConfig.Telefono,
                    Correo = pFE.EmisorConfig.Telefono,
                    CodEstableMH = pFE.EmisorConfig.CodEstableMH,
                    CodEstable = pFE.EmisorConfig.CodEstable,
                    CodPuntoVentaMH = pFE.EmisorConfig.CodEstableMH,
                    CodPuntoVenta = pFE.EmisorConfig.CodPuntoVenta,
                };


                pFE.Resumen ??= new ResumenFEDTO();
                fe.ResumenFE = new ResumenFE
                {
                    IdFE = fe.Id,
                    TotalNoSuj = pFE.Resumen.TotalNoSuj,
                    TotalExenta = pFE.Resumen.TotalExenta,
                    TotalGravada = pFE.Resumen.TotalGravada,
                    SubTotalVentas = pFE.Resumen.SubTotalVentas,
                    DescuNoSuj = pFE.Resumen.DescuNoSuj,
                    DescuExenta = pFE.Resumen.DescuExenta,
                    DescuGravada = pFE.Resumen.DescuGravada,
                    PorcentajeDescuento =pFE.Resumen.PorcentajeDescuento,
                    TotalDescu = pFE.Resumen.TotalDescu,
                    //Tributos = pFE.Resumen.Tributos,
                    SubTotal = pFE.Resumen.SubTotal,
                    IvaRete1 = pFE.Resumen.IvaRete1,
                    ReteRenta = pFE.Resumen.ReteRenta,
                    MontoTotalOperacion = pFE.Resumen.MontoTotalOperacion,
                    TotalNoGravado = pFE.Resumen.TotalNoGravado,
                    TotalPagar = pFE.Resumen.TotalPagar,
                    TotalLetras = pFE.Resumen.TotalLetras,
                    TotalIva = pFE.Resumen.TotalIva,
                    SaldoFavor = pFE.Resumen.SaldoFavor,
                    CondicionOperacion = (ResumenFE.CondicionOperacionEnum)pFE.Resumen.CondicionOperacion,
                    //Pagos = pFE.Resumen.Pagos,
                    NumPagoElectronico = pFE.Resumen.NumPagoElectronico,
                };
                dbContext.Add(fe.ResumenFE);



                int result = await dbContext.SaveChangesAsync();
                return result;
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error al guardar los datos: {ex.Message}");

               
                throw new Exception("Ocurrió un error al intentar guardar la información en la base de datos.", ex);
            }


        }
    }
}
