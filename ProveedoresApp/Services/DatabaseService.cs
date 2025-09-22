using SQLite;
using ProveedoresApp.Models;
using System.Collections.ObjectModel;

namespace ProveedoresApp.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection _database;
    private bool _initialized = false;
    private SemaphoreSlim _initializationLock = new SemaphoreSlim(1, 1);

    public DatabaseService()
    {
        
    }

    private async Task InitializeDatabaseAsync()
    {
       
        await _initializationLock.WaitAsync();
        try
        {
            if (_initialized)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "proveedores.db3");
            _database = new SQLiteAsyncConnection(databasePath);
            await _database.CreateTableAsync<Proveedor>();
            _initialized = true;
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    public async Task<List<Proveedor>> ObtenerProveedoresAsync()
    {
        await InitializeDatabaseAsync();
        return await _database.Table<Proveedor>().OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<int> GuardarProveedorAsync(Proveedor proveedor)
    {
        await InitializeDatabaseAsync();

        if (proveedor.Id == 0)
            return await _database.InsertAsync(proveedor);
        else
            return await _database.UpdateAsync(proveedor);
    }

    public async Task<int> EliminarProveedorAsync(Proveedor proveedor)
    {
        await InitializeDatabaseAsync();
        return await _database.DeleteAsync(proveedor);
    }

    public async Task<Proveedor> ObtenerProveedorPorIdAsync(int id)
    {
        await InitializeDatabaseAsync();
        return await _database.Table<Proveedor>().Where(p => p.Id == id).FirstOrDefaultAsync();
    }
}