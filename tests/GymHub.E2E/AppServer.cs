using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

using GymHub.E2E.Infrastructure;

namespace GymHub.E2E;

/// <summary>
/// Levanta la aplicación real (Kestrel) una sola vez para toda la corrida, con una carpeta de datos
/// temporal, y al terminar la apaga y escribe el reporte HTML.
/// </summary>
[SetUpFixture]
public class AppServer
{
    private static Process? _process;

    public static string BaseUrl { get; private set; } = "";
    public static string DataDir { get; } = Path.Combine(Path.GetTempPath(), "gymhub-e2e-" + Guid.NewGuid().ToString("N"));
    public static string Usuario => "admin";
    public static string Clave => "Gym2026!";

    [OneTimeSetUp]
    public void Iniciar()
    {
        ReportWriter.Preparar();

        var root = RepoPaths.Root;
        var apiDir = Path.Combine(root, "src", "GymHub.Api");
        var dll = Directory.GetFiles(Path.Combine(apiDir, "bin"), "GymHub.Api.dll", SearchOption.AllDirectories)
            .OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()
            ?? throw new FileNotFoundException("No se encontró GymHub.Api.dll. Ejecuta 'dotnet build' primero.");

        Directory.CreateDirectory(DataDir);
        BaseUrl = $"http://localhost:{PuertoLibre()}";

        var info = new ProcessStartInfo("dotnet", $"\"{dll}\" --urls {BaseUrl} --contentRoot \"{apiDir}\"")
        {
            WorkingDirectory = apiDir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        info.Environment["DataDir"] = DataDir;
        info.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";
        _process = Process.Start(info) ?? throw new InvalidOperationException("No se pudo iniciar la aplicación.");
        _process.OutputDataReceived += (_, _) => { };
        _process.ErrorDataReceived += (_, _) => { };
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        EsperarQueResponda();
        TestContext.Progress.WriteLine($"Aplicación en {BaseUrl} (datos en {DataDir})");
    }

    [OneTimeTearDown]
    public void Detener()
    {
        try
        {
            if (_process is { HasExited: false })
            {
                _process.Kill(entireProcessTree: true);
                _process.WaitForExit(5000);
            }
        }
        catch (InvalidOperationException) { }

        ReportWriter.Escribir();
        try { Directory.Delete(DataDir, recursive: true); } catch (IOException) { }
    }

    /// <summary>Borra todos los socios para que cada prueba empiece desde cero.</summary>
    public static void ReiniciarDatos()
    {
        if (!Directory.Exists(DataDir)) return;
        foreach (var file in Directory.GetFiles(DataDir, "*.json")) File.Delete(file);
    }

    private static int PuertoLibre()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static void EsperarQueResponda()
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var limite = DateTime.UtcNow.AddSeconds(40);
        while (DateTime.UtcNow < limite)
        {
            if (_process!.HasExited) throw new InvalidOperationException("La aplicación se cerró al iniciar.");
            try
            {
                if (http.GetAsync(BaseUrl + "/login.html").GetAwaiter().GetResult().IsSuccessStatusCode) return;
            }
            catch (HttpRequestException) { }
            catch (TaskCanceledException) { }
            Thread.Sleep(300);
        }
        throw new TimeoutException("La aplicación no respondió a tiempo.");
    }
}
