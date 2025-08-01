using System.Windows;
using Benner.CadastroApp.Models;
using Benner.CadastroApp.ViewModels;

namespace Benner.CadastroApp.Views
{
    public partial class PedidoView : Window
    {
        public PedidoView() 
        {
            InitializeComponent();
            DataContext = new PedidoViewModel();
        }

        public PedidoView(Pessoa pessoa) 
        {
            InitializeComponent();
            DataContext = new PedidoViewModel(pessoa);
        }

    }
}