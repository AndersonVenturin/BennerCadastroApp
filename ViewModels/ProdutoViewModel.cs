using Benner.CadastroApp.Models;
using Benner.CadastroApp.Services;
using Benner.CadastroApp.Utils;
using CadastroApp.Utils;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Benner.CadastroApp.ViewModels
{
    public class ProdutoViewModel : BaseViewModel
    {
        private readonly DataContext _context;

        public ObservableCollection<Produto> Produtos { get; set; }
        public ObservableCollection<Produto> ProdutosFiltrados { get; set; }
        public ObservableCollection<string> OpcoesFiltro { get; } =
            new ObservableCollection<string> { "Nome", "Código", "Valor" };

        public string FiltroSelecionado { get; set; } = "Nome";
        private string _valorFiltro;
        public string ValorFiltro
        {
            get => _valorFiltro;
            set
            {
                _valorFiltro = value;
                OnPropertyChanged(nameof(ValorFiltro));
            }
        }
        private Produto _produtoSelecionado;
        public Produto ProdutoSelecionado
        {
            get => _produtoSelecionado;
            set { _produtoSelecionado = value; 
                OnPropertyChanged(nameof(ProdutoSelecionado)); }
        }

        public ICommand FiltrarCommand { get; }
        public ICommand IncluirCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand ExcluirCommand { get; }
        public ICommand SalvarCommand { get; }
        public ICommand ExibirHintValorCommand { get; }

        public ProdutoViewModel()
        {
            _context = new DataContext(new JsonStorageService());

            Produtos = new ObservableCollection<Produto>(_context.Produtos);
            ProdutosFiltrados = new ObservableCollection<Produto>(Produtos);

            FiltrarCommand = new RelayCommand(_ => Filtrar());
            IncluirCommand = new RelayCommand(_ => Incluir());
            EditarCommand = new RelayCommand(_ => Editar(), _ => ProdutoSelecionado != null);
            ExcluirCommand = new RelayCommand(_ => Excluir(), _ => ProdutoSelecionado != null);
            SalvarCommand = new RelayCommand(_ => Salvar());
            ExibirHintValorCommand = new RelayCommand(_ => ExibirHintValor());
        }

        private void Filtrar()
        {
            var query = Produtos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(ValorFiltro))
            {
                if (FiltroSelecionado == "Nome")
                {
                    query = query.Where(p => p.Nome != null &&
                        p.Nome.Contains(ValorFiltro.ToUpperInvariant()));
                }
                else if (FiltroSelecionado == "Valor")
                {
                    var valor = ValorFiltro.Trim();

                    if (valor.Contains("-"))
                    {
                        var partes = valor.Split('-');
                        if (partes.Length == 2 &&
                            decimal.TryParse(partes[0].Trim(), out var min) &&
                            decimal.TryParse(partes[1].Trim(), out var max))
                        {
                            query = query.Where(p => p.Valor >= min && p.Valor <= max);
                        }
                    }
                    else if (valor.StartsWith(">") && decimal.TryParse(valor.Substring(1).Trim(), out var minPreco))
                    {
                        query = query.Where(p => p.Valor > minPreco);
                    }
                    else if (valor.StartsWith("<") && decimal.TryParse(valor.Substring(1).Trim(), out var maxPreco))
                    {
                        query = query.Where(p => p.Valor < maxPreco);
                    }
                    else if (decimal.TryParse(valor.Trim(), out var precoExato))
                    {
                        query = query.Where(p => p.Valor == precoExato);
                    }
                }
                else if (FiltroSelecionado == "Código")
                {
                    query = query.Where(p => p.Codigo != null &&
                        p.Codigo.Contains(ValorFiltro.ToUpperInvariant()));
                }
            }

            ProdutosFiltrados.Clear();
            foreach (var p in query)
                ProdutosFiltrados.Add(p);
        }
        private void Incluir()
        {
            var novo = new Produto
            {
                Id = Produtos.Any() ? Produtos.Max(p => p.Id) + 1 : 1,
                Nome = string.Empty,
                Codigo = string.Empty,
                Valor = 0m
            };

            Produtos.Add(novo);
            ProdutosFiltrados.Add(novo);
            ProdutoSelecionado = novo;
        }

        private void Editar()
        {
            // Pede no teste, porém estamos editando diretamente pela grid.
        }

        private void Excluir()
        {
            if (ProdutoSelecionado == null)
                return;

            var usadoEmPedido = _context.Pedidos
                .SelectMany(p => p.Produtos)
                .Any(i => i.Produto.Id == ProdutoSelecionado.Id);

            if (usadoEmPedido)
            {
                MessageBox.Show(
                    $"O produto \"{ProdutoSelecionado.ExibicaoFormatada}\" está vinculado a pedidos e não pode ser excluído.",
                    "Exclusão não permitida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir \"{ProdutoSelecionado.ExibicaoFormatada}\"?",
                "Confirmar exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacao != MessageBoxResult.Yes)
                return;

            _context.Produtos.Remove(ProdutoSelecionado);
            Produtos.Remove(ProdutoSelecionado);
            ProdutosFiltrados.Remove(ProdutoSelecionado);

            ProdutoSelecionado = null;

            _context.SaveChanges();
        }

        private void Salvar()
        {
            if (ProdutoSelecionado == null)
                return;

            var erros = ProdutoValidator.Validar(ProdutoSelecionado);
            if (erros.Any())
            {
                var mensagem = string.Join("\n• ", erros.Prepend("Corrija os seguintes erros:"));
                MessageBox.Show(mensagem, "Erros de validação", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            ProdutoSelecionado.Padronizar();

            if (!_context.Produtos.Any(p => p.Id == ProdutoSelecionado.Id))
                _context.Produtos.Add(ProdutoSelecionado);

            _context.SaveChanges();
            MessageBox.Show("Produtos salvos com sucesso.", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            Filtrar();
        }
        private void ExibirHintValor()
        {
            MessageBox.Show("Você pode usar:\n\n• >100 (maior que)\n• <50 (menor que)\n• 100-200 (entre valores)\n• 150 (valor exato)",
                "Exemplos de filtro por valor",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
