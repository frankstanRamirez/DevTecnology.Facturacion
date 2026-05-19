using System.Text.Json;

namespace DevTecnology.Facturacion.AppWebMVC.Models.FacturacionElectronica.Helper
{
    public static class DTEErrorHelper
    {
        /// <summary>
        /// Procesa el JSON de error del DTE y devuelve un mensaje legible.
        /// </summary>
        /// <param name="errorJson">El JSON recibido de la API del DTE.</param>
        /// <returns>Mensaje de error procesado, incluyendo descripción y observaciones si existen.</returns>
        public static string ObtenerMensajeError(string errorJson)
        {
            if (string.IsNullOrWhiteSpace(errorJson))
                return "Error desconocido al procesar el DTE.";

            string descripcion = "Error desconocido al procesar el DTE";

            try
            {
                using var doc = JsonDocument.Parse(errorJson);
                var root = doc.RootElement;

                if (root.TryGetProperty("descripcionMsg", out var descProp))
                {
                    descripcion = descProp.GetString() ?? descripcion;
                }

                if (root.TryGetProperty("observaciones", out var obsProp) && obsProp.ValueKind == JsonValueKind.Array)
                {
                    var obsList = obsProp.EnumerateArray()
                                          .Select(o => o.GetString())
                                          .Where(s => !string.IsNullOrWhiteSpace(s))
                                          .ToList();

                    if (obsList.Count > 0)
                    {
                        descripcion += "<br>Observaciones:<br>" + string.Join("<br>", obsList);
                    }
                }
            }
            catch
            {
                descripcion = errorJson;
            }

            return descripcion;
        }
    }
}
