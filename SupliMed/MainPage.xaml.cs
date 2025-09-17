using SupliMed.Views;

namespace SupliMed
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnAvancarClicked(object sender, EventArgs e)
        {
            // Abre a página CriarPerfil na pilha de navegação
            Application.Current.MainPage = new NavigationPage(new CriarPerfil());
        }
    }

}
