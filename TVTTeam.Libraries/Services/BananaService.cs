using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using TVTTeam.Libraries.Models;
using TVTTeam.Libraries.Services.Interfaces;

namespace TVTTeam.Libraries.Services
{
    public class BananaService : IBananaService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public BananaService(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            this._httpClient = httpClientFactory.CreateClient("banana");
            _config = config;
        }

        public async Task<BananaResponse?> PredictAsync(string prompt)
        {
            var apiKey = _config["BananaSettings:ApiKey"];

            // Sử dụng tên mô hình chính xác từ danh sách bạn vừa quét được
            var modelName = "models/gemini-2.5-flash-image";

            var payload = new
            {
                contents = new[] {
            new { parts = new object[] { new { text = prompt } } }
        }
                // Để trống generationConfig để Google tự tối ưu hóa đầu ra hình ảnh
            };

            // Gọi API với đường dẫn đã sửa
            var response = await _httpClient.PostAsJsonAsync(
                $"{modelName}:generateContent?key={apiKey}",
                payload);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<BananaResponse>();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Google API Error: {errorContent}");
            return null;
        }
    }
}
