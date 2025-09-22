using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;

namespace ProveedoresApp;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private Proveedor _proveedorSeleccionado;
    private ObservableCollection<Proveedor> _proveedores;

    public MainPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
        _proveedores = new ObservableCollection<Proveedor>();
        ProveedoresCollectionView.ItemsSource = _proveedores;

        GuardarButton.Clicked += OnGuardarButtonClicked;
        LimpiarButton.Clicked += OnLimpiarButtonClicked;
        EliminarButton.Clicked += OnEliminarButtonClicked;
        ProveedoresCollectionView.SelectionChanged += OnProveedorSelected;

      
        CargarProveedores();
    }

    private async void CargarProveedores()
    {
        try
        {
            var proveedores = await _databaseService.ObtenerProveedoresAsync();
            _proveedores.Clear();
            foreach (var proveedor in proveedores)
            {
                _proveedores.Add(proveedor);
            }
        }
        catch (Exception ex)
        {
            MensajeLabel.Text = $"Error al cargar proveedores: {ex.Message}";
            MensajeLabel.TextColor = Colors.Red;
        }
    }

    private async void OnGuardarButtonClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text))
            {
                MensajeLabel.Text = "El nombre es obligatorio";
                MensajeLabel.TextColor = Colors.Red;
                return;
            }

            var proveedor = new Proveedor
            {
                Nombre = NombreEntry.Text,
                Empresa = EmpresaEntry.Text,
                Telefono = TelefonoEntry.Text,
                Email = EmailEntry.Text,
                Direccion = DireccionEntry.Text,
                Activo = ActivoCheckBox.IsChecked
            };

            if (_proveedorSeleccionado != null)
            {
                proveedor.Id = _proveedorSeleccionado.Id;
                proveedor.FechaRegistro = _proveedorSeleccionado.FechaRegistro;
            }

            await _databaseService.GuardarProveedorAsync(proveedor);
            CargarProveedores();
            LimpiarFormulario();

            MensajeLabel.Text = _proveedorSeleccionado == null ?
                "Proveedor agregado correctamente" : "Proveedor actualizado correctamente";
            MensajeLabel.TextColor = Colors.Green;
        }
        catch (Exception ex)
        {
            MensajeLabel.Text = $"Error al guardar proveedor: {ex.Message}";
            MensajeLabel.TextColor = Colors.Red;
        }
    }

    private void OnLimpiarButtonClicked(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private async void OnEliminarButtonClicked(object sender, EventArgs e)
    {
        if (_proveedorSeleccionado == null)
        {
            MensajeLabel.Text = "Seleccione un proveedor para eliminar";
            MensajeLabel.TextColor = Colors.Red;
            return;
        }

        bool confirmar = await DisplayAlert("Confirmar",
            $"¿Está seguro de eliminar a {_proveedorSeleccionado.Nombre}?", "Sí", "No");

        if (confirmar)
        {
            try
            {
                await _databaseService.EliminarProveedorAsync(_proveedorSeleccionado);
                CargarProveedores();
                LimpiarFormulario();
                MensajeLabel.Text = "Proveedor eliminado correctamente";
                MensajeLabel.TextColor = Colors.Green;
            }
            catch (Exception ex)
            {
                MensajeLabel.Text = $"Error al eliminar proveedor: {ex.Message}";
                MensajeLabel.TextColor = Colors.Red;
            }
        }
    }

    private void OnProveedorSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Proveedor proveedor)
        {
            _proveedorSeleccionado = proveedor;
            NombreEntry.Text = proveedor.Nombre;
            EmpresaEntry.Text = proveedor.Empresa;
            TelefonoEntry.Text = proveedor.Telefono;
            EmailEntry.Text = proveedor.Email;
            DireccionEntry.Text = proveedor.Direccion;
            ActivoCheckBox.IsChecked = proveedor.Activo;
            MensajeLabel.Text = string.Empty;
        }
    }

    private void LimpiarFormulario()
    {
        _proveedorSeleccionado = null;
        NombreEntry.Text = string.Empty;
        EmpresaEntry.Text = string.Empty;
        TelefonoEntry.Text = string.Empty;
        EmailEntry.Text = string.Empty;
        DireccionEntry.Text = string.Empty;
        ActivoCheckBox.IsChecked = true;
        ProveedoresCollectionView.SelectedItem = null;
        MensajeLabel.Text = string.Empty;
    }
}