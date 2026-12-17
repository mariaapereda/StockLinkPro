using System.Globalization;
using StockLinkPro.Models;
using StockLinkPro.Services;

namespace StockLinkPro;

public partial class MainPage : ContentPage
{
	private readonly DatabaseService _dbService;

	public MainPage()
	{
		InitializeComponent();
		_dbService = new DatabaseService();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		ActualizarTextoUmbral();
		await CargarProductosAsync();
	}

	private void ActualizarTextoUmbral()
	{
		int umbral = Preferences.Get("UmbralStockMinimo", 5);
		LblUmbralInfo.Text = $"Umbral minimo actual: {umbral} unidades";
	}

	private async Task CargarProductosAsync()
	{
		List<Producto> productos = await _dbService.ObtenerProductosAsync();
		ListaProductos.ItemsSource = productos;
	}

	private async void OnAgregarProductoClicked(object sender, EventArgs e)
	{
		string nombre = EntryNombre.Text?.Trim() ?? string.Empty;
		string precioTexto = EntryPrecio.Text?.Trim().Replace(',', '.') ?? string.Empty;
		string stockTexto = EntryStock.Text?.Trim() ?? string.Empty;

		if (string.IsNullOrEmpty(nombre))
		{
			await DisplayAlert("Aviso", "Introduce el nombre del producto.", "Aceptar");
			return;
		}

		if (!double.TryParse(precioTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out double precio) || precio < 0)
		{
			await DisplayAlert("Aviso", "Introduce un precio valido.", "Aceptar");
			return;
		}

		if (!int.TryParse(stockTexto, out int stock) || stock < 0)
		{
			await DisplayAlert("Aviso", "Introduce un stock valido.", "Aceptar");
			return;
		}

		Producto nuevoProducto = new Producto
		{
			Nombre = nombre,
			Precio = precio,
			Stock = stock
		};

		await _dbService.GuardarProductoAsync(nuevoProducto);

		EntryNombre.Text = string.Empty;
		EntryPrecio.Text = string.Empty;
		EntryStock.Text = string.Empty;

		await CargarProductosAsync();
	}

	private async void OnComprobarStockClicked(object sender, EventArgs e)
	{
		int umbral = Preferences.Get("UmbralStockMinimo", 5);
		List<Producto> productos = await _dbService.ObtenerProductosAsync();

		if (productos.Count == 0)
		{
			await DisplayAlert("Inventario", "No hay productos en la base de datos.", "Aceptar");
			return;
		}

		List<string> alertas = new List<string>();

		foreach (Producto producto in productos)
		{
			if (producto.Stock == 0)
			{
				producto.EstadoImagen = "sello_agotado.png";
				producto.ColorTarjeta = Color.FromArgb("#F7D9D4");
				producto.ColorBorde = new SolidColorBrush(Color.FromArgb("#9E2A22"));
				alertas.Add($"- {producto.Nombre}: AGOTADO (0 unidades)");
			}
			else if (producto.Stock < umbral)
			{
				producto.EstadoImagen = "sello_alerta.png";
				producto.ColorTarjeta = Color.FromArgb("#FCEBD2");
				producto.ColorBorde = new SolidColorBrush(Color.FromArgb("#B85C20"));
				alertas.Add($"- {producto.Nombre}: CRITICO ({producto.Stock} unidades)");
			}
			else
			{
				producto.EstadoImagen = "sello_ok.png";
				producto.ColorTarjeta = Color.FromArgb("#FAF3E0");
				producto.ColorBorde = new SolidColorBrush(Color.FromArgb("#3A664A"));
			}
		}

		ListaProductos.ItemsSource = null;
		ListaProductos.ItemsSource = productos;

		if (alertas.Count > 0)
		{
			string mensaje = $"Productos por debajo del umbral ({umbral}):\n\n" + string.Join("\n", alertas);
			await DisplayAlert("Alerta de Stock", mensaje, "Entendido");
		}
		else
		{
			await DisplayAlert("Stock Correcto", $"Todos los productos tienen al menos {umbral} unidades.", "Aceptar");
		}
	}

	private async void OnEliminarProductoClicked(object sender, EventArgs e)
	{
		if (sender is Button boton && boton.CommandParameter is Producto producto)
		{
			await _dbService.EliminarProductoAsync(producto);
			await CargarProductosAsync();
		}
	}

	private async void OnIrAjustesClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new SettingsPage());
	}
}
