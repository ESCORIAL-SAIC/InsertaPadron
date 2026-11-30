using System.Globalization;

namespace InsertaPadron.Core;

/// <summary>Opciones que no salen del archivo. Hoy solo las usa Salta (trimestre de vigencia).</summary>
public sealed record Opciones(int Trimestre = 1, int Anio = 0);

/// <param name="Columnas">Columnas destino; null = las primeras N de la tabla, como el INSERT ... VALUES original.</param>
/// <param name="Fila">Línea no vacía y su ordinal (0 = primera no vacía). Devuelve null para saltearla.</param>
public sealed record Padron(
    string Id,
    string Nombre,
    string Tabla,
    Func<IReadOnlyList<string>, bool> Valida,
    Func<IReadOnlyList<string>, string> Vigencia,
    Func<string, int, Opciones, string?[]?> Fila,
    string[]? Columnas = null,
    string ColumnaUltima = "fecha_desde",
    bool IgnorarDuplicados = false,
    bool UsaTrimestre = false)
{
    public const int LineasCabecera = 10;

    public bool EsValido(string archivo) => Valida(Cabecera(archivo));
    public string LeerVigencia(string archivo) => Vigencia(Cabecera(archivo));

    /// <summary>Filas a insertar. Tira FormatException con el número de línea si una no se puede leer.</summary>
    public IEnumerable<string?[]> Leer(string archivo, Opciones? opciones = null)
    {
        opciones ??= new Opciones();
        int nroLinea = 0, ordinal = 0;
        foreach (var linea in Archivos.Lineas(archivo))
        {
            nroLinea++;
            if (string.IsNullOrWhiteSpace(linea)) continue;
            string?[]? fila;
            try { fila = Fila(linea, ordinal++, opciones); }
            catch (Exception e) when (e is FormatException or ArgumentException or IndexOutOfRangeException)
            {
                throw new FormatException($"Línea {nroLinea} inválida ({e.Message}): {linea}", e);
            }
            if (fila is not null) yield return fila;
        }
    }

    static IReadOnlyList<string> Cabecera(string archivo) => Archivos.Lineas(archivo).Take(LineasCabecera).ToList();
}

/// <summary>Lee un .txt/.csv, o un .zip con un solo archivo adentro (ARBA y AGIP publican comprimido).</summary>
public static class Archivos
{
    public static IEnumerable<string> Lineas(string archivo)
    {
        if (!archivo.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var l in File.ReadLines(archivo)) yield return l;
            yield break;
        }
        using var zip = System.IO.Compression.ZipFile.OpenRead(archivo);
        var entradas = zip.Entries.Where(e => e.Length > 0 && !e.FullName.EndsWith('/')).ToList();
        if (entradas.Count != 1)
            throw new FormatException($"El zip tiene {entradas.Count} archivos; tiene que tener uno solo (descomprimilo y elegí el padrón).");
        using var lector = new StreamReader(entradas[0].Open());
        while (lector.ReadLine() is { } l) yield return l;
    }
}

public static class Padrones
{
    public static readonly IReadOnlyList<Padron> Todos =
    [
        new("tuc176", "Tucumán 176", "web.iibb_tucuman_padron",
            c => L(c, 1) is { Length: > 67 } s && s.Substring(58, 9) == "RG 176/10",
            c => L(c, 4) is { Length: > 31 } s ? s[21..] : "",
            (s, _, _) => s.Length > 194 && !s.StartsWith("CUIT")
                ? [s[..11], s.Substring(13, 1), s.Substring(16, 2), s.Substring(20, 8), s.Substring(30, 8), Cero(s.Substring(191, 6), "-----")]
                : null),

        new("tuc116", "Tucumán 116", "web.iibb_tucuman_coef",
            c => L(c, 1) is { Length: >= 32 } s && s.Substring(23, 9) == "RG 116/10",
            c => L(c, 5) is { Length: > 29 } s ? MesAnio(s.Substring(28, 2), s.Substring(24, 4)) : "",
            (s, _, _) =>
            {
                if (s.Length <= 188 || s.StartsWith("CUIT")) return null;
                var aaaamm = s.Substring(24, 6);
                var dias = DateTime.DaysInMonth(int.Parse(aaaamm[..4]), int.Parse(aaaamm[4..]));
                return [s[..11], s.Substring(13, 1), Cero(s.Substring(16, 6), "-.----"), aaaamm + "01", aaaamm + dias, Cero(s.Substring(184, 5), "-----")];
            }),

        new("caba", "CABA", "web.iibb_caba_padron",
            c => L(c, 4) is { Length: > 26 } s && s[8] == ';' && s[17] == ';' && s[26] == ';',
            c => L(c, 3) is { Length: > 16 } s ? MesAnio(s.Substring(11, 2), s.Substring(13, 4)) : "",
            (s, _, _) => [s.Substring(27, 11), Ddmmaaaa(s, 9), Ddmmaaaa(s, 18), s.Substring(39, 1), Num(s.Substring(45, 4)), Num(s.Substring(50, 4))]),

        BsAs("bsas-perc", "Buenos Aires percepción", "web.iibb_bsas_padron_percepcion", 'P'),
        BsAs("bsas-ret", "Buenos Aires retención", "web.iibb_bsas_padron_retencion", 'R'),

        new("salta", "Salta riesgo", "web.iibb_salta_padron_riesgo",
            c => L(c, 0) is { Length: > 23 } s && s.StartsWith("CUIT"),
            _ => "",
            (s, _, o) =>
            {
                if (s.Length <= 15 || s.StartsWith("CUIT")) return null;
                var p = s.Split('\t');
                var (desde, hasta) = Trimestre(o);
                return [p[0], p[2], p[3], desde, hasta];
            },
            UsaTrimestre: true),

        new("formosa", "Formosa", "web.iibb_formosa_padron",
            c => L(c, 0).Split('|').Length == 15,
            c => L(c, 0) is { Length: > 20 } s ? s.Split('|')[2] : "",
            (s, _, _) =>
            {
                var p = s.Split('|');
                return [p[0], p[2] + "01", p[4], p[6], p[5]];
            }),

        new("santafe", "Santa Fe", "web.iibb_santafe_padron",
            c => L(c, 0).Split(';').Length >= 9,
            c => L(c, 1).Split(';') is { Length: >= 3 } p ? $"{Iso(p[1])} {Iso(p[2])}" : "",
            (s, n, _) =>
            {
                if (n == 0) return null;
                var p = s.Split(';');
                return [p[3].Trim(), Iso(p[1]), Iso(p[2]), p[4].Trim(), p[7].Trim().Replace(',', '.'), p[8].Trim().Replace(',', '.')];
            }),

        new("sircip", "SIRCIP", "web.iibb_sircip_padron",
            c => c.Take(2).Any(l => Sircip.Campos(l) is not null),
            c => c.Take(2).Select(Sircip.Campos).FirstOrDefault(x => x is not null) is { } x ? MesAnio(x[0][4..], x[0][..4]) : "",
            (s, n, _) => Sircip.Campos(s) ?? (n == 0 ? null : throw new FormatException("registro SIRCIP inválido")),
            Columnas: ["periodo", "cuit", "jurisdiccion_sede", "crc", "letra_alicuota", "alicuota", "campo7"],
            ColumnaUltima: "periodo",
            IgnorarDuplicados: true),
    ];

    public static Padron? Buscar(string id) => Todos.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    static Padron BsAs(string id, string nombre, string tabla, char tipo) => new(id, nombre, tabla,
        c => L(c, 4) is { Length: > 23 } s && s[0] == tipo && s[1] == ';' && s[10] == ';',
        c => L(c, 3) is { Length: > 17 } s ? MesAnio(s.Substring(13, 2), s.Substring(15, 4)) : "",
        (s, _, _) => [s.Substring(29, 11), Ddmmaaaa(s, 11), Ddmmaaaa(s, 20), s.Substring(41, 1), Num(s.Substring(47, 4)), Num(s.Substring(52, 2))]);

    static readonly string[] Meses = ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"];

    static string L(IReadOnlyList<string> c, int i) => i < c.Count ? c[i] : "";
    static string Cero(string s, string vacio) => s.Trim() == vacio ? "0" : s.Trim();
    static string MesAnio(string mm, string aaaa) => int.TryParse(mm, out var m) && m is >= 1 and <= 12 ? $"{Meses[m - 1]} {aaaa}" : "";
    /// <summary>ddmmaaaa en la posición i → aaaammdd.</summary>
    static string Ddmmaaaa(string s, int i) => s.Substring(i + 4, 4) + s.Substring(i + 2, 2) + s.Substring(i, 2);
    /// <summary>ddmmaaaa → aaaa-mm-dd.</summary>
    static string Iso(string d) { d = d.Trim(); return $"{d.Substring(4, 4)}-{d.Substring(2, 2)}-{d[..2]}"; }
    static string Num(string s) => decimal.Parse(s.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

    static (string, string) Trimestre(Opciones o)
    {
        if (o.Trimestre is < 1 or > 4) throw new ArgumentOutOfRangeException(nameof(o), "El trimestre va de 1 a 4");
        var desde = new DateOnly(o.Anio > 0 ? o.Anio : DateTime.Today.Year, (o.Trimestre - 1) * 3 + 1, 1);
        return (desde.ToString("yyyy-MM-dd"), desde.AddMonths(3).AddDays(-1).ToString("yyyy-MM-dd"));
    }
}

public static class Sircip
{
    // Tabla oficial SIRCIP (FAQ Comarb Evento 290): letra -> alícuota %
    const string Letras = "ABCDEFGHIJKLMNOPQRSTUVWX";
    static readonly string[] Alicuotas = ["0.00", "0.01", "0.05", "0.10", "0.20", "0.30", "0.40", "0.50", "0.60", "0.70", "0.80", "1.00", "1.20", "1.40", "1.50", "1.60", "1.80", "2.00", "2.50", "3.00", "3.50", "4.00", "4.50", "5.00"];

    /// <summary>
    /// {periodo, cuit, jurisdiccion_sede, crc, letra, alicuota, campo7} o null si no es un registro válido.
    /// Se parsea desde los extremos porque la razón social puede traer comas.
    /// </summary>
    public static string[]? Campos(string s)
    {
        var c = s.Trim().Split(',').Select(x => x.Trim()).ToArray();
        if (c.Length < 7) return null;
        int n = c.Length;
        string periodo = c[0], cuit = c[1], jur = c[n - 4], crc = c[n - 3], letra = c[n - 2].ToUpperInvariant(), campo7 = c[n - 1];
        if (!Digitos(periodo, 6, 6) || !Digitos(cuit, 11, 11) || !Digitos(jur, 1, 10)
            || !Digitos(crc, 1, 5) || !Digitos(campo7, 25, 25)) return null;
        var i = letra.Length == 1 ? Letras.IndexOf(letra[0]) : -1;
        return i < 0 ? null : [periodo, cuit, jur, crc, letra, Alicuotas[i], campo7];
    }

    static bool Digitos(string s, int min, int max) => s.Length >= min && s.Length <= max && s.All(char.IsAsciiDigit);
}
