namespace StockLinkPro;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
		int umbralGuardado = Preferences.Get("UmbralStockMinimo", 5);
		EntryUmbral.Text = umbralGuardado.ToString();
	}

	private async void OnGuardarUmbralClicked(object sender, EventArgs e)
	{
		string texto = EntryUmbral.Text?.Trim() ?? string.Empty;

		if (!int.TryParse(texto, out int nuevoUmbral) || nuevoUmbral < 1)
		{
			await DisplayAlert("Aviso", "Introduce un numero entero mayor o igual a 1.", "Aceptar");
			return;
		}

		Preferences.Set("UmbralStockMinimo", nuevoUmbral);
		await DisplayAlert("Guardado", $"Umbral minimo actualizado a {nuevoUmbral} unidades.", "Aceptar");
		await Navigation.PopAsync();
	}

	private async void OnVolverClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}
