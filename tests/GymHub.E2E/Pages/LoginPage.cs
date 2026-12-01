using GymHub.E2E.Infrastructure;

namespace GymHub.E2E.Pages;

public class LoginPage(IWebDriver driver)
{
    public LoginPage Abrir()
    {
        driver.Navigate().GoToUrl(AppServer.BaseUrl + "/login.html");
        Espera.Elemento(() => driver.FindElement(By.Id("login-form")), "el formulario de login");
        CamaraLenta.Pausa();
        return this;
    }

    public LoginPage EscribirUsuario(string usuario) => Escribir("username", usuario);

    public LoginPage EscribirClave(string clave) => Escribir("password", clave);

    public LoginPage Enviar()
    {
        driver.FindElement(By.Id("login-btn")).Click();
        CamaraLenta.Pausa();
        return this;
    }

    public void IniciarSesion(string usuario, string clave) =>
        EscribirUsuario(usuario).EscribirClave(clave).Enviar();

    public string EsperarMensaje()
    {
        Espera.Hasta(() => driver.FindElement(By.Id("message")).Text.Length > 0, "un mensaje en el login");
        return driver.FindElement(By.Id("message")).Text;
    }

    private LoginPage Escribir(string id, string texto)
    {
        var campo = driver.FindElement(By.Id(id));
        campo.Clear();
        if (texto.Length > 0) campo.SendKeys(texto);
        CamaraLenta.Pausa();
        return this;
    }
}
