using Humanizer.Bytes;

namespace DevTecnology.Facturacion.AppWebMVC.Utils
{
    public interface ICodigoQrService
    {
        Task<byte[]> GenerarQr(CodigoQr pCodigoString);
    }
}
