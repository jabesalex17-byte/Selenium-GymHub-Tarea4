using GymHub.E2E.Infrastructure;
using GymHub.E2E.Pages;

namespace GymHub.E2E.Tests;

[Historia("HU-04")]
public class ListarBuscarTests : BaseTest
{
    [Test, Tipo(TipoDe.Feliz)]
    [Description("La tabla muestra todos los socios y la búsqueda por nombre deja solo al que coincide.")]
    public void ListarYBuscar_MuestraTodosYFiltraPorNombre()
    {
        SemillaApi.CrearTresSocios();
        var socios = EntrarAlPanel();

        socios.EsperarFilas(3);
        socios.Buscar("Luis").EsperarFilas(1);

        Assert.That(socios.TextoFila("luis.mejia@gym.com"), Does.Contain("Luis Mejía"));
    }

    [Test, Tipo(TipoDe.Feliz)]
    [Description("La búsqueda también encuentra por correo y no distingue mayúsculas de minúsculas.")]
    public void Buscar_PorCorreoYSinDistinguirMayusculas_Encuentra()
    {
        SemillaApi.CrearTresSocios();
        var socios = EntrarAlPanel();
        socios.EsperarFilas(3);

        socios.Buscar("CARLA.RUIZ").EsperarFilas(1);

        Assert.That(socios.TextoFila("carla.ruiz@gym.com"), Does.Contain("Carla Ruiz"));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Una búsqueda sin coincidencias deja la tabla vacía y muestra el aviso.")]
    public void Buscar_SinCoincidencias_MuestraAvisoDeVacio()
    {
        SemillaApi.CrearTresSocios();
        var socios = EntrarAlPanel();
        socios.EsperarFilas(3);

        socios.Buscar("zzz-no-existe").EsperarFilas(0);

        Assert.That(socios.MensajeVacioVisible(), Is.True);
        Assert.That(Driver.FindElement(By.Id("empty")).Text, Is.EqualTo("No hay socios todavía."));
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Sin socios registrados la tabla está vacía y se muestra el aviso.")]
    public void Listar_SinSocios_MuestraAvisoDeVacio()
    {
        var socios = EntrarAlPanel();

        socios.EsperarFilas(0);
        Espera.Hasta(socios.MensajeVacioVisible, "el aviso de lista vacía");
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Texto con etiquetas HTML o muy largo no rompe la página ni ejecuta código; al borrar la búsqueda vuelve la lista completa.")]
    public void Buscar_ConTextoExtremo_NoRompeLaPagina()
    {
        SemillaApi.CrearTresSocios();
        var socios = EntrarAlPanel();
        socios.EsperarFilas(3);

        socios.Buscar("<script>alert('x')</script>").EsperarFilas(0);
        Assert.That(Driver.FindElements(By.Id("socio-form")), Is.Not.Empty, "la página sigue funcionando");

        socios.Buscar(new string('x', 300)).EsperarFilas(0);
        Assert.That(socios.Mensaje, Is.Empty, "no debe aparecer un error");

        socios.Buscar("").EsperarFilas(3);
    }
}
