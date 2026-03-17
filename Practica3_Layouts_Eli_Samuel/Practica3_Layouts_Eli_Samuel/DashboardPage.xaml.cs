namespace Practica3_Layouts_Eli_Samuel;

public partial class DashboardPage : ContentPage
{
	public DashboardPage()
	{
		InitializeComponent();
	}

    private async void OnActualizarClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Actualizado", "Los datos han sido actualizados", "OK");
    }
}