using Benner.CadastroApp.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Benner.CadastroApp.Views
{
    public partial class ProdutoView : Window
    {
        public ProdutoView()
        {
            InitializeComponent();
            DataContext = new ProdutoViewModel();
        }
        private void ExibirHint_Click(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is ProdutoViewModel vm)
            {
                vm.ExibirHintValorCommand.Execute(null);
            }
        }
    }
}
