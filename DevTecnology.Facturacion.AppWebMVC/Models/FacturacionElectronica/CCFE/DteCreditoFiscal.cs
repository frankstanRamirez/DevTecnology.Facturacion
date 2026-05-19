using System.Collections.Generic;
using Newtonsoft.Json;

public partial class DteCreditoFiscal
{
    [JsonProperty("identificacion")]
    public IdentificacionCF IdentificacionCF { get; set; }

    [JsonProperty("emisor")]
    public EmisorCF EmisorCF { get; set; }

    [JsonProperty("receptor")]
    public ReceptorCF ReceptorCF { get; set; }

    [JsonProperty("cuerpoDocumento")]
    public List<CuerpoDocumentoCF> CuerpoDocumentoCF { get; set; }

    [JsonProperty("resumen")]
    public ResumenCF ResumenCF { get; set; }

    [JsonProperty("extension")]
    public ExtensionCF ExtensionCF { get; set; }

    // Firma puede venir en el nodo raíz
    [JsonProperty("firma")]
    public string Firma { get; set; }

    // O puede venir en "apendice"
    [JsonProperty("apendice")]
    public List<ApendiceCF> ApendiceCF { get; set; }
}

public class IdentificacionCF
{
    public string version { get; set; }
    public string ambiente { get; set; }
    public string tipoDte { get; set; }
    public string numeroControl { get; set; }
    public string codigoGeneracion { get; set; }
    public string tipoModelo { get; set; }
    public string tipoOperacion { get; set; }
    public string tipoContingencia { get; set; }
    public string motivoContin { get; set; }
    public string fecEmi { get; set; }
    public string horEmi { get; set; }
    public string tipoMoneda { get; set; }
}

public class EmisorCF
{
    public string nit { get; set; }
    public string nrc { get; set; }
    public string nombre { get; set; }
    public string nombreComercial { get; set; }
    public string tipoEstablecimiento { get; set; }
    public DireccionCF direccion { get; set; }
    public string telefono { get; set; }
    public string correo { get; set; }
    public string codEstableMH { get; set; }
    public string codPuntoVentaMH { get; set; }
    public string codEstable { get; set; }
    public string codPuntoVenta { get; set; }
}

public class ReceptorCF
{
    public string nit { get; set; }
    public string nrc { get; set; }
    public string nombre { get; set; }
    public DireccionCF direccion { get; set; }
    public string telefono { get; set; }
    public string correo { get; set; }
}

public class DireccionCF
{
    public string departamento { get; set; }
    public string municipio { get; set; }
    public string complemento { get; set; }
}

public class CuerpoDocumentoCF
{
    public int numItem { get; set; }
    public string tipoItem { get; set; }
    public string numeroDocumento { get; set; }
    public string codigo { get; set; }
    public string descripcion { get; set; }
    public double cantidad { get; set; }
    public double precioUni { get; set; }
    public double montoDescu { get; set; }
    public double ventaNoSuj { get; set; }
    public double ventaExenta { get; set; }
    public double ventaGravada { get; set; }
    public double tributos { get; set; }
    public double psv { get; set; }
}

public class ResumenCF
{
    public double totalNoSuj { get; set; }
    public double totalExenta { get; set; }
    public double totalGravada { get; set; }
    public List<TributoCF> tributos { get; set; }
    public double subTotalVentas { get; set; }
    public double descuNoSuj { get; set; }
    public double descuExenta { get; set; }
    public double descuGravada { get; set; }
    public double porcentajeDescuento { get; set; }
    public double totalDescu { get; set; }
    public double ivaPerci1 { get; set; }
    public double ivaRete1 { get; set; }
    public double reteRenta { get; set; }
    public double montoTotalOperacion { get; set; }
    public double totalNoGravado { get; set; }
    public double totalPagar { get; set; }
    public string totalLetras { get; set; }
}

public class TributoCF
{
    public string codigo { get; set; }
    public double monto { get; set; }
}

public class ExtensionCF
{
    public string nombEntrega { get; set; }
    public string docuEntrega { get; set; }
    public string nombRecibe { get; set; }
    public string docuRecibe { get; set; }
    public string placaTrans { get; set; }
}

public class ApendiceCF
{
    public string campo { get; set; }
    public string etiqueta { get; set; }
    public string valor { get; set; }
}

public partial class DteCreditoFiscal
{
    [JsonIgnore]
    public string FirmaUnificada
    {
        get
        {
            if (!string.IsNullOrEmpty(Firma))
                return Firma;

            var firmaApendice = ApendiceCF?.Find(a => a.etiqueta?.ToLower() == "firma");
            return firmaApendice?.valor;
        }
    }
}

