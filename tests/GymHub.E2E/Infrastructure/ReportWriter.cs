using System.Globalization;
using System.Net;
using System.Text;

namespace GymHub.E2E.Infrastructure;

public record ResultadoPrueba(
    string Historia, string Tipo, string Nombre, string Descripcion,
    string Estado, double Segundos, string? Mensaje, string Captura);

/// <summary>Reúne el resultado de cada escenario y genera reports/reporte.html con sus capturas.</summary>
public static class ReportWriter
{
    private static readonly List<ResultadoPrueba> Resultados = [];
    private static readonly object Candado = new();
    private static DateTime _inicio;

    private static readonly Dictionary<string, string> Historias = new()
    {
        ["HU-01"] = "Iniciar sesión",
        ["HU-02"] = "Cerrar sesión y proteger el panel",
        ["HU-03"] = "Registrar un socio",
        ["HU-04"] = "Consultar y buscar socios",
        ["HU-05"] = "Editar un socio",
        ["HU-06"] = "Eliminar un socio",
    };

    public static void Preparar()
    {
        _inicio = DateTime.Now;
        Directory.CreateDirectory(RepoPaths.Capturas);
        foreach (var png in Directory.GetFiles(RepoPaths.Capturas, "*.png")) File.Delete(png);
        lock (Candado) Resultados.Clear();
    }

    public static void Agregar(ResultadoPrueba resultado)
    {
        lock (Candado) Resultados.Add(resultado);
    }

    private static string FuenteDeImagen(string captura)
    {
        var ruta = Path.Combine(RepoPaths.Capturas, captura);
        return File.Exists(ruta)
            ? "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(ruta))
            : $"capturas/{captura}";
    }

    public static string NombreDeCaptura(string nombrePrueba)
    {
        int numero;
        lock (Candado) numero = Resultados.Count + 1;
        var limpio = new string(nombrePrueba.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
        return $"{numero:00}_{limpio.Trim('_')}.png";
    }

    public static void Escribir()
    {
        List<ResultadoPrueba> lista;
        lock (Candado) lista = Resultados.OrderBy(r => r.Historia).ThenBy(r => r.Nombre).ToList();
        var ok = lista.Count(r => r.Estado == "Passed");
        var fallos = lista.Count(r => r.Estado == "Failed");
        var otros = lista.Count - ok - fallos;
        var h = new StringBuilder();
        string E(string? s) => WebUtility.HtmlEncode(s ?? "");

        h.Append($$"""
<!DOCTYPE html>
<html lang="es"><head><meta charset="utf-8"><title>Reporte de pruebas – Gym Hub</title>
<style>
body{font-family:system-ui,Segoe UI,sans-serif;margin:0;background:#f1f5f9;color:#111827}
header{background:#0f172a;color:#fff;padding:1.5rem 2rem}header h1{margin:0}header p{margin:.3rem 0 0;color:#94a3b8}
main{max-width:1200px;margin:1.5rem auto;padding:0 1rem 3rem}
.resumen{display:grid;grid-template-columns:repeat(auto-fit,minmax(160px,1fr));gap:.75rem;margin-bottom:1.5rem}
.card{background:#fff;border-radius:10px;padding:1rem;box-shadow:0 1px 3px rgba(0,0,0,.1)}
.card b{display:block;font-size:1.8rem}.ok{color:#15803d}.fail{color:#b91c1c}
h2{margin:1.5rem 0 .5rem}table{width:100%;border-collapse:collapse;background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 1px 3px rgba(0,0,0,.1)}
th,td{padding:.55rem .7rem;text-align:left;border-bottom:1px solid #e5e7eb;vertical-align:top;font-size:.9rem}
th{background:#e2e8f0;font-size:.75rem;text-transform:uppercase}
.badge{padding:.15rem .5rem;border-radius:999px;font-size:.78rem;font-weight:600}
.Passed{background:#dcfce7;color:#15803d}.Failed{background:#fee2e2;color:#b91c1c}.Skipped{background:#fef9c3;color:#a16207}
img{width:200px;border:1px solid #cbd5e1;border-radius:6px}pre{white-space:pre-wrap;margin:.3rem 0 0;color:#b91c1c;font-size:.8rem}
</style></head><body>
<header><h1>Reporte de pruebas automatizadas – Gym Hub</h1>
<p>Selenium WebDriver + NUnit (C#) · Ejecutado el
""");
        h.Append(E(_inicio.ToString("dd/MM/yyyy HH:mm", CultureInfo.GetCultureInfo("es-DO"))));
        h.Append("</p></header><main><div class=\"resumen\">");
        h.Append($"<div class=\"card\"><b>{lista.Count}</b>Escenarios</div>");
        h.Append($"<div class=\"card\"><b class=\"ok\">{ok}</b>Exitosos</div>");
        h.Append($"<div class=\"card\"><b class=\"fail\">{fallos}</b>Fallidos</div>");
        h.Append($"<div class=\"card\"><b>{otros}</b>Omitidos</div>");
        h.Append($"<div class=\"card\"><b>{(lista.Count == 0 ? 0 : ok * 100 / lista.Count)}%</b>Tasa de éxito</div>");
        h.Append($"<div class=\"card\"><b>{lista.Sum(r => r.Segundos):0.0} s</b>Tiempo total</div></div>");

        foreach (var grupo in lista.GroupBy(r => r.Historia))
        {
            var titulo = Historias.TryGetValue(grupo.Key, out var t) ? t : "";
            h.Append($"<h2>{E(grupo.Key)} – {E(titulo)}</h2><table><tr><th>Tipo</th><th>Escenario</th><th>Resultado</th><th>Tiempo</th><th>Captura</th></tr>");
            foreach (var r in grupo)
            {
                h.Append("<tr><td>").Append(E(r.Tipo)).Append("</td><td><b>").Append(E(r.Nombre)).Append("</b><br>").Append(E(r.Descripcion));
                if (!string.IsNullOrWhiteSpace(r.Mensaje)) h.Append("<pre>").Append(E(r.Mensaje)).Append("</pre>");
                h.Append("</td><td><span class=\"badge ").Append(r.Estado).Append("\">").Append(r.Estado == "Passed" ? "Exitoso" : r.Estado == "Failed" ? "Fallido" : "Omitido").Append("</span></td><td>");
                h.Append(r.Segundos.ToString("0.00", CultureInfo.InvariantCulture)).Append(" s</td><td>");
                if (r.Captura != "") h.Append($"<a href=\"capturas/{E(r.Captura)}\" target=\"_blank\"><img src=\"{FuenteDeImagen(r.Captura)}\" alt=\"Captura de {E(r.Nombre)}\"></a>");
                h.Append("</td></tr>");
            }
            h.Append("</table>");
        }
        h.Append("</main></body></html>");

        Directory.CreateDirectory(RepoPaths.Reportes);
        File.WriteAllText(Path.Combine(RepoPaths.Reportes, "reporte.html"), h.ToString(), new UTF8Encoding(false));
        TestContext.Progress.WriteLine($"Reporte: {Path.Combine(RepoPaths.Reportes, "reporte.html")}");
    }
}
