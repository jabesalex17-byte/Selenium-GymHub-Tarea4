using GymHub.E2E.Infrastructure;
using GymHub.E2E.Pages;

namespace GymHub.E2E.Tests;

[Historia("HU-05")]
public class EditarSocioTests : BaseTest
{
    [Test, Tipo(TipoDe.Feliz)]
    [Description("Al editar un socio se cargan sus datos, se cambia el nombre y la tabla muestra el cambio.")]
    public void EditarSocio_CambiandoElNombre_ActualizaLaTabla()
    {
        SemillaApi.CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com", "809-555-0101");
        var socios = EntrarAlPanel();
        socios.EsperarFilas(1);

        socios.Editar("ana.perez@gym.com");
        Assert.That(socios.TituloFormulario, Is.EqualTo("Editando a Ana Pérez"));
        Assert.That(socios.ValorDe("f-firstName"), Is.EqualTo("Ana"));
        socios.Escribir("f-firstName", "Anita").Guardar();

        Assert.That(socios.EsperarMensaje("Cambios guardados"), Is.EqualTo("Cambios guardados"));
        Espera.Hasta(() => socios.TextoFila("ana.perez@gym.com").StartsWith("Anita Pérez"), "el nombre actualizado");
        Assert.That(socios.TituloFormulario, Is.EqualTo("Nuevo socio"));
    }

    [Test, Tipo(TipoDe.Feliz)]
    [Description("El botón Desactivar cambia el estado del socio a No y el botón pasa a ser Activar.")]
    public void CambiarEstado_Desactivar_MarcaAlSocioComoInactivo()
    {
        SemillaApi.CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com");
        var socios = EntrarAlPanel();
        socios.EsperarFilas(1);

        socios.ClicEnFila("ana.perez@gym.com", "Desactivar");

        socios.EsperarMensaje("Estado actualizado");
        Espera.Hasta(() => socios.TextoFila("ana.perez@gym.com").Contains(" No "), "el estado Inactivo");
        Assert.That(socios.TextoFila("ana.perez@gym.com"), Does.Contain("Activar"));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Cambiar el correo por el de otro socio se rechaza y la tabla no cambia.")]
    public void EditarSocio_ConElCorreoDeOtro_MuestraError()
    {
        SemillaApi.CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com");
        SemillaApi.CrearSocio("Luis", "Mejía", 35, "luis.mejia@gym.com");
        var socios = EntrarAlPanel();
        socios.EsperarFilas(2);

        socios.Editar("ana.perez@gym.com");
        socios.Escribir("f-email", "luis.mejia@gym.com").Guardar();

        Assert.That(socios.EsperarMensaje("Ya existe"), Is.EqualTo("Ya existe un socio con ese correo"));
        socios.Campo("cancelar").Click();
        Assert.That(socios.TextoFila("ana.perez@gym.com"), Does.StartWith("Ana Pérez"));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Si se borra un campo obligatorio al editar, el navegador impide guardar.")]
    public void EditarSocio_DejandoElNombreVacio_NoSeGuarda()
    {
        SemillaApi.CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com");
        var socios = EntrarAlPanel();
        socios.EsperarFilas(1);

        socios.Editar("ana.perez@gym.com");
        socios.Escribir("f-firstName", "").Guardar();

        Assert.That(socios.CampoValido("f-firstName"), Is.False);
        Assert.That(socios.Mensaje, Is.Empty);
        Assert.That(socios.TextoFila("ana.perez@gym.com"), Does.StartWith("Ana Pérez"));
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Al editar, las edades 12 y 100 se guardan; 11 y 101 no son válidas.")]
    public void EditarSocio_ConEdadesLimite_RespetaElRango()
    {
        SemillaApi.CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com");
        var socios = EntrarAlPanel();
        socios.EsperarFilas(1);

        socios.Editar("ana.perez@gym.com").Escribir("f-age", "100").Guardar();
        socios.EsperarMensaje("Cambios guardados");
        Espera.Hasta(() => socios.TextoFila("ana.perez@gym.com").Contains(" 100 "), "la edad 100 guardada");

        socios.Editar("ana.perez@gym.com").Escribir("f-age", "12").Guardar();
        Espera.Hasta(() => socios.TextoFila("ana.perez@gym.com").Contains(" 12 "), "la edad 12 guardada");

        socios.Editar("ana.perez@gym.com").Escribir("f-age", "101");
        Assert.That(socios.CampoValido("f-age"), Is.False, "101 años debe ser inválido");
        socios.Escribir("f-age", "11");
        Assert.That(socios.CampoValido("f-age"), Is.False, "11 años debe ser inválido");
    }
}
