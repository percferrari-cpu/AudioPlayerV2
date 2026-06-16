using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AudioPlayerV2
{
    public static class Database
    {
        private static readonly HttpClient http = new();
        private const string BaseUrl = "https://hqznezebwonidggrnyaj.supabase.co/rest/v1/";
        private const string ApiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Imhxem5lemVid29uaWRnZ3JueWFqIiwicm9sZSI6ImFub24iLCJpYXQiOjE3Nzg0MDM0NTIsImV4cCI6MjA5Mzk3OTQ1Mn0.U8pfsINRfKc5B2BV4xQgP2_eUZN3hJxxsKoRnJet4us";

        static Database()
        {
            http.DefaultRequestHeaders.Add("apikey", ApiKey);
            http.DefaultRequestHeaders.Add("Authorization", $"Bearer {ApiKey}");
            http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public static async Task<JsonElement> GetAsync(string table, string query = "")
        {
            var url = $"{BaseUrl}{table}?{query}";
            var response = await http.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonDocument.Parse(json).RootElement;
        }

        public static async Task<JsonElement> PostAsync(string table, object data)
        {
            var url = $"{BaseUrl}{table}";
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await http.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            // Если есть тело ответа, парсим, иначе возвращаем пустой элемент
            var body = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(body))
            {
                try { return JsonDocument.Parse(body).RootElement; }
                catch { /* игнорируем ошибку парсинга, если вставка прошла */ }
            }
            return JsonDocument.Parse("{}").RootElement;
        }

        public static async Task PatchAsync(string table, string filter, object data)
        {
            var url = $"{BaseUrl}{table}?{filter}";
            var json = JsonSerializer.Serialize(data);
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Add("X-HTTP-Method-Override", "PATCH");
            var response = await http.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"PATCH failed ({response.StatusCode}): {errorBody}");
            }
        }

        public static async Task DeleteAsync(string table, string filter)
        {
            var url = $"{BaseUrl}{table}?{filter}";
            var response = await http.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
        }

        public static async Task<bool> CheckConnectionAsync()
        {
            try
            {
                await GetAsync("roles", "select=roleid");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}