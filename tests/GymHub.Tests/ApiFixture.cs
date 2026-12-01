using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GymHub.Tests;

public sealed class ApiFixture : WebApplicationFactory<Program>
{
    public const string Usuario = "admin";
    public const string Clave = "Gym2026!";

    private HttpClient? _autenticado;

    public string DataDir { get; } = Path.Combine(Path.GetTempPath(), "gymhub-tests-" + Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        => builder.UseSetting("DataDir", DataDir);

    protected override void Dispose(bool disposing)
    {
        if (disposing) _autenticado?.Dispose();
        base.Dispose(disposing);
        if (Directory.Exists(DataDir)) Directory.Delete(DataDir, recursive: true);
    }

    public HttpClient AuthenticatedClient()
    {
        if (_autenticado is not null) return _autenticado;
        var client = CreateClient();
        var response = client.PostAsJsonAsync("/api/auth/login", new { username = Usuario, password = Clave }).GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
        return _autenticado = client;
    }

    public Task<(HttpStatusCode Status, JsonElement Body)> Send(HttpMethod method, string url, object? body = null) =>
        Send(AuthenticatedClient(), method, url, body);

    public async Task<(HttpStatusCode Status, JsonElement Body)> SendAnonymous(HttpMethod method, string url, object? body = null)
    {
        using var client = CreateClient();
        return await Send(client, method, url, body);
    }

    private static async Task<(HttpStatusCode Status, JsonElement Body)> Send(HttpClient client, HttpMethod method, string url, object? body)
    {
        var request = new HttpRequestMessage(method, url);
        if (body is not null) request.Content = JsonContent.Create(body);
        var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var json = string.IsNullOrEmpty(text) ? default : JsonDocument.Parse(text).RootElement.Clone();
        return (response.StatusCode, json);
    }
}
