using System.Windows;
using Benner.CadastroApp.Views;

namespace Benner.CadastroApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = new HomeView();
            mainWindow.Show();
        }
    }
}
