using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace TechShopWinform;

internal static class Program
{
    public static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("http://127.0.0.1:3200/"),
        Timeout = TimeSpan.FromSeconds(20)
    };

    public static List<TopProduct> Top { get; private set; } = new();
    public static List<Product> Products { get; private set; } = new();
    public static bool IsLoggedIn { get; private set; }

    public static async Task LoginAsync(string token)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, "auth");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage response = await Client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        Client.DefaultRequestHeaders.Authorization = request.Headers.Authorization;
        IsLoggedIn = true;
    }

    public static async Task UpdateLists()
    {
        Top = await Client.GetFromJsonAsync<List<TopProduct>>("top10") ?? new();
        Products = await Client.GetFromJsonAsync<List<Product>>("api/products") ?? new();
    }

    public static async Task<string> ResultAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return "Sikeres művelet. Bezárhatja ezt az ablakot.";

        string content = await response.Content.ReadAsStringAsync();
        try
        {
            using JsonDocument document = JsonDocument.Parse(content);
            content = document.RootElement.GetProperty("error").GetString() ?? content;
        }
        catch (Exception) { }
        return $"Hiba (HTTP {(int)response.StatusCode}): {content}";
    }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
