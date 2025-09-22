using SQLite;

namespace ProveedoresApp.Models;

[Table("Proveedores")]
public class Proveedor
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string Nombre { get; set; }

    [MaxLength(100)]
    public string Empresa { get; set; }

    [MaxLength(100)]
    public string Telefono { get; set; }

    [MaxLength(100)]
    public string Email { get; set; }

    [MaxLength(200)]
    public string Direccion { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
