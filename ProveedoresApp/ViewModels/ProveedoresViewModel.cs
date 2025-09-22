using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProveedoresApp.Models;
using ProveedoresApp.Services;
using System.Collections.ObjectModel;

namespace ProveedoresApp.ViewModels;

public partial class ProveedoresViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    public ProveedoresViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
        CargarProveedoresCommand.ExecuteAsync(null);
    }

    [ObservableProperty]
    private ObservableCollection<Proveedor> proveedores = new();

    [ObservableProperty]
    private Proveedor proveedorSeleccionado;

    [ObservableProperty]
    private string nombre;

    [ObservableProperty]
    private string empresa;

    [ObservableProperty]
    private string telefono;

    [ObservableProperty]
    private string email;

    [ObservableProperty]
    private string direccion;

    [ObservableProperty]
    private bool activo = true;

    [ObservableProperty]
    private bool esNuevo = true;

    [ObservableProperty]
    private string mensaje;

    [RelayCommand]
    private async Task CargarProveedores()
    {
        try
        {
            var listaProveedores = await _databaseService.ObtenerProveedoresAsync();
            Proveedores.Clear();
            foreach (var proveedor in listaProveedores)
            {
                Proveedores.Add(proveedor);
            }
        }
        catch (Exception ex)
        {
            Mensaje = $"Error al cargar proveedores: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task GuardarProveedor()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                Mensaje = "El nombre es obligatorio";
                return;
            }

            var proveedor = new Proveedor
            {
                Nombre = Nombre,
                Empresa = Empresa,
                Telefono = Telefono,
                Email = Email,
                Direccion = Direccion,
                Activo = Activo
            };

            if (!EsNuevo && ProveedorSeleccionado != null)
            {
                proveedor.Id = ProveedorSeleccionado.Id;
                proveedor.FechaRegistro = ProveedorSeleccionado.FechaRegistro;
            }

            await _databaseService.GuardarProveedorAsync(proveedor);
            await CargarProveedores();
            LimpiarFormulario();
            Mensaje = EsNuevo ? "Proveedor agregado correctamente" : "Proveedor actualizado correctamente";
        }
        catch (Exception ex)
        {
            Mensaje = $"Error al guardar proveedor: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task EliminarProveedor()
    {
        if (ProveedorSeleccionado == null)
        {
            Mensaje = "Seleccione un proveedor para eliminar";
            return;
        }

        bool confirmar = await Shell.Current.DisplayAlert("Confirmar",
            $"¿Está seguro de eliminar a {ProveedorSeleccionado.Nombre}?", "Sí", "No");

        if (confirmar)
        {
            try
            {
                await _databaseService.EliminarProveedorAsync(ProveedorSeleccionado);
                await CargarProveedores();
                LimpiarFormulario();
                Mensaje = "Proveedor eliminado correctamente";
            }
            catch (Exception ex)
            {
                Mensaje = $"Error al eliminar proveedor: {ex.Message}";
            }
        }
    }

    [RelayCommand]
    private void SeleccionarProveedor(Proveedor proveedor)
    {
        if (proveedor != null)
        {
            ProveedorSeleccionado = proveedor;
            Nombre = proveedor.Nombre;
            Empresa = proveedor.Empresa;
            Telefono = proveedor.Telefono;
            Email = proveedor.Email;
            Direccion = proveedor.Direccion;
            Activo = proveedor.Activo;
            EsNuevo = false;
            Mensaje = string.Empty;
        }
    }

    [RelayCommand]
    private void LimpiarFormulario()
    {
        ProveedorSeleccionado = null;
        Nombre = string.Empty;
        Empresa = string.Empty;
        Telefono = string.Empty;
        Email = string.Empty;
        Direccion = string.Empty;
        Activo = true;
        EsNuevo = true;
        Mensaje = string.Empty;
    }
}