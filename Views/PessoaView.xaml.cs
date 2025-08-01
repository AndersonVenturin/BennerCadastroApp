using System.Windows;
using Benner.CadastroApp.ViewModels;

namespace Benner.CadastroApp.Views
{
    public partial class PessoaView : Window
    {
        public PessoaView()
        {
            InitializeComponent();
            DataContext = new PessoaViewModel();
        }
    }
}
