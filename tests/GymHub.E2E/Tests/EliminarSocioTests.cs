using GymHub.E2E.Infrastructure;
using GymHub.E2E.Pages;

namespace GymHub.E2E.Tests;

[Historia("HU-06")]
public class EliminarSocioTests : BaseTest
{
    [Test, Tipo(TipoDe.Feliz)]
    [Description("Al confirmar la eliminación el socio desaparece de la tabla y quedan los demás.")]
    public void EliminarSocio_ConfirmandoLaAccion_LoQuitaDeLaTabla()
    {
        SemillaApi.CrearTresSocios();
        var socios = EntrarAlPanel();
        socios.EsperarFilas(3);

        socios.Eliminar("luis.mejia@gym.com").AceptarConfirmacion();

        Assert.That(socios.EsperarMensaje("Socio eliminado"), Is.EqualTo("Socio eliminado"));
        socios.EsperarFilas(2);
        Assert.That(socios.Filas().Any(f => f.Text.Contains("luis.mejia@gym.com")), Is.False);
    }

    [Test, Tipo(TipoDe.Negativa)]
    [Description("Si se cancela la confirmación no se elimina a nadie.")]
    public void EliminarSocio_CancelandoLaConfirmacion_NoElimina()
    {
        SemillaApi.CrearTresSocios();
        var socios = EntrarAlPanel();
        socios.EsperarFilas(3);

        socios.Eliminar("luis.mejia@gym.com").CancelarConfirmacion();

        Assert.That(socios.Filas(), Has.Count.EqualTo(3));
        Assert.That(socios.Mensaje, Is.Empty);
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Al eliminar al único socio la tabla queda vacía y aparece el aviso de lista vacía.")]
    public void EliminarSocio_UnicoSocio_DejaLaListaVacia()
    {
        SemillaApi.CrearSocio("Ana", "Pérez", 28, "ana.perez@gym.com");
        var socios = EntrarAlPanel();
        socios.EsperarFilas(1);

        socios.Eliminar("ana.perez@gym.com").AceptarConfirmacion();

        socios.EsperarFilas(0);
        Espera.Hasta(socios.MensajeVacioVisible, "el aviso de lista vacía");
    }

    [Test, Tipo(TipoDe.Limites)]
    [Description("Se pueden eliminar el primero y el último de la lista, uno tras otro, sin errores.")]
    public void EliminarSocio_PrimeroYUltimo_FuncionaEnLosExtremos()
    {
        SemillaApi.CrearTresSocios();
        var socios = EntrarAlPanel();
        socios.EsperarFilas(3);

        socios.Eliminar("ana.perez@gym.com").AceptarConfirmacion();
        socios.EsperarFilas(2);
        socios.Eliminar("carla.ruiz@gym.com").AceptarConfirmacion();

        socios.EsperarFilas(1);
        Assert.That(socios.TextoFila("luis.mejia@gym.com"), Does.StartWith("Luis Mejía"));
    }
}
