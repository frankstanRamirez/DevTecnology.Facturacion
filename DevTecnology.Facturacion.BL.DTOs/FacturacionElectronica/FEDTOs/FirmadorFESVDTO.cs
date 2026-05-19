
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class FirmadorFESVInputDTO
    {
        public string? Nit { get; set; }
        public bool Activo { get; set; } = true;
        public string? PasswordPri { get; set; }
        public object DteJson { get; set; }
    }   
    public class FirmadorFESVOutputDTO
    {     
        public Dictionary<string, object> JsonResult { get; set; }
        public string JsonDTE { get; set; }
        public string Documento
        {
            get
            {
                if (JsonResult != null && JsonResult.ContainsKey("body"))
                {
                    var bodyValue = JsonResult["body"];
                    // Si es un JsonElement, procesarlo
                    if (bodyValue is JsonElement jsonElement)
                    {
                        if (jsonElement.ValueKind == JsonValueKind.String)
                        {
                            return jsonElement.GetString(); // Extraer y devolver el string
                        }
                    }
                }
                return ""; // Devolver una cadena vacía si no se cumple la condición
            }
        }
        public string Status
        {

            get
            {
                return GetValueString("status");
            }
        }
        private string GetValueString(string name)
        {
            if (JsonResult != null && JsonResult.ContainsKey(name))
            {
                var bodyValue = JsonResult[name];
                // Si es un JsonElement, procesarlo
                if (bodyValue is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.String)
                    {
                        return jsonElement.GetString(); // Extraer y devolver el string
                    }
                }
            }
            return "";
        }
    }
}
