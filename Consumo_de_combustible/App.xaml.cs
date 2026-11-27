using Consumo_de_combustible.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Consumo_de_combustible
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ConsumoPage();
        }
    }
}