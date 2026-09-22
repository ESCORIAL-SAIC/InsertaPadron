Imports System.IO
Imports System.Xml.Linq

''' <summary>
''' Lee la cadena de conexion fuera del codigo fuente.
''' Orden: variable de entorno ESCORIAL_CONNECTION, luego secrets.local.xml
''' junto al ejecutable. Ver secrets.local.xml.example.
''' </summary>
Friend Module Secrets

    Private Const EnvVarName As String = "ESCORIAL_CONNECTION"
    Private Const FileName As String = "secrets.local.xml"

    Private _cached As String

    Friend ReadOnly Property EscorialConnectionString As String
        Get
            If String.IsNullOrEmpty(_cached) Then _cached = Resolve()
            Return _cached
        End Get
    End Property

    Private Function Resolve() As String
        Dim fromEnv = Environment.GetEnvironmentVariable(EnvVarName)
        If Not String.IsNullOrWhiteSpace(fromEnv) Then Return fromEnv

        For Each dir In {AppDomain.CurrentDomain.BaseDirectory,
                         Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..")),
                         Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."))}
            Dim p = Path.Combine(dir, FileName)
            If File.Exists(p) Then
                Dim value = XDocument.Load(p).Root.Element("EscorialConnectionString")?.Value
                If Not String.IsNullOrWhiteSpace(value) Then Return value.Trim()
            End If
        Next

        Throw New InvalidOperationException(
            "Falta la cadena de conexion. Definir la variable de entorno " & EnvVarName &
            " o el archivo " & FileName & " junto al ejecutable (ver secrets.local.xml.example).")
    End Function

End Module
