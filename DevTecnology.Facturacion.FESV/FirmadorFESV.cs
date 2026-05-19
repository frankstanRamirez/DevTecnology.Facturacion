using DevTecnology.Facturacion.BL.DTOs.FEDTOs;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text;
using DevTecnology.Facturacion.BL.Interfaces;
using System.Text.Json;

namespace DevTecnology.Facturacion.FESV
{
    internal class FirmadorFESV : IFirmadorFESV
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        // Constructor que recibe una instancia de IHttpClientFactory para crear el cliente HTTP
        public FirmadorFESV(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("APIFirmador");
            _configuration = configuration;
        }
        public async Task<FirmadorFESVOutputDTO> Firmar(object fe)
        {
            var dto = new FirmadorFESVInputDTO();
            dto.DteJson = fe;
            dto.Activo = true;
            dto.Nit = _configuration["FE:Firmador:NIT"];
            dto.PasswordPri = _configuration["FE:Firmador:PasswordPri"];

            // Serializar el json
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true // Para formato legible
            };
            string json = JsonSerializer.Serialize(dto, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, "firmardocumento")
            {
                Content = content
            };
            var response = await _httpClient.SendAsync(request);
            //var response = await _httpClient.PostAsync("firma/firmardocumento/", request);
            // var response = await _httpClient.PostAsJsonAsync("firma/firmardocumento/", dto);
            var result = new FirmadorFESVOutputDTO();
            // var errorMessage = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                result.JsonDTE = JsonSerializer.Serialize(dto.DteJson, options);
                result.JsonResult = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            }
            return result ?? new FirmadorFESVOutputDTO();
        } 
    }
}
