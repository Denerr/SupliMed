using SupliMed.Views;

namespace SupliMed
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new LoadingPage();
        }
    }
}
