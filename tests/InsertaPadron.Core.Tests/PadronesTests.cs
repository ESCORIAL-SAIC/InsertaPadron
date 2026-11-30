using InsertaPadron.Core;

namespace InsertaPadron.Core.Tests;

// Archivos sintéticos: respetan las posiciones fijas que lee cada padrón, sin datos reales.
public class PadronesTests : IDisposable
{
    readonly List<string> temporales = [];

    public void Dispose() { foreach (var f in temporales) File.Delete(f); }

    string Archivo(params string[] lineas)
    {
        var f = Path.GetTempFileName();
        File.WriteAllLines(f, lineas);
        temporales.Add(f);
        return f;
    }

    /// <summary>Línea de largo fijo con textos en posiciones dadas.</summary>
    static string Pos(int largo, params (int pos, string txt)[] campos)
    {
        var c = new string(' ', largo).ToCharArray();
        foreach (var (pos, txt) in campos) txt.CopyTo(0, c, pos, txt.Length);
        return new string(c);
    }

    static Padron P(string id) => Padrones.Buscar(id)!;

    [Fact]
    public void Tucuman176()
    {
        var f = Archivo("titulo", Pos(80, (58, "RG 176/10")), "", "", Pos(40, (0, "Vigencia desde/hasta:"), (21, "01/12/2026")), "", Pos(200, (0, "CUIT")),
            Pos(200, (0, "20123456789"), (13, "N"), (16, "RI"), (20, "20261201"), (30, "20261231"), (191, "1.50")),
            Pos(200, (0, "30123456789"), (13, "S"), (16, "CM"), (20, "20261201"), (30, "20261231"), (191, "-----")));
        Assert.True(P("tuc176").EsValido(f));
        Assert.Equal("01/12/2026", P("tuc176").LeerVigencia(f).Trim());
        Assert.Equal(
            [["20123456789", "N", "RI", "20261201", "20261231", "1.50"], ["30123456789", "S", "CM", "20261201", "20261231", "0"]],
            P("tuc176").Leer(f).ToList());
    }

    [Fact]
    public void Tucuman116_fecha_hasta_es_fin_de_mes_con_bisiestos()
    {
        var f = Archivo("titulo", Pos(40, (23, "RG 116/10")), "", "", "", Pos(40, (24, "202802")),
            Pos(190, (0, "20123456789"), (13, "N"), (16, "-.----"), (24, "202802"), (184, "-----")));
        Assert.True(P("tuc116").EsValido(f));
        Assert.Equal("Febrero 2028", P("tuc116").LeerVigencia(f));
        Assert.Equal(["20123456789", "N", "0", "20280201", "20280229", "0"], P("tuc116").Leer(f).Single());
    }

    // CABA y BsAs no tienen cabecera: la vigencia sale de la línea 4 y la validación de la 5.
    static string LineaCaba(string cuit) => $"01122026;01122026;31122026;{cuit};C;S;N;2,50;1,00;00;00;EMPRESA SA";

    [Fact]
    public void Caba()
    {
        var f = Archivo([.. Enumerable.Repeat(LineaCaba("20123456789"), 5)]);
        Assert.True(P("caba").EsValido(f));
        Assert.Equal("Diciembre 2026", P("caba").LeerVigencia(f));
        Assert.Equal(5, P("caba").Leer(f).Count());
        Assert.Equal(["20123456789", "20261201", "20261231", "C", "2.50", "1.00"], P("caba").Leer(f).Last());
    }

    static string LineaBsAs(char t) => $"{t};01122026;01122026;31122026;20123456789;C;S;N;3,50;12";

    [Fact]
    public void BuenosAires_distingue_percepcion_de_retencion()
    {
        var perc = Archivo([.. Enumerable.Repeat(LineaBsAs('P'), 5)]);
        Assert.True(P("bsas-perc").EsValido(perc));
        Assert.False(P("bsas-ret").EsValido(perc));
        Assert.Equal("Diciembre 2026", P("bsas-perc").LeerVigencia(perc));
        Assert.Equal(["20123456789", "20261201", "20261231", "C", "3.50", "12"], P("bsas-perc").Leer(perc).Last());
    }

    [Fact]
    public void Salta_usa_el_trimestre_elegido()
    {
        var f = Archivo("CUIT\tRAZON SOCIAL\tACTIVIDADES\tRIESGO", "20123456789\tEMPRESA SA\t461010\tALTO");
        Assert.True(P("salta").EsValido(f));
        Assert.Equal(["20123456789", "461010", "ALTO", "2026-04-01", "2026-06-30"], P("salta").Leer(f, new Opciones(2, 2026)).Single());
        Assert.Equal("2026-12-31", P("salta").Leer(f, new Opciones(4, 2026)).Single()[4]);
    }

    [Fact]
    public void Formosa()
    {
        var f = Archivo("20123456789|EMPRESA|202612|x|MEDIO|1.00|2.50|a|b|c|d|e|f|g|h");
        Assert.True(P("formosa").EsValido(f));
        Assert.Equal("202612", P("formosa").LeerVigencia(f));
        Assert.Equal(["20123456789", "20261201", "MEDIO", "2.50", "1.00"], P("formosa").Leer(f).Single());
    }

    [Fact]
    public void SantaFe_saltea_cabecera()
    {
        var f = Archivo("A;B;C;D;E;F;G;H;I", "x;01122026;31122026;20123456789;RI;y;z;1,5;0,75");
        Assert.True(P("santafe").EsValido(f));
        Assert.Equal("2026-12-01 2026-12-31", P("santafe").LeerVigencia(f));
        Assert.Equal(["20123456789", "2026-12-01", "2026-12-31", "RI", "1.5", "0.75"], P("santafe").Leer(f).Single());
    }

    const string Campo7 = "0000000000000000000000001";

    [Fact]
    public void Sircip_razon_social_con_comas_y_letra_a_alicuota()
    {
        var f = Archivo("periodo,cuit,razon_social,jurisdiccion_sede,crc,letra,campo7", $"202701,20123456789,PEREZ, JUAN Y CIA,924,12345,c,{Campo7}");
        Assert.True(P("sircip").EsValido(f));
        Assert.Equal("Enero 2027", P("sircip").LeerVigencia(f));
        Assert.Equal(["202701", "20123456789", "924", "12345", "C", "0.05", Campo7], P("sircip").Leer(f).Single());
    }

    [Fact]
    public void Sircip_linea_invalida_frena_todo_con_su_numero()
    {
        var f = Archivo($"202701,20123456789,X,924,1,A,{Campo7}", "", $"202701,2012345678,X,924,1,A,{Campo7}");
        var e = Assert.Throws<FormatException>(() => P("sircip").Leer(f).ToList());
        Assert.StartsWith("Línea 3 inválida", e.Message);
    }

    [Theory]
    [InlineData("tuc176")]
    [InlineData("tuc116")]
    [InlineData("caba")]
    [InlineData("bsas-perc")]
    [InlineData("bsas-ret")]
    [InlineData("salta")]
    [InlineData("formosa")]
    [InlineData("santafe")]
    [InlineData("sircip")]
    public void Archivo_de_otro_padron_no_es_valido(string id)
    {
        var f = Archivo("cualquier cosa", "que no es un padrón", "", "", "linea 5 corta");
        Assert.False(P(id).EsValido(f));
    }

    [Fact]
    public void Linea_truncada_da_error_con_numero_de_linea()
    {
        var f = Archivo([.. Enumerable.Repeat(LineaCaba("20123456789"), 5), "corta"]);
        var e = Assert.Throws<FormatException>(() => P("caba").Leer(f).ToList());
        Assert.StartsWith("Línea 6 inválida", e.Message);
    }

    [Fact]
    public void LineaCopy_escapa_tabs_barras_y_nulos()
    {
        Assert.Equal("a\\tb\t\\\\\t\\N", Base.LineaCopy(["a\tb", "\\", null]));
    }

    [Theory]
    [InlineData("2026-12-01", "01/12/2026")]
    [InlineData("202701", "01/2027")]
    [InlineData(null, "(vacía)")]
    [InlineData("otra cosa", "otra cosa")]
    public void FormatoFecha_de_ultimas_cargas(string? valor, string esperado) => Assert.Equal(esperado, Base.FormatoFecha(valor));

    [Fact]
    public async Task Sin_servidor_el_error_es_legible()
    {
        var e = await Assert.ThrowsAnyAsync<Exception>(() => Base.UltimasCargasAsync("Host=127.0.0.1;Port=1;Username=x;Password=x;Timeout=2"));
        Assert.StartsWith("No se pudo conectar a la base", Base.MensajeError(e));
    }

    [Fact]
    public void Lee_el_padron_dentro_de_un_zip()
    {
        var txt = Archivo("A;B;C;D;E;F;G;H;I", "x;01122026;31122026;20123456789;RI;y;z;1,5;0,75");
        var zip = Path.ChangeExtension(Path.GetTempFileName(), ".zip");
        temporales.Add(zip);
        using (var z = System.IO.Compression.ZipFile.Open(zip, System.IO.Compression.ZipArchiveMode.Create))
            using (var w = new StreamWriter(z.CreateEntry("padron/santafe.txt").Open())) w.Write(File.ReadAllText(txt));

        Assert.True(P("santafe").EsValido(zip));
        Assert.Equal("20123456789", P("santafe").Leer(zip).Single()[0]);
    }

    [Fact]
    public void Zip_con_varios_archivos_da_error_claro()
    {
        var zip = Path.ChangeExtension(Path.GetTempFileName(), ".zip");
        temporales.Add(zip);
        using (var z = System.IO.Compression.ZipFile.Open(zip, System.IO.Compression.ZipArchiveMode.Create))
            foreach (var n in new[] { "a.txt", "b.txt" })
                using (var w = new StreamWriter(z.CreateEntry(n).Open())) w.WriteLine("x");

        var e = Assert.Throws<FormatException>(() => P("santafe").EsValido(zip));
        Assert.Contains("tiene 2 archivos", e.Message);
    }

    static Actualizacion.Release R(string tag, bool pre = false) => new(tag, $"https://x/{tag}", pre, false);

    [Theory]
    [InlineData("1.1.0", "1.2.0")]        // estable ve solo estables
    [InlineData("1.1.0-rc.1", "1.3.0-rc.2")] // un rc ve también rc nuevos
    [InlineData("1.3.0-rc.2", null)]      // ya es la última
    [InlineData("1.0.0-dev", null)]       // build local: no avisa
    public void Elige_la_actualizacion_que_corresponde(string actual, string? esperada)
    {
        var releases = new[] { R("1.1.0"), R("1.2.0"), R("1.3.0-rc.1", true), R("1.3.0-rc.2", true), R("1.1.0-rc.1", true) };
        Assert.Equal(esperada, Actualizacion.Elegir(actual, releases)?.Tag);
    }

    [Fact]
    public void La_estable_es_mayor_que_sus_rc() => Assert.Equal("1.3.0", Actualizacion.Elegir("1.3.0-rc.5", [R("1.3.0")])?.Tag);
}
