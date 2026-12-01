namespace GymHub.E2E.Infrastructure;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class HistoriaAttribute(string id) : PropertyAttribute("Historia", id);

[AttributeUsage(AttributeTargets.Method)]
public sealed class TipoAttribute(string tipo) : PropertyAttribute("Tipo", tipo);

public static class TipoDe
{
    public const string Feliz = "Camino feliz";
    public const string Negativa = "Prueba negativa";
    public const string Limites = "Prueba de límites";
}
