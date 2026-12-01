using System.Diagnostics;
using GymHub.E2E.Pages;
using OpenQA.Selenium.Chrome;

namespace GymHub.E2E.Infrastructure;

/// <summary>
/// Cada prueba abre su propio Chrome, parte de datos vacíos y, al terminar, toma una captura automática
/// y registra el resultado para el reporte HTML.
/// </summary>
public abstract class BaseTest
{
    private readonly Stopwatch _reloj = new();

    protected IWebDriver Driver { get; private set; } = null!;
    protected static string Url => AppServer.BaseUrl;

    [SetUp]
    public void AbrirNavegador()
    {
        AppServer.ReiniciarDatos();
        Driver = CrearChrome();
        _reloj.Restart();
    }

    [TearDown]
    public void CerrarNavegador()
    {
        _reloj.Stop();
        var test = TestContext.CurrentContext.Test;
        var captura = "";
        try
        {
            captura = ReportWriter.NombreDeCaptura(test.Name);
            ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(Path.Combine(RepoPaths.Capturas, captura));
        }
        catch (Exception e) when (e is WebDriverException or IOException)
        {
            captura = "";
        }

        var resultado = TestContext.CurrentContext.Result;
        ReportWriter.Agregar(new ResultadoPrueba(
            test.Properties.Get("Historia") as string ?? "Sin historia",
            test.Properties.Get("Tipo") as string ?? "",
            test.Name,
            test.Properties.Get("Description") as string ?? "",
            resultado.Outcome.Status.ToString(),
            _reloj.Elapsed.TotalSeconds,
            resultado.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed ? resultado.Message : null,
            captura));

        try { Driver.Quit(); } catch (WebDriverException) { }
    }

    protected SociosPage EntrarAlPanel()
    {
        SociosPage.IniciarSesion(Driver);
        return new SociosPage(Driver);
    }

    private static IWebDriver CrearChrome()
    {
        var opciones = new ChromeOptions();
        opciones.AddArguments("--window-size=1366,900", "--disable-search-engine-choice-screen", "--no-first-run",
            "--no-default-browser-check", "--disable-notifications");
        opciones.AddUserProfilePreference("credentials_enable_service", false);
        opciones.AddUserProfilePreference("profile.password_manager_enabled", false);
        opciones.AddUserProfilePreference("profile.password_manager_leak_detection", false);
        if (Environment.GetEnvironmentVariable("HEADLESS") == "1") opciones.AddArgument("--headless=new");

        var driver = new ChromeDriver(opciones);
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(20);
        return driver;
    }
}
