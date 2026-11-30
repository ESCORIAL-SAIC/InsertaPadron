using InsertaPadron.Core;

const string Uso = """
    Uso:
      insertapadron-cli cargar <padron> <archivo> [--trimestre 1-4] [--anio AAAA]
      insertapadron-cli validar <padron> <archivo>
      insertapadron-cli ultimas
      insertapadron-cli padrones
      insertapadron-cli --version

    Conexión: variable ESCORIAL_CONNECTION o conexion.local.txt junto al ejecutable.
    """;

try
{
    switch (args)
    {
        case ["--version" or "-v"]:
            Console.WriteLine(AppInfo.Version);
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
            if (p.UsaTrimestre && Opcion(resto, "--trimestre") is null)
                throw new ArgumentException($"{p.Nombre} necesita --trimestre 1-4");
            Console.Error.WriteLine($"Cargando {p.Nombre} (vigencia {p.LeerVigencia(archivo)}) en {p.Tabla}...");
            var n = await Base.CargarAsync(p, archivo, opciones, new Progress<int>(i => Console.Error.Write($"\r{i} registros")));
            Console.Error.WriteLine();
            Console.WriteLine($"Listo: {n} registros");
            return 0;
        }
        default:
            Console.Error.WriteLine(Uso);
            return 2;
    }
}
catch (Exception e) when (e is ArgumentException or FormatException or IOException or InvalidOperationException or Npgsql.NpgsqlException)
{
    Console.Error.WriteLine($"Error: {Base.MensajeError(e)}");
    return 1;
}

static Padron Validar(string id, string archivo)
{
    var p = Padrones.Buscar(id) ?? throw new ArgumentException($"Padrón desconocido '{id}'. Ver: insertapadron-cli padrones");
    if (!File.Exists(archivo)) throw new FileNotFoundException($"No existe {archivo}");
    return p.EsValido(archivo) ? p : throw new FormatException($"El archivo no es un padrón {p.Nombre}");
}

static int? Opcion(string[] a, string nombre)
{
    var i = Array.IndexOf(a, nombre);
    if (i < 0) return null;
    return i + 1 < a.Length && int.TryParse(a[i + 1], out var v) ? v : throw new ArgumentException($"{nombre} necesita un número");
}
