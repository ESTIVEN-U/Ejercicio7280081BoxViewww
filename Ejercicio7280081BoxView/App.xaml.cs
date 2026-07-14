using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio7280081BoxView
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new PaginaUno());
        }

      
    }
}