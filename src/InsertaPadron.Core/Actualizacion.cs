using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace InsertaPadron.Core;

/// <summary>Consulta los releases de GitHub. Una estable solo ve estables; un rc también ve rc más nuevos.</summary>
public static class Actualizacion
{
    const string Api = "https://api.github.com/repos/ESCORIAL-SAIC/InsertaPadron/releases?per_page=20";

    public sealed record Release([property: JsonPropertyName("tag_name")] string Tag,
        [property: JsonPropertyName("html_url")] string Url,
        [property: JsonPropertyName("prerelease")] bool Prerelease,
        [property: JsonPropertyName("draft")] bool Draft);

    /// <summary>Release más nuevo que la versión actual, o null (también si no hay red: no es crítico).</summary>
    public static async Task<Release?> BuscarAsync(string actual, CancellationToken ct = default)
    {
        if (Parse(actual) is null) return null; // builds locales (1.0.0-dev)
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd($"InsertaPadron/{actual}");
            var releases = await http.GetFromJsonAsync<Release[]>(Api, ct) ?? [];
            return Elegir(actual, releases);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            return null;
        }
    }

    internal static Release? Elegir(string actual, IEnumerable<Release> releases)
    {
        var yo = Parse(actual);
        if (yo is null) return null;
        bool soyRc = yo.Value.rc < int.MaxValue;
        return releases
            .Where(r => !r.Draft && (soyRc || !r.Prerelease) && Parse(r.Tag) is { } v && v.CompareTo(yo.Value) > 0)
            .MaxBy(r => Parse(r.Tag)!.Value);
    }

    /// <summary>"1.2.3" o "1.2.3-rc.N"; una estable es mayor que sus rc. Otra cosa (p. ej. "-dev") = null.</summary>
    internal static (int, int, int, int rc)? Parse(string v)
    {
        var partes = v.Split('-', 2);
        var n = partes[0].Split('.');
        if (n.Length != 3 || !int.TryParse(n[0], out var a) || !int.TryParse(n[1], out var b) || !int.TryParse(n[2], out var c)) return null;
        if (partes.Length == 1) return (a, b, c, int.MaxValue);
        return partes[1].StartsWith("rc.") && int.TryParse(partes[1][3..], out var rc) ? (a, b, c, rc) : null;
    }
}
