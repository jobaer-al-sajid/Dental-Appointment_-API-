using System.Net.Http.Headers;
using System.Text.Json;

namespace DentalWeb.Services
{
    public record ApiResult<T>(bool Ok, T? Data, string? Message);

    public class ApiClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _ctx;
        private static readonly JsonSerializerOptions J = new(JsonSerializerDefaults.Web);

        public ApiClient(HttpClient http, IHttpContextAccessor ctx) { _http = http; _ctx = ctx; }

        public Task<ApiResult<T>> Get<T>(string url) => Send<T>(HttpMethod.Get, url);
        public Task<ApiResult<T>> Post<T>(string url, object? body = null) => Send<T>(HttpMethod.Post, url, body);
        public Task<ApiResult<T>> Put<T>(string url, object? body = null) => Send<T>(HttpMethod.Put, url, body);

        private async Task<ApiResult<T>> Send<T>(HttpMethod method, string url, object? body = null)
        {
            var req = new HttpRequestMessage(method, url);
            var token = _ctx.HttpContext?.User.FindFirst("token")?.Value;
            if (token != null) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (body != null) req.Content = JsonContent.Create(body);

            try
            {
                var res = await _http.SendAsync(req);
                var text = await res.Content.ReadAsStringAsync();

                if (res.IsSuccessStatusCode)
                {
                    T? data = default;
                    if (!string.IsNullOrWhiteSpace(text) && typeof(T) != typeof(object))
                        data = JsonSerializer.Deserialize<T>(text, J);
                    return new ApiResult<T>(true, data, null);
                }

                string msg = res.StatusCode switch
                {
                    System.Net.HttpStatusCode.Unauthorized => "Abar login koro",
                    System.Net.HttpStatusCode.Forbidden => "Ei kaj er permission nai",
                    _ => "Kichu ekta vul hoyeche"
                };
                try
                {
                    using var doc = JsonDocument.Parse(text);
                    if (doc.RootElement.TryGetProperty("message", out var m))
                        msg = m.GetString() ?? msg;
                }
                catch { }
                return new ApiResult<T>(false, default, msg);
            }
            catch (HttpRequestException)
            {
                return new ApiResult<T>(false, default, "API connect hocche na. DentalApi run ache kina dekho.");
            }
        }
    }
}