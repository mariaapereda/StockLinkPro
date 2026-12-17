using SQLite;

namespace StockLinkPro.Models;

public class Producto
{
	[PrimaryKey, AutoIncrement]
	public int Id { get; set; }

	public string Nombre { get; set; } = string.Empty;

	public double Precio { get; set; }

	public int Stock { get; set; }

	[Ignore]
	public string PrecioTexto => $"{Precio:F2} EUR";

	[Ignore]
	public string StockTexto => $"Unidades: {Stock}";

	[Ignore]
	public string EstadoImagen { get; set; } = "sello_ok.png";

	[Ignore]
	public Color ColorTarjeta { get; set; } = Color.FromArgb("#FAF3E0");

	[Ignore]
	public Brush ColorBorde { get; set; } = new SolidColorBrush(Color.FromArgb("#8C6D46"));
}
