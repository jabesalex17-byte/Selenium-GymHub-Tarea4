namespace GymHub.E2E.Infrastructure;

/// <summary>Esperas explícitas por consulta repetida (sin dormir tiempos fijos).</summary>
public static class Espera
{
    public static readonly TimeSpan Limite = TimeSpan.FromSeconds(8);

    public static void Hasta(Func<bool> condicion, string queEspera, TimeSpan? limite = null)
    {
        var fin = DateTime.UtcNow + (limite ?? Limite);
        while (DateTime.UtcNow < fin)
        {
            try
            {
                if (condicion()) return;
            }
            catch (Exception e) when (e is NoSuchElementException or StaleElementReferenceException
                                          or ElementNotInteractableException or InvalidOperationException) { }
            Thread.Sleep(100);
        }
        throw new WebDriverTimeoutException($"Se agotó el tiempo esperando: {queEspera}");
    }

    public static T Elemento<T>(Func<T?> buscar, string queEspera) where T : class
    {
        T? resultado = null;
        Hasta(() => (resultado = buscar()) is not null, queEspera);
        return resultado!;
    }
}

/// <summary>Cámara lenta opcional para grabar el video: SLOWMO_MS=700 pausa tras cada acción.</summary>
public static class CamaraLenta
{
    private static readonly int Ms = int.TryParse(Environment.GetEnvironmentVariable("SLOWMO_MS"), out var v) ? v : 0;

    public static void Pausa()
    {
        if (Ms > 0) Thread.Sleep(Ms);
    }
}
