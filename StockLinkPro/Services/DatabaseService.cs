using SQLite;
using StockLinkPro.Models;

namespace StockLinkPro.Services;

public class DatabaseService
{
	private SQLiteAsyncConnection? _database;

	private async Task Init()
	{
		if (_database != null)
		{
			return;
		}

		string dbPath = Path.Combine(FileSystem.AppDataDirectory, "stocklink.db3");
		_database = new SQLiteAsyncConnection(dbPath);
		await _database.CreateTableAsync<Producto>();
	}

	public async Task<List<Producto>> ObtenerProductosAsync()
	{
		await Init();
		return await _database!.Table<Producto>().ToListAsync();
	}

	public async Task<int> GuardarProductoAsync(Producto producto)
	{
		await Init();
		return await _database!.InsertAsync(producto);
	}

	public async Task<int> EliminarProductoAsync(Producto producto)
	{
		await Init();
		return await _database!.DeleteAsync(producto);
	}
}
