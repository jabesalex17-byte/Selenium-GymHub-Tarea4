using GymHub.E2E.Infrastructure;

namespace GymHub.E2E.Pages;

/// <summary>Vista principal de socios: formulario (crear/editar), búsqueda y tabla con acciones.</summary>
public class SociosPage(IWebDriver driver)
{
    private IJavaScriptExecutor Js => (IJavaScriptExecutor)driver;

    public SociosPage Abrir()
    {
        driver.Navigate().GoToUrl(AppServer.BaseUrl + "/");
        Espera.Elemento(() => driver.FindElement(By.Id("socio-form")), "el formulario de socios");
        CamaraLenta.Pausa();
        return this;
    }

    public static void IniciarSesion(IWebDriver driver)
    {
        new LoginPage(driver).Abrir().IniciarSesion(AppServer.Usuario, AppServer.Clave);
        Espera.Hasta(() => !driver.Url.Contains("login.html"), "la redirección al panel tras el login");
        Espera.Elemento(() => driver.FindElement(By.Id("socio-form")), "el panel de socios");
    }

    public IWebElement Campo(string id) => driver.FindElement(By.Id(id));

    public SociosPage Llenar(string nombre, string apellido, string edad, string correo, string telefono = "")
    {
        Escribir("f-firstName", nombre);
        Escribir("f-lastName", apellido);
        Escribir("f-age", edad);
        Escribir("f-email", correo);
        Escribir("f-phoneNumber", telefono);
        return this;
    }

    public SociosPage Escribir(string id, string texto)
    {
        var campo = Campo(id);
        campo.Clear();
        if (texto.Length > 0) campo.SendKeys(texto);
        CamaraLenta.Pausa();
        return this;
    }

    public SociosPage Guardar()
    {
        Campo("guardar").Click();
        CamaraLenta.Pausa();
        return this;
    }

    public SociosPage CrearSocio(string nombre, string apellido, string edad, string correo, string telefono = "") =>
        Llenar(nombre, apellido, edad, correo, telefono).Guardar();

    public bool CampoValido(string id) => (bool)Js.ExecuteScript("return arguments[0].checkValidity();", Campo(id))!;

    public bool FormularioValido() => (bool)Js.ExecuteScript("return arguments[0].checkValidity();", Campo("socio-form"))!;

    public string ValorDe(string id) => Campo(id).GetAttribute("value") ?? "";

    public string Mensaje => driver.FindElement(By.Id("message")).Text;

    public string EsperarMensaje(string contiene)
    {
        Espera.Hasta(() => Mensaje.Contains(contiene, StringComparison.OrdinalIgnoreCase), $"el mensaje \"{contiene}\"");
        return Mensaje;
    }

    public IReadOnlyList<IWebElement> Filas() => driver.FindElements(By.CssSelector("#socios tr")).ToList();

    public SociosPage EsperarFilas(int cantidad)
    {
        Espera.Hasta(() => Filas().Count == cantidad, $"{cantidad} fila(s) en la tabla");
        return this;
    }

    public IWebElement Fila(string correo) =>
        Espera.Elemento(() => Filas().FirstOrDefault(f => f.Text.Contains(correo)), $"la fila del socio {correo}");

    public string TextoFila(string correo) => Fila(correo).Text.Replace("\r\n", " ").Replace("\n", " ");

    public bool MensajeVacioVisible() => driver.FindElement(By.Id("empty")).Displayed;

    public SociosPage Buscar(string texto)
    {
        var buscador = Campo("search");
        buscador.Click();
        buscador.SendKeys(Keys.Control + "a");
        buscador.SendKeys(texto.Length > 0 ? texto : Keys.Backspace);
        CamaraLenta.Pausa();
        return this;
    }

    public SociosPage ClicEnFila(string correo, string boton)
    {
        Fila(correo).FindElement(By.XPath($".//button[normalize-space()='{boton}']")).Click();
        CamaraLenta.Pausa();
        return this;
    }

    public SociosPage Editar(string correo) => ClicEnFila(correo, "Editar");

    public SociosPage Eliminar(string correo) => ClicEnFila(correo, "Eliminar");

    public SociosPage AceptarConfirmacion() => ResponderConfirmacion(aceptar: true);

    public SociosPage CancelarConfirmacion() => ResponderConfirmacion(aceptar: false);

    private SociosPage ResponderConfirmacion(bool aceptar)
    {
        Espera.Hasta(() =>
        {
            try { driver.SwitchTo().Alert(); return true; }
            catch (NoAlertPresentException) { return false; }
        }, "el cuadro de confirmación");
        var alerta = driver.SwitchTo().Alert();
        if (aceptar) alerta.Accept(); else alerta.Dismiss();
        CamaraLenta.Pausa();
        return this;
    }

    public string TituloFormulario => driver.FindElement(By.Id("form-title")).Text;
}
