using System.Net;
using System.Net.Http.Json;

namespace GymHub.Tests;

public class AuthTests : IDisposable
{
    private readonly ApiFixture _api = new();
    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Los_socios_exigen_sesion()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.SendAnonymous(HttpMethod.Get, "/api/members")).Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.SendAnonymous(HttpMethod.Post, "/api/members", new { })).Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.SendAnonymous(HttpMethod.Delete, "/api/members/1")).Status);
    }

    [Fact]
    public async Task Login_correcto_devuelve_el_usuario_y_abre_la_sesion()
    {
        var client = _api.CreateClient();
        var login = await client.PostAsJsonAsync("/api/auth/login", new { username = ApiFixture.Usuario, password = ApiFixture.Clave });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/members")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Theory]
    [InlineData("admin", "incorrecta")]
    [InlineData("otro", "Gym2026!")]
    public async Task Login_con_credenciales_incorrectas_devuelve_401(string usuario, string clave)
    {
        var (status, body) = await _api.SendAnonymous(HttpMethod.Post, "/api/auth/login", new { username = usuario, password = clave });
        Assert.Equal(HttpStatusCode.Unauthorized, status);
        Assert.Equal("Usuario o contraseña incorrectos", body.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Login_valida_campos_vacios_y_largos()
    {
        var (s1, b1) = await _api.SendAnonymous(HttpMethod.Post, "/api/auth/login", new { username = "", password = "" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, s1);
        Assert.Equal(2, b1.GetProperty("errors").GetArrayLength());
        var (s2, _) = await _api.SendAnonymous(HttpMethod.Post, "/api/auth/login", new { username = new string('a', 51), password = "x" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, s2);
    }

    [Fact]
    public async Task Logout_cierra_la_sesion()
    {
        var client = _api.CreateClient();
        await client.PostAsJsonAsync("/api/auth/login", new { username = ApiFixture.Usuario, password = ApiFixture.Clave });
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/members")).StatusCode);
    }

    [Fact]
    public async Task La_pagina_de_login_es_publica()
    {
        var response = await _api.CreateClient().GetAsync("/login.html");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Iniciar sesión", await response.Content.ReadAsStringAsync());
    }
}
