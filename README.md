# InsertaPadron

Carga padrones de IIBB en Postgres (esquema `web`): Tucumán 176 y 116, CABA, Buenos Aires
percepción y retención, Salta riesgo, Formosa, Santa Fe y SIRCIP. Corre en Windows, Linux y macOS,
con interfaz gráfica (`InsertaPadron`) y de consola (`insertapadron-cli`).

## Instalar

Bajar de [Releases](../../releases) el zip de la plataforma (`win-x64`, `linux-x64`, `osx-arm64`)
y descomprimir. No hace falta instalar .NET. Los binarios no están firmados: Windows (SmartScreen)
y macOS (Gatekeeper, `xattr -d com.apple.quarantine InsertaPadron`) avisan la primera vez.

## Conexión

Variable de entorno `ESCORIAL_CONNECTION`, o un archivo `conexion.local.txt` junto al ejecutable,
con la cadena de Npgsql:

```
Host=servidor;Database=base;Username=usuario;Password=clave
```

## Uso

GUI: elegir padrón y archivo; valida el formato, muestra vigencia y cantidad, y **Cargar**.

CLI:

```
insertapadron-cli padrones                      # lista de ids
insertapadron-cli validar caba padron.txt
insertapadron-cli cargar caba padron.txt
insertapadron-cli cargar salta riesgo.txt --trimestre 2 [--anio 2026]
insertapadron-cli ultimas                       # última fecha cargada por padrón
insertapadron-cli --version
```

Cada carga va en una sola transacción: si una línea falla no se inserta nada.
SIRCIP ignora registros ya cargados (`ON CONFLICT DO NOTHING`); el resto no.

## Desarrollo

```
dotnet build InsertaPadron.slnx
dotnet test --project tests/InsertaPadron.Core.Tests
```

Los tests de base de datos se saltean salvo que `INSERTAPADRON_TEST_PG` apunte a un Postgres
descartable (borran y crean tablas en `web`). Para agregar un padrón: una entrada en
`src/InsertaPadron.Core/Padrones.cs` y su test en `PadronesTests.cs`.

## Versiones y releases

La versión no está en el código (la de `Directory.Build.props` es solo para builds locales):
sale de los tags. Cada PR a `dev` compila los zips con la versión que va a publicar y, al mergear,
se publica ese mismo artefacto como pre-release `X.Y.Z-rc.N`. La PR `dev` → `main` publica la
estable `X.Y.Z`. Etiqueta de la PR: `bugfix` (default, sube patch), `feature` (minor),
`breaking` (major). Solo se permite merge commit. La versión se ve en el título de la ventana y
con `--version`.
