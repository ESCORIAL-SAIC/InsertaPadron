using InsertaPadron.Core;

const string Uso = """
    Uso:
      inspa cargar <padron> <archivo> [--reemplazar] [--trimestre 1-4] [--anio AAAA]
      inspa validar <padron> <archivo>
      inspa ultimas
      inspa padrones
      inspa --version

    <archivo> puede ser .txt/.csv o un .zip con el padrón adentro.
    --reemplazar  si el período ya está cargado, lo borra y lo carga de nuevo.
    Conexión: variable ESCORIAL_CONNECTION o conexion.local.txt junto al ejecutable.
    """;

try
{
    switch (args)
    {
        case ["--version" or "-v"]:
            Console.WriteLine(AppInfo.Version);
            if (await Actualizacion.BuscarAsync(AppInfo.Version) is { } nueva)
                Console.Error.WriteLine($"Hay una versión nueva: {nueva.Tag} -> {nueva.Url}");
            return 0;
        case ["padrones"]:
            foreach (var p in Padrones.Todos) Console.WriteLine($"{p.Id,-10} {p.Nombre}");
            return 0;
        case ["ultimas"]:
            foreach (var (p, ultima) in await Base.UltimasCargasAsync()) Console.WriteLine($"{p.Nombre,-25} {ultima}");
            return 0;
        case ["validar", var id, var archivo]:
        {
            var p = Validar(id, archivo);
            Console.WriteLine($"{p.Nombre}: válido, vigencia {p.LeerVigencia(archivo)}, {p.Leer(archivo).Count()} registros");
            return 0;
        }
        case ["cargar", var id, var archivo, .. var resto]:
        {
            var p = Validar(id, archivo);
            var opciones = new Opciones(Opcion(resto, "--trimestre") ?? 1, Opcion(resto, "--anio") ?? 0);
            var reemplazar = resto.Contains("--reemplazar");
            if (resto.FirstOrDefault(a => a.StartsWith("--") && a is not ("--reemplazar" or "--trimestre" or "--anio")) is { } malo)
                throw new ArgumentException($"Opción desconocida {malo}");
            if (p.UsaTrimestre && Opcion(resto, "--trimestre") is null)
                throw new ArgumentException($"{p.Nombre} necesita --trimestre 1-4");
            Console.Error.WriteLine($"Cargando {p.Nombre} (vigencia {p.LeerVigencia(archivo)}) en {p.Tabla}...");
            var n = await Base.CargarAsync(p, archivo, opciones, new Progress<int>(i => Console.Error.Write($"\r{i} registros")), reemplazar: reemplazar);
            Console.Error.WriteLine();
            Console.WriteLine($"Listo: {n} registros");
            return 0;
        }
        default:
            Console.Error.WriteLine(Uso);
            return 2;
    }
}
catch (YaCargadoException e)
{
    Console.Error.WriteLine($"\nError: {e.Message} Para reemplazarlo: agregá --reemplazar");
    return 3;
}
catch (Exception e) when (e is ArgumentException or FormatException or IOException or InvalidOperationException or Npgsql.NpgsqlException)
{
    Console.Error.WriteLine($"Error: {Base.MensajeError(e)}");
    return 1;
}

static Padron Validar(string id, string archivo)
{
    var p = Padrones.Buscar(id) ?? throw new ArgumentException($"Padrón desconocido '{id}'. Ver: inspa padrones");
    if (!File.Exists(archivo)) throw new FileNotFoundException($"No existe {archivo}");
    return p.EsValido(archivo) ? p : throw new FormatException($"El archivo no es un padrón {p.Nombre}");
}

static int? Opcion(string[] a, string nombre)
{
    var i = Array.IndexOf(a, nombre);
    if (i < 0) return null;
    return i + 1 < a.Length && int.TryParse(a[i + 1], out var v) ? v : throw new ArgumentException($"{nombre} necesita un número");
}
