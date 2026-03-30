using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

public class ApiService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly IJSRuntime _js;

    public string? Token { get; private set; }

    public ApiService(HttpClient http, IConfiguration config, IJSRuntime js)
    {
        _http = http;
        _config = config;
        _js = js;

        var baseUrl = _config["ApiSettings:BaseUrl"];
        _http.BaseAddress = new Uri(baseUrl!);
    }

    // 🔐 GUARDAR TOKEN
    public async Task SetToken(string token)
    {
        Token = token;
        await _js.InvokeVoidAsync("localStorage.setItem", "token", token);
    }

    // 🔐 CARGAR TOKEN
    public async Task LoadToken()
    {
        Token = await _js.InvokeAsync<string>("localStorage.getItem", "token");
    }

    // 🔐 LOGOUT
    public async Task Logout()
    {
        Token = null;
        _http.DefaultRequestHeaders.Authorization = null; // 🔥 limpiar header
        await _js.InvokeVoidAsync("localStorage.removeItem", "token");
    }

    // 🔐 AGREGAR AUTH HEADER
    private void AddAuth()
    {
        if (!string.IsNullOrEmpty(Token))
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", Token);
        }
    }

    // ================================
    // 🔥 PERMISOS DESDE TOKEN
    // ================================
    public List<string> GetPermisos()
    {
        if (string.IsNullOrEmpty(Token))
            return new List<string>();

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(Token);

        return jwt.Claims
            .Where(c => c.Type == "permiso")
            .Select(c => c.Value)
            .ToList();
    }

    public bool TienePermiso(string permiso)
    {
        return GetPermisos().Contains(permiso);
    }

    // ================================
    // 📥 GET (READ)
    // ================================
    public async Task<T?> GetAsync<T>(string url)
    {
        AddAuth();

        var res = await _http.GetAsync(url);

        if (!res.IsSuccessStatusCode)
            return default;

        var json = await res.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<T>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    // ================================
    // 📤 POST (CREATE)
    // ================================
    public async Task<T?> PostAsync<T>(string url, object data)
    {
        AddAuth();

        var content = new StringContent(
            JsonSerializer.Serialize(data),
            Encoding.UTF8,
            "application/json");

        var res = await _http.PostAsync(url, content);

        if (!res.IsSuccessStatusCode)
            return default;

        var json = await res.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<T>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    // ================================
    // ✏️ PUT (UPDATE)
    // ================================
    public async Task<bool> PutAsync(string url, object data)
    {
        AddAuth();

        var content = new StringContent(
            JsonSerializer.Serialize(data),
            Encoding.UTF8,
            "application/json");

        var res = await _http.PutAsync(url, content);

        return res.IsSuccessStatusCode;
    }

    // ================================
    // 🗑️ DELETE
    // ================================
    public async Task<bool> DeleteAsync(string url)
    {
        AddAuth();

        var res = await _http.DeleteAsync(url);

        return res.IsSuccessStatusCode;
    }
}