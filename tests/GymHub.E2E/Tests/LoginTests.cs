using GymHub.E2E.Infrastructure;
using GymHub.E2E.Pages;

namespace GymHub.E2E.Tests;

[Historia("HU-01")]
public class LoginTests : BaseTest
{
    [Test, Tipo(TipoDe.Feliz)]
    [Description("Con usuario y contraseña correctos se entra al panel de socios y se ve el nombre del usuario.")]
    public void Login_ConCredencialesValidas_EntraAlPanel()
    {
        new LoginPage(Driver).Abrir().IniciarSesion(AppServer.Usuario, AppServer.Clave);

        Espera.Hasta(() => !Driver.Url.Contains("login.html"), "salir de la página de login");
        Espera.Hasta(() => Driver.FindElement(By.Id("usuario-actual")).Text == AppServer.Usuario, "el usuario en la cabecera");
        Assert.That(Driver.FindElement(By.Id("socio-form")).Displayed, Is.True);
        Assert.That(Driver.FindElement(By.TagName("h1")).Text, Does.Contain("Gym Hub"));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Con contraseña incorrecta se muestra el error y no se sale de la página de login.")]
    public void Login_ConContrasenaIncorrecta_MuestraError()
    {
        var login = new LoginPage(Driver).Abrir();
        login.IniciarSesion(AppServer.Usuario, "clave-equivocada");

        Assert.That(login.EsperarMensaje(), Is.EqualTo("Usuario o contraseña incorrectos"));
        Assert.That(Driver.Url, Does.Contain("login.html"));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Con un usuario que no existe se rechaza el acceso con el mismo mensaje genérico.")]
    public void Login_ConUsuarioInexistente_MuestraError()
    {
        var login = new LoginPage(Driver).Abrir();
        login.IniciarSesion("nadie", AppServer.Clave);

        Assert.That(login.EsperarMensaje(), Is.EqualTo("Usuario o contraseña incorrectos"));
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Con los campos vacíos se muestran los dos errores de validación.")]
    public void Login_ConCamposVacios_MuestraErroresDeValidacion()
    {
        var login = new LoginPage(Driver).Abrir();
        login.Enviar();

        var mensaje = login.EsperarMensaje();
        Assert.That(mensaje, Does.Contain("Usuario es obligatorio"));
        Assert.That(mensaje, Does.Contain("Contraseña es obligatoria"));
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Un usuario de 50 caracteres (el máximo) llega a validarse; con 51 se rechaza por longitud.")]
    public void Login_ConUsuarioDeCincuentaYCincuentaYUnCaracteres_RespetaElLimite()
    {
        var login = new LoginPage(Driver).Abrir();

        login.IniciarSesion(new string('a', 50), "x");
        Assert.That(login.EsperarMensaje(), Is.EqualTo("Usuario o contraseña incorrectos"));

        login.IniciarSesion(new string('a', 51), "x");
        Espera.Hasta(() => login.EsperarMensaje().Contains("50 caracteres"), "el error de longitud máxima");
        Assert.That(login.EsperarMensaje(), Is.EqualTo("Usuario no puede pasar de 50 caracteres"));
    }
}
