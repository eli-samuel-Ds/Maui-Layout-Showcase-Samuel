namespace Practica3_Layouts_Eli_Samuel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCalculadoraClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CaculadoraPage());
        }

        private async void OnFormularioClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new FormularioPage());
        }
        private async void OnDashboardClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DashboardPage());
        }
        private async void OnGaleriaClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new GaleriaPage());
        }
    }
}
