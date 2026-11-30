using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using InsertaPadron.Core;

namespace InsertaPadron.Gui;

public partial class MainWindow : Window
{
    int registros;

    public MainWindow()
    {
        InitializeComponent();
        Title = $"InsertaPadron {AppInfo.Version}";
        VersionTexto.Text = $"Versión {AppInfo.Version}";
        Padron.ItemsSource = Padrones.Todos.Select(p => p.Nombre).ToList();
        Padron.SelectedIndex = 0;
    }

    Padron Actual => Padrones.Todos[Padron.SelectedIndex];

    void PadronCambio(object? s, SelectionChangedEventArgs e)
    {
        TrimestreLabel.IsVisible = Trimestre.IsVisible = Actual.UsaTrimestre;
        Trimestre.SelectedIndex = (DateTime.Today.Month - 1) / 3;
        Revisar();
    }

    async void Elegir(object? s, RoutedEventArgs e)
    {
        var archivos = await StorageProvider.OpenFilePickerAsync(new() { Title = $"Padrón {Actual.Nombre}" });
        if (archivos.FirstOrDefault()?.TryGetLocalPath() is { } ruta)
        {
            Archivo.Text = ruta;
            Revisar();
        }
    }

    /// <summary>Valida el archivo contra el padrón elegido y cuenta registros.</summary>
    async void Revisar()
    {
        Cargar.IsEnabled = false;
        Info.Text = Estado.Text = "";
        Progreso.Value = 0;
        if (string.IsNullOrEmpty(Archivo.Text)) return;
        var (p, ruta) = (Actual, Archivo.Text);
        try
        {
            if (!p.EsValido(ruta)) { Estado.Text = $"PADRÓN SELECCIONADO INCORRECTO: no es un padrón {p.Nombre}"; return; }
            Info.Text = p.LeerVigencia(ruta);
            Estado.Text = "Contando registros...";
            registros = await Task.Run(() => p.Leer(ruta, Opciones()).Count());
            Progreso.Maximum = Math.Max(registros, 1);
            Estado.Text = $"{registros} registros listos para cargar en {p.Tabla}";
            Cargar.IsEnabled = true;
        }
        catch (Exception ex) when (ex is IOException or FormatException or UnauthorizedAccessException)
        {
            Estado.Text = $"Error: {ex.Message}";
        }
    }

    Opciones Opciones() => new(Trimestre.SelectedIndex + 1);

    async void CargarClick(object? s, RoutedEventArgs e)
    {
        var (p, ruta, op) = (Actual, Archivo.Text!, Opciones());
        IsEnabled = false;
        Estado.Text = $"Cargando {p.Nombre}...";
        try
        {
            var n = await Task.Run(() => Base.CargarAsync(p, ruta, op, new Progress<int>(i => Progreso.Value = i)));
            Progreso.Value = Progreso.Maximum;
            Estado.Text = $"Listo: {n} registros cargados en {p.Tabla}";
        }
        catch (Exception ex)
        {
            Estado.Text = $"No se insertó nada. {Base.MensajeError(ex)}";
        }
        finally { IsEnabled = true; }
    }

    async void VerUltimas(object? s, RoutedEventArgs e)
    {
        Ultimas.IsEnabled = false;
        try
        {
            var r = await Task.Run(() => Base.UltimasCargasAsync());
            UltimasTexto.Text = string.Join("\n", r.Select(x => $"{x.Padron.Nombre,-25} {x.Ultima}"));
        }
        catch (Exception ex) { UltimasTexto.Text = $"Error: {Base.MensajeError(ex)}"; }
        finally { Ultimas.IsEnabled = true; }
    }
}
