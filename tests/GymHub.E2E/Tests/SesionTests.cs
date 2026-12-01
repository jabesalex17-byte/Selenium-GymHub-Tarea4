using GymHub.E2E.Infrastructure;
using GymHub.E2E.Pages;

namespace GymHub.E2E.Tests;

[Historia("HU-02")]
public class SesionTests : BaseTest
{
    [Test, Tipo(TipoDe.Feliz)]
    [Description("Al cerrar sesión se vuelve al login y el panel ya no se puede ver.")]
    public void CerrarSesion_VuelveAlLogin()
    {
        EntrarAlPanel();

        Driver.FindElement(By.Id("cerrar-sesion")).Click();
        Espera.Hasta(() => Driver.Url.Contains("login.html"), "volver a la página de login");

        Driver.Navigate().GoToUrl(Url + "/");
        Espera.Hasta(() => Driver.Url.Contains("login.html"), "ser redirigido al login al abrir el panel");
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Sin haber iniciado sesión, abrir el panel redirige al login.")]
    public void PanelSinSesion_RedirigeAlLogin()
    {
        Driver.Navigate().GoToUrl(Url + "/");

        Espera.Hasta(() => Driver.Url.Contains("login.html"), "ser redirigido al login");
        Assert.That(Driver.FindElements(By.Id("socio-form")), Is.Empty);
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Si la cookie de sesión desaparece (sesión vencida), la siguiente carga manda al login.")]
    public void SesionVencida_AlRecargarRedirigeAlLogin()
    {
        EntrarAlPanel();

        Driver.Manage().Cookies.DeleteAllCookies();
        Driver.Navigate().Refresh();

        Espera.Hasta(() => Driver.Url.Contains("login.html"), "ser redirigido al login con la sesión vencida");
    }
}
