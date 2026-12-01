namespace GymHub.E2E.Infrastructure;

public static class RepoPaths
{
    public static string Root { get; } = Buscar();

    public static string Reportes => Path.Combine(Root, "reports");
    public static string Capturas => Path.Combine(Reportes, "capturas");

    private static string Buscar()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "GymHub.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("No se encontró la raíz del repositorio (GymHub.sln).");
    }
}
