using GymHub.E2E.Infrastructure;
using GymHub.E2E.Pages;

namespace GymHub.E2E.Tests;

[Historia("HU-03")]
public class CrearSocioTests : BaseTest
{
    [Test, Tipo(TipoDe.Feliz)]
    [Description("Con datos válidos el socio se crea y aparece en la tabla.")]
    public void CrearSocio_ConDatosValidos_AparecenEnLaTabla()
    {
        var socios = EntrarAlPanel();

        socios.CrearSocio("Ana", "Pérez", "28", "ana.perez@gym.com", "809-555-0101");

        Assert.That(socios.EsperarMensaje("Socio agregado"), Is.EqualTo("Socio agregado"));
        socios.EsperarFilas(1);
        Assert.That(socios.TextoFila("ana.perez@gym.com"), Does.StartWith("Ana Pérez 28 ana.perez@gym.com"));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Un correo que ya pertenece a otro socio se rechaza con un mensaje y no se crea un duplicado.")]
    public void CrearSocio_ConCorreoRepetido_MuestraErrorYNoDuplica()
    {
        SemillaApi.CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com");
        var socios = EntrarAlPanel();
        socios.EsperarFilas(1);

        socios.CrearSocio("Otra", "Persona", "30", "ANA.PEREZ@gym.com");

        Assert.That(socios.EsperarMensaje("Ya existe"), Is.EqualTo("Ya existe un socio con ese correo"));
        Assert.That(socios.Filas(), Has.Count.EqualTo(1));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Con el formulario vacío el navegador impide guardar y no se crea ningún socio.")]
    public void CrearSocio_ConFormularioVacio_NoSeCrea()
    {
        var socios = EntrarAlPanel();

        socios.Guardar();

        Assert.That(socios.FormularioValido(), Is.False);
        Assert.That(socios.CampoValido("f-firstName"), Is.False);
        Assert.That(socios.Filas(), Is.Empty);
        Assert.That(socios.Mensaje, Is.Empty);
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Un teléfono con letras es inválido y el formulario no se envía.")]
    public void CrearSocio_ConTelefonoConLetras_NoSeCrea()
    {
        var socios = EntrarAlPanel();

        socios.Llenar("Ana", "Pérez", "28", "ana@gym.com", "abcdefgh").Guardar();

        Assert.That(socios.CampoValido("f-phoneNumber"), Is.False);
        Assert.That(socios.Filas(), Is.Empty);
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Las edades límite 12 y 100 se aceptan.")]
    public void CrearSocio_ConEdadMinimaYMaxima_SeAceptan()
    {
        var socios = EntrarAlPanel();

        socios.CrearSocio("Joven", "Minimo", "12", "joven@gym.com");
        socios.EsperarMensaje("Socio agregado");
        socios.EsperarFilas(1);
        socios.CrearSocio("Veterano", "Maximo", "100", "veterano@gym.com");

        socios.EsperarFilas(2);
        Assert.That(socios.TextoFila("joven@gym.com"), Does.Contain(" 12 "));
        Assert.That(socios.TextoFila("veterano@gym.com"), Does.Contain(" 100 "));
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Las edades 11 y 101, justo fuera del rango, se rechazan; 12 es válida.")]
    public void CrearSocio_ConEdadFueraDeRango_SeRechaza()
    {
        var socios = EntrarAlPanel();
        socios.Llenar("Ana", "Pérez", "11", "ana@gym.com");
        Assert.That(socios.CampoValido("f-age"), Is.False, "11 años debe ser inválido");

        socios.Escribir("f-age", "101");
        Assert.That(socios.CampoValido("f-age"), Is.False, "101 años debe ser inválido");

        socios.Escribir("f-age", "12");
        Assert.That(socios.CampoValido("f-age"), Is.True, "12 años debe ser válido");

        socios.Escribir("f-age", "11").Guardar();
        Assert.That(socios.Filas(), Is.Empty);
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("El nombre admite 50 caracteres como máximo: un texto de 51 se recorta a 50 y se guarda.")]
    public void CrearSocio_ConNombreDeCincuentaYUnCaracteres_SeRecortaACincuenta()
    {
        var socios = EntrarAlPanel();

        socios.Llenar(new string('N', 51), "Largo", "30", "largo@gym.com");

        Assert.That(socios.ValorDe("f-firstName"), Has.Length.EqualTo(50));
        socios.Guardar();
        socios.EsperarMensaje("Socio agregado");
        socios.EsperarFilas(1);
        Assert.That(socios.TextoFila("largo@gym.com"), Does.StartWith(new string('N', 50) + " Largo"));
    }
}
