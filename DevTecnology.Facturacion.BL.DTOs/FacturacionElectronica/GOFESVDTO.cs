using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DevTecnology.Facturacion.BL.DTOs.FEDTOs
{
    public class GOFESVAuthInputDTO
    {
        public string User { get; set; }
        public string Pwd { get; set; }
    }
    public class GOFESVAuthOutputDTO
    {
        public Dictionary<string, object> JsonResult { get; set; }
        public string Token
        {
            get
            {
                if (JsonResult != null && JsonResult.ContainsKey("body"))
                {
                    var bodyValue = JsonResult["body"];
                    // Si es un JsonElement, procesarlo
                    if (bodyValue is JsonElement jsonElement)
                    {
                        if (jsonElement.ValueKind == JsonValueKind.Object)
                        {
                            // Verificar si el objeto tiene la clave "token"
                            if (jsonElement.TryGetProperty("token", out JsonElement tokenElement))
                            {
                                if (tokenElement.ValueKind == JsonValueKind.String)
                                {
                                    return tokenElement.GetString() ?? ""; // Devolver el valor de "token" si existe
                                }
                            }
                        }
                    }
                }
                return ""; // Devolver una cadena vacía si no se cumple la condición
            }
        }
        public string Estado
        {

            get
            {
                return GetValueString("estado");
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
    public class GOFERecepcionDTEInputDTO
    {
        public string Ambiente { get; set; }
        public int IdEnvio { get; set; }
        public int Version { get; set; }
        public string TipoDte { get; set; }
        public string Documento { get; set; }
        public string CodigoGeneracion { get; set; }

    }
    public class GOFERecepcionDTEOutputDTO
    {
        public Dictionary<string, object> JsonResult { get; set; }
        public string Result { get; set; }
        public string Estado
        {

            get
            {
                return GetValueString("estado");
            }
        }
        public string CodigoGeneracion
        {

            get
            {
                return GetValueString("codigoGeneracion");
            }
        }
        public string SelloRecibido
        {

            get
            {
                return GetValueString("selloRecibido");
            }
        }
        public string FhProcesamiento
        {

            get
            {
                return GetValueString("fhProcesamiento");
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
        private int GetValueInt(string name)
        {
            if (JsonResult != null && JsonResult.ContainsKey(name))
            {
                var bodyValue = JsonResult[name];
                // Si es un JsonElement, procesarlo
                if (bodyValue is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.Number)
                    {
                        return jsonElement.GetInt32(); // Extraer y devolver el string
                    }
                }
            }
            return 0;
        }

    }
    public class GOFEAnularDTEInputDTO
    {
        public string Ambiente { get; set; }
        public int IdEnvio { get; set; }
        public int Version { get; set; }
        public string Documento { get; set; }

    }    
    public class GOFEAnularDTEOutputDTO
    {
        public string Result { get; set; }
        public Dictionary<string, object> JsonResult { get; set; }
        public string Estado
        {

            get
            {
                return GetValueString("estado");
            }
        }
        public string CodigoGeneracion
        {

            get
            {
                return GetValueString("codigoGeneracion");
            }
        }
        public string SelloRecibido
        {

            get
            {
                return GetValueString("selloRecibido");
            }
        }
        public string FhProcesamiento
        {

            get
            {
                return GetValueString("fhProcesamiento");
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
        private int GetValueInt(string name)
        {
            if (JsonResult != null && JsonResult.ContainsKey(name))
            {
                var bodyValue = JsonResult[name];
                // Si es un JsonElement, procesarlo
                if (bodyValue is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.Number)
                    {
                        return jsonElement.GetInt32(); // Extraer y devolver el string
                    }
                }
            }
            return 0;
        }

    }

    public class GOFEContigenciaDTEInputDTO
    {
        public string Nit { get; set; } = "";
        public string Documento { get; set; } = "";

    }
    public class GOFEContigenciaOutputDTO
    {
        public string Result { get; set; } = "";
        public Dictionary<string, object> JsonResult { get; set; }
        public string Estado
        {

            get
            {
                return GetValueString("estado");
            }
        }
        public string FechaHora
        {

            get
            {
                return GetValueString("fechaHora");
            }
        }
        public string SelloRecibido
        {

            get
            {
                return GetValueString("selloRecibido");
            }
        }
        public string mensaje
        {

            get
            {
                return GetValueString("mensaje");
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
        private int GetValueInt(string name)
        {
            if (JsonResult != null && JsonResult.ContainsKey(name))
            {
                var bodyValue = JsonResult[name];
                // Si es un JsonElement, procesarlo
                if (bodyValue is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.Number)
                    {
                        return jsonElement.GetInt32(); // Extraer y devolver el string
                    }
                }
            }
            return 0;
        }

    }
   
}
