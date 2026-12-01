using System.Net;
using System.Net.Http.Json;

namespace GymHub.E2E.Infrastructure;

/// <summary>
/// Prepara datos de partida llamando a la API (con sesión iniciada). Solo se usa en el "Arrange" de las
/// pruebas: las acciones que se verifican siempre se hacen con Selenium en el navegador.
/// </summary>
public static class SemillaApi
{
    public static void CrearSocio(string nombre, string apellido, int edad, string correo, string? telefono = null, bool activo = true)
    {
        var handler = new HttpClientHandler { CookieContainer = new CookieContainer() };
        using var http = new HttpClient(handler) { BaseAddress = new Uri(AppServer.BaseUrl) };
        http.PostAsJsonAsync("/api/auth/login", new { username = AppServer.Usuario, password = AppServer.Clave })
            .GetAwaiter().GetResult().EnsureSuccessStatusCode();
        var response = http.PostAsJsonAsync("/api/members",
            new { firstName = nombre, lastName = apellido, age = edad, email = correo, phoneNumber = telefono, active = activo })
            .GetAwaiter().GetResult();
        response.EnsureSuccessStatusCode();
    }

    public static void CrearTresSocios()
    {
        CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com", "809-555-0101");
        CrearSocio("Luis", "Mejía", 35, "luis.mejia@gym.com", "809-555-0102");
        CrearSocio("Carla", "Ruiz", 22, "carla.ruiz@gym.com");
    }
}
