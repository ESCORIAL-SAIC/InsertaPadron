using InsertaPadron.Core;
using Npgsql;

namespace InsertaPadron.Core.Tests;

// Contra un Postgres descartable (INSERTAPADRON_TEST_PG). Las tablas imitan el esquema web: tipos aproximados.
public class BaseTests
{
    static readonly string? Pg = Environment.GetEnvironmentVariable("INSERTAPADRON_TEST_PG");

    static async Task Sql(string sql)
    {
        await using var con = new NpgsqlConnection(Pg);
        await con.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, con);
        await cmd.ExecuteNonQueryAsync();
    }

    static async Task<object?> Valor(string sql)
    {
        await using var con = new NpgsqlConnection(Pg);
        await con.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, con);
        return await cmd.ExecuteScalarAsync();
    }

    static string Archivo(params string[] lineas)
    {
        var f = Path.GetTempFileName();
        File.WriteAllLines(f, lineas);
        return f;
    }

    const string Campo7 = "0000000000000000000000001";

    [Fact]
    public async Task Carga_por_posicion_de_columnas_y_ultimas_cargas()
    {
        Assert.SkipWhen(Pg is null, "Sin INSERTAPADRON_TEST_PG");
        await Sql("""
            CREATE SCHEMA IF NOT EXISTS web;
            DROP TABLE IF EXISTS web.iibb_santafe_padron;
            CREATE TABLE web.iibb_santafe_padron (cuit varchar(11), fecha_desde date, fecha_hasta date, tipo varchar(5),
                alicuota_percepcion numeric(6,3), alicuota_retencion numeric(6,3), cargado timestamp DEFAULT now());
            """);
        var f = Archivo("A;B;C;D;E;F;G;H;I", "x;01122026;31122026;20123456789;RI;y;z;1,5;0,75", "x;01122026;31122026;30123456789;CM;y;z;2;1");

        var n = await Base.CargarAsync(Padrones.Buscar("santafe")!, f, conexion: Pg);

        Assert.Equal(2, n);
        Assert.Equal(2.25m, await Valor("SELECT sum(alicuota_retencion + alicuota_percepcion) FROM web.iibb_santafe_padron WHERE cuit = '20123456789'"));
        Assert.Equal("2026-12-31", await Valor("SELECT max(fecha_hasta)::text FROM web.iibb_santafe_padron"));
    }

    [Fact]
    public async Task Ultimas_cargas_lee_todas_las_tablas()
    {
        Assert.SkipWhen(Pg is null, "Sin INSERTAPADRON_TEST_PG");
        var tablas = string.Join("\n", Padrones.Todos.Select(p =>
            $"CREATE TABLE IF NOT EXISTS {p.Tabla} ({p.ColumnaUltima} text);"));
        await Sql($"CREATE SCHEMA IF NOT EXISTS web;\n{tablas}");

        await Sql("""
            DROP TABLE IF EXISTS web.iibb_caba_padron; CREATE TABLE web.iibb_caba_padron (fecha_desde date);
            INSERT INTO web.iibb_caba_padron VALUES ('2026-12-01'), ('2026-11-01');
            DROP TABLE IF EXISTS web.iibb_formosa_padron; CREATE TABLE web.iibb_formosa_padron (fecha_desde date);
            """);

        var r = (await Base.UltimasCargasAsync(Pg)).ToDictionary(x => x.Padron.Id, x => x.Ultima);

        Assert.Equal(Padrones.Todos.Count, r.Count);
        Assert.Equal("01/12/2026", r["caba"]);
        Assert.Equal("(vacía)", r["formosa"]);
    }

    [Fact]
    public async Task Error_a_mitad_de_archivo_no_deja_nada_insertado()
    {
        Assert.SkipWhen(Pg is null, "Sin INSERTAPADRON_TEST_PG");
        await Sql("""
            CREATE SCHEMA IF NOT EXISTS web;
            DROP TABLE IF EXISTS web.iibb_formosa_padron;
            CREATE TABLE web.iibb_formosa_padron (cuit varchar(11), fecha_desde date, riesgo varchar(20), alicuota_percepcion numeric, alicuota_retencion numeric);
            """);
        var ok = "20123456789|EMPRESA|202612|x|MEDIO|1.00|2.50|a|b|c|d|e|f|g|h";
        var f = Archivo([.. Enumerable.Repeat(ok, 3000), "20123456789|EMPRESA|202612|x|MEDIO|1.00|no-es-numero|a|b|c|d|e|f|g|h"]);

        await Assert.ThrowsAnyAsync<PostgresException>(() => Base.CargarAsync(Padrones.Buscar("formosa")!, f, conexion: Pg));

        Assert.Equal(0L, await Valor("SELECT count(*) FROM web.iibb_formosa_padron"));
    }

    [Fact]
    public async Task Sircip_ignora_duplicados_y_usa_columnas_con_nombre()
    {
        Assert.SkipWhen(Pg is null, "Sin INSERTAPADRON_TEST_PG");
        await Sql("""
            CREATE SCHEMA IF NOT EXISTS web;
            DROP TABLE IF EXISTS web.iibb_sircip_padron;
            CREATE TABLE web.iibb_sircip_padron (id serial, periodo char(6), cuit char(11), jurisdiccion_sede int, crc int,
                letra_alicuota char(1), alicuota numeric(5,2), campo7 char(25), PRIMARY KEY (periodo, cuit));
            """);
        var linea = $"202701,20123456789,PEREZ, JUAN,924,12345,C,{Campo7}";
        var f = Archivo("periodo,cuit,razon_social,jurisdiccion_sede,crc,letra,campo7", linea, linea);

        await Base.CargarAsync(Padrones.Buscar("sircip")!, f, conexion: Pg);
        await Base.CargarAsync(Padrones.Buscar("sircip")!, f, conexion: Pg);

        Assert.Equal(1L, await Valor("SELECT count(*) FROM web.iibb_sircip_padron"));
        Assert.Equal(0.05m, await Valor("SELECT alicuota FROM web.iibb_sircip_padron"));
    }

    [Fact]
    public async Task Periodo_ya_cargado_no_duplica_salvo_reemplazar()
    {
        Assert.SkipWhen(Pg is null, "Sin INSERTAPADRON_TEST_PG");
        await Sql("""
            CREATE SCHEMA IF NOT EXISTS web;
            DROP TABLE IF EXISTS web.iibb_salta_padron_riesgo;
            CREATE TABLE web.iibb_salta_padron_riesgo (cuit varchar(11), actividades text, riesgo text, fecha_desde date, fecha_hasta date);
            INSERT INTO web.iibb_salta_padron_riesgo VALUES ('20000000000', 'x', 'BAJO', '2026-01-01', '2026-03-31');
            """);
        var f = Archivo("CUIT\tRAZON SOCIAL\tACTIVIDADES\tRIESGO", "20123456789\tEMPRESA SA\t461010\tALTO", "30123456789\tOTRA SA\t461010\tBAJO");
        var salta = Padrones.Buscar("salta")!;
        var t2 = new Opciones(2, 2026);

        Assert.Equal(2, await Base.CargarAsync(salta, f, t2, conexion: Pg)); // otro trimestre: carga
        var e = await Assert.ThrowsAsync<YaCargadoException>(() => Base.CargarAsync(salta, f, t2, conexion: Pg));
        Assert.Contains("01/04/2026", e.Message);
        Assert.Equal(3L, await Valor("SELECT count(*) FROM web.iibb_salta_padron_riesgo"));

        Assert.Equal(2, await Base.CargarAsync(salta, f, t2, conexion: Pg, reemplazar: true));
        Assert.Equal(3L, await Valor("SELECT count(*) FROM web.iibb_salta_padron_riesgo"));
        Assert.Equal("BAJO", await Valor("SELECT riesgo FROM web.iibb_salta_padron_riesgo WHERE fecha_desde = '2026-01-01'"));
    }
}
