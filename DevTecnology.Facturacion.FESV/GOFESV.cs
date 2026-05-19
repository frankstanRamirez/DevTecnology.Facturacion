using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using DevTecnology.Facturacion.BL.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;

namespace DevTecnology.Facturacion.FESV
{
    internal class GOFESV : IGOFESV
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public GOFESV(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("APIGobSV");
            _configuration = configuration;
        }
        public string ObtenerAmbiente() {
            return _configuration["FE:GOSV:ambiente"];
        }
        public async Task<GOFEAnularDTEOutputDTO> AnularDTE(string tokenAuth, GOFEAnularDTEInputDTO gOFEAnularDTE)
        {
            // Serializar el json
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            string json = JsonSerializer.Serialize(gOFEAnularDTE, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, "fesv/anulardte")
            {
                Content = content
            };
            if (tokenAuth.Contains("Bearer"))
                tokenAuth = tokenAuth.Substring(7);
            request.Headers.Add("User-Agent", "Fondi/1.0");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenAuth);
            var response = await _httpClient.SendAsync(request);
            var result = new GOFEAnularDTEOutputDTO();
            // var errorMessage = await response.Content.ReadAsStringAsync();
            result.Result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                result.JsonResult = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            }
            return result ?? new GOFEAnularDTEOutputDTO();
        }

        public async Task<GOFEContigenciaOutputDTO> EnviarEventoContigencia(string tokenAuth, GOFEContigenciaDTEInputDTO gOFEContigenciaDTE)
        {
            // Serializar el json
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            string json = JsonSerializer.Serialize(gOFEContigenciaDTE, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, "fesv/contingencia")
            {
                Content = content
            };
            if (tokenAuth.Contains("Bearer"))
                tokenAuth = tokenAuth.Substring(7);
            request.Headers.Add("User-Agent", "Fondi/1.0");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenAuth);
            var response = await _httpClient.SendAsync(request);
            var result = new GOFEContigenciaOutputDTO();
            result.Result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                result.JsonResult = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            }
            return result ?? new GOFEContigenciaOutputDTO();
        }

        public async Task<GOFESVAuthOutputDTO> Auth()
        {
            GOFESVAuthInputDTO gOFESVAuthInputDTO = new GOFESVAuthInputDTO();
            gOFESVAuthInputDTO.User = _configuration["FE:GOSV:user"];
            gOFESVAuthInputDTO.Pwd = _configuration["FE:GOSV:pwd"];

            var formContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("user", gOFESVAuthInputDTO.User),
                new KeyValuePair<string, string>("pwd", gOFESVAuthInputDTO.Pwd)
            });
            var request = new HttpRequestMessage(HttpMethod.Post, "seguridad/auth")
            {
                Content = formContent
            };
            request.Headers.Add("User-Agent", "Miguel/1.0");
            var response = await _httpClient.SendAsync(request);
            var result = new GOFESVAuthOutputDTO();
            var errorMessage = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {               
                result.JsonResult = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            }
            return result ?? new GOFESVAuthOutputDTO();           
        }
        public static string DecodeJwtPayload(string jwt)
        {
            var parts = jwt.Split('.');
            if (parts.Length != 3)
                throw new ArgumentException("Formato JWT inválido.");

            string payload = parts[1];

            // Base64Url a Base64
            string base64 = payload.Replace('-', '+').Replace('_', '/');
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }

            byte[] bytes = Convert.FromBase64String(base64);
            return Encoding.UTF8.GetString(bytes);
        }

        public async Task<GOFERecepcionDTEOutputDTO> RecepcionDTE(string tokenAuth,GOFERecepcionDTEInputDTO gOFERecepcionDTE)
        {
            // Serializar el json
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            string json = JsonSerializer.Serialize(gOFERecepcionDTE, options);
            Console.WriteLine("JSON que se va a enviar:");
            Console.WriteLine(json);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("documento", out JsonElement documentoElement))
            {
                string jwtDocumento = documentoElement.GetString();
                string payloadJson = DecodeJwtPayload(jwtDocumento);

                Console.WriteLine("Contenido decodificado del documento:");
                Console.WriteLine(payloadJson);
            }
            else
            {
                Console.WriteLine("No se encontró la propiedad 'documento' en el JSON.");
            }

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, "fesv/recepciondte")
            {
                Content = content
            };
            if (tokenAuth.Contains("Bearer"))
                tokenAuth = tokenAuth.Substring(7);
            request.Headers.Add("User-Agent", "Miguel/1.0");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenAuth);
            var response = await _httpClient.SendAsync(request);
            var result = new GOFERecepcionDTEOutputDTO();
            result.Result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                result.JsonResult = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            }
            return result ?? new GOFERecepcionDTEOutputDTO();
        }
    }
}
