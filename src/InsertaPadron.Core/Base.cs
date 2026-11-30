using System.Text;
using Npgsql;

namespace InsertaPadron.Core;

public static class Base
{
    public const string VariableConexion = "ESCORIAL_CONNECTION";
    const string ArchivoConexion = "conexion.local.txt";

    /// <summary>Variable de entorno ESCORIAL_CONNECTION o conexion.local.txt junto al ejecutable (formato Npgsql: Host=...;Database=...;Username=...;Password=...).</summary>
    public static string Conexion()
    {
        var env = Environment.GetEnvironmentVariable(VariableConexion);
        if (!string.IsNullOrWhiteSpace(env)) return env.Trim();
        var archivo = Path.Combine(AppContext.BaseDirectory, ArchivoConexion);
        if (File.Exists(archivo) && File.ReadAllText(archivo).Trim() is { Length: > 0 } txt) return txt;
        throw new InvalidOperationException(
            $"Falta la cadena de conexión: definí la variable {VariableConexion} o creá {archivo} " +
            "con una línea tipo Host=servidor;Database=base;Username=usuario;Password=clave");
    }

    /// <summary>
    /// Carga el archivo en una sola transacción: si una línea falla no queda nada insertado.
    /// Usa COPY a una tabla temporal y después INSERT ... SELECT (permite ON CONFLICT).
    /// Si el período ya está cargado tira <see cref="YaCargadoException"/>, salvo con
    /// <paramref name="reemplazar"/> (borra ese período y carga de nuevo, en la misma transacción).
    /// </summary>
    public static async Task<int> CargarAsync(Padron padron, string archivo, Opciones? opciones = null,
        IProgress<int>? progreso = null, string? conexion = null, bool reemplazar = false, CancellationToken ct = default)
    {
        await using var con = new NpgsqlConnection(conexion ?? Conexion());
        await con.OpenAsync(ct);
        await using var tx = await con.BeginTransactionAsync(ct);

        var columnas = padron.Columnas ?? await PrimerasColumnasAsync(con, padron, archivo, ct);
        var lista = string.Join(", ", columnas.Select(Ident));
        await Ejecutar(con, $"CREATE TEMP TABLE carga ON COMMIT DROP AS SELECT {lista} FROM {padron.Tabla} WITH NO DATA", ct);

        int n = 0;
        await using (var copy = await con.BeginTextImportAsync($"COPY carga ({lista}) FROM STDIN", ct))
        {
            foreach (var fila in padron.Leer(archivo, opciones))
            {
                ct.ThrowIfCancellationRequested();
                if (fila.Length != columnas.Length) throw new FormatException($"Se esperaban {columnas.Length} campos y hay {fila.Length}");
                await copy.WriteLineAsync(LineaCopy(fila));
                if (++n % 1000 == 0) progreso?.Report(n);
            }
        }
        // ponytail: el período se detecta por ColumnaUltima (fecha_desde/periodo); si la tabla no la carga, no se chequea.
        if (columnas.Contains(padron.ColumnaUltima))
        {
            var col = Ident(padron.ColumnaUltima);
            var filtro = $"FROM {padron.Tabla} WHERE {col} IN (SELECT DISTINCT {col} FROM carga)";
            if (reemplazar)
                await Ejecutar(con, $"DELETE {filtro}", ct);
            else if (!padron.IgnorarDuplicados)
            {
                await using var cmd = new NpgsqlCommand($"SELECT count(*), string_agg(DISTINCT {col}::text, ', ') {filtro}", con);
                await using var rd = await cmd.ExecuteReaderAsync(ct);
                await rd.ReadAsync(ct);
                if (rd.GetInt64(0) > 0)
                    throw new YaCargadoException(padron, rd.GetInt64(0), string.Join(", ", rd.GetString(1).Split(", ").Select(FormatoFecha)));
            }
        }
        var conflicto = padron.IgnorarDuplicados ? " ON CONFLICT DO NOTHING" : "";
        await Ejecutar(con, $"INSERT INTO {padron.Tabla} ({lista}) SELECT {lista} FROM carga{conflicto}", ct);
        await tx.CommitAsync(ct);
        progreso?.Report(n);
        return n;
    }

    public static async Task<IReadOnlyList<(Padron Padron, string Ultima)>> UltimasCargasAsync(string? conexion = null, CancellationToken ct = default)
    {
        await using var con = new NpgsqlConnection(conexion ?? Conexion());
        await con.OpenAsync(ct);
        var r = new List<(Padron, string)>();
        foreach (var p in Padrones.Todos)
        {
            await using var cmd = new NpgsqlCommand($"SELECT max({Ident(p.ColumnaUltima)})::text FROM {p.Tabla}", con);
            r.Add((p, FormatoFecha(await cmd.ExecuteScalarAsync(ct) as string)));
        }
        return r;
    }

    /// <summary>aaaa-mm-dd → dd/mm/aaaa; periodo aaaamm → mm/aaaa; null → (vacía).</summary>
    internal static string FormatoFecha(string? s) => s switch
    {
        null => "(vacía)",
        { Length: 10 } when s[4] == '-' && s[7] == '-' => $"{s[8..]}/{s[5..7]}/{s[..4]}",
        { Length: 6 } when s.All(char.IsAsciiDigit) => $"{s[4..]}/{s[..4]}",
        _ => s,
    };

    /// <summary>Mensaje en castellano para mostrar al usuario.</summary>
    public static string MensajeError(Exception e) => e switch
    {
        PostgresException { SqlState: "28P01" or "28000" } => "Usuario o contraseña de la base incorrectos.",
        PostgresException { SqlState: "3D000" } => "La base de datos no existe. Revisá Database= en la conexión.",
        PostgresException { SqlState: "42P01" } p => $"Falta una tabla en la base: {p.MessageText}",
        PostgresException { SqlState: "23505" } p => $"Registro duplicado ({p.ConstraintName}).",
        PostgresException p => $"La base rechazó los datos: {p.MessageText}",
        NpgsqlException n when n.InnerException is TimeoutException || n.Message.Contains("Timeout") =>
            "La base no respondió a tiempo. Revisá la red o el servidor.",
        NpgsqlException => "No se pudo conectar a la base. Revisá Host= y Port= en la conexión y que el servidor esté accesible.",
        ArgumentException when e.Message.Contains("onnection string") || e.Message.Contains("keyword") =>
            $"Cadena de conexión inválida: {e.Message}",
        _ => e.Message,
    };

    /// <summary>El VB hacía INSERT ... VALUES sin columnas: equivale a las primeras N de la tabla.</summary>
    static async Task<string[]> PrimerasColumnasAsync(NpgsqlConnection con, Padron padron, string archivo, CancellationToken ct)
    {
        var cant = padron.Leer(archivo).FirstOrDefault()?.Length ?? throw new FormatException("El archivo no tiene registros");
        await using var cmd = new NpgsqlCommand(
            "SELECT attname FROM pg_attribute WHERE attrelid = @t::regclass AND attnum > 0 AND NOT attisdropped ORDER BY attnum LIMIT @n", con);
        cmd.Parameters.AddWithValue("t", padron.Tabla);
        cmd.Parameters.AddWithValue("n", cant);
        var cols = new List<string>();
        await using var rd = await cmd.ExecuteReaderAsync(ct);
        while (await rd.ReadAsync(ct)) cols.Add(rd.GetString(0));
        return cols.Count == cant ? [.. cols] : throw new InvalidOperationException($"{padron.Tabla} tiene {cols.Count} columnas y el padrón trae {cant}");
    }

    static async Task Ejecutar(NpgsqlConnection con, string sql, CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(sql, con);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    static string Ident(string s) => "\"" + s.Replace("\"", "\"\"") + "\"";

    internal static string LineaCopy(string?[] fila)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < fila.Length; i++)
        {
            if (i > 0) sb.Append('\t');
            if (fila[i] is not { } v) { sb.Append(@"\N"); continue; }
            foreach (var ch in v)
                sb.Append(ch switch { '\\' => @"\\", '\t' => @"\t", '\n' => @"\n", '\r' => @"\r", _ => ch.ToString() });
        }
        return sb.ToString();
    }
}

public sealed class YaCargadoException(Padron padron, long registros, string periodos)
    : InvalidOperationException($"{padron.Nombre} {periodos} ya está cargado ({registros} registros). No se insertó nada.")
{
    public string Periodos { get; } = periodos;
}

public static class AppInfo
{
    public static string Version { get; } =
        typeof(AppInfo).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
            .OfType<System.Reflection.AssemblyInformationalVersionAttribute>().FirstOrDefault()?.InformationalVersion ?? "?";
}
