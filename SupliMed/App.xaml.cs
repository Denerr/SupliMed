using SupliMed.Views;

namespace SupliMed
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new LoadingPage());
            //MainPage = new LoadingPage();
        }
    }
}
