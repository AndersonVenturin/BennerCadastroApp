using System.Windows;

namespace Benner.CadastroApp.Views
{
    public partial class HomeView : Window
    {
        public HomeView()
        {
            InitializeComponent();
        }

        private void AbrirPessoas_Click(object sender, RoutedEventArgs e)
        {
            var janela = new PessoaView();
            janela.ShowDialog();
        }

        private void AbrirProdutos_Click(object sender, RoutedEventArgs e)
        {
            var janela = new ProdutoView();
            janela.ShowDialog();
        }

        private void AbrirPedidos_Click(object sender, RoutedEventArgs e)
        {
            var janela = new PedidoView();
            janela.ShowDialog();
        }
    }
}
