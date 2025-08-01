using Benner.CadastroApp.Models;
using Benner.CadastroApp.Services;
using CadastroApp.Utils;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Benner.CadastroApp.ViewModels
{
    public class PedidoViewModel : BaseViewModel
    {
        private readonly DataContext _context;
        public ObservableCollection<Pessoa> Pessoas { get; private set; }
        public ObservableCollection<Produto> Produtos { get; private set; }
        public ObservableCollection<ItemPedido> ItensPedido { get; private set; } = new ObservableCollection<ItemPedido>();
        public ObservableCollection<string> FormasPagamento { get; private set; }

        private Pessoa _pessoaSelecionada;
        public Pessoa PessoaSelecionada
        {
            get => _pessoaSelecionada;
            set { _pessoaSelecionada = value; OnPropertyChanged(nameof(PessoaSelecionada)); }
        }

        private Produto _produtoSelecionado;
        public Produto ProdutoSelecionado
        {
            get => _produtoSelecionado;
            set { _produtoSelecionado = value; OnPropertyChanged(nameof(ProdutoSelecionado)); }
        }

        private string _quantidade;
        public string Quantidade
        {
            get => _quantidade;
            set { _quantidade = value; OnPropertyChanged(nameof(Quantidade)); }
        }

        private string _formaPagamentoSelecionada;
        public string FormaPagamentoSelecionada
        {
            get => _formaPagamentoSelecionada;
            set { _formaPagamentoSelecionada = value; OnPropertyChanged(nameof(FormaPagamentoSelecionada)); }
        }
        public decimal ValorTotal => ItensPedido.Sum(i => i.Subtotal);
        private ItemPedido _itemSelecionado;

        public ItemPedido ItemSelecionado
        {
            get => _itemSelecionado;
            set
            {
                _itemSelecionado = value;
                OnPropertyChanged(nameof(ItemSelecionado));
            }
        }

        public ICommand AdicionarProdutoCommand { get; private set; }
        public ICommand FinalizarPedidoCommand { get; private set; }
        public ICommand RemoverItemCommand { get; private set; }

        public PedidoViewModel()
        {
            _context = new DataContext(new JsonStorageService());
            Inicializar();
        }

        public PedidoViewModel(Pessoa pessoa)
        {
            PessoaSelecionada = pessoa;
            _context = new DataContext(new JsonStorageService());

            Inicializar();
        }
        private void Inicializar()
        {
            Pessoas = new ObservableCollection<Pessoa>(_context.Pessoas);
            PessoaSelecionada = Pessoas.FirstOrDefault(p => p.Id == PessoaSelecionada?.Id);
            Produtos = new ObservableCollection<Produto>(_context.Produtos);
            ItensPedido = new ObservableCollection<ItemPedido>();
            FormasPagamento = new ObservableCollection<string>(new[] { "Dinheiro", "Cartao", "Boleto" });
            FormaPagamentoSelecionada = "Dinheiro";

            AdicionarProdutoCommand = new RelayCommand(_ => AdicionarProduto());
            FinalizarPedidoCommand = new RelayCommand(_ => FinalizarPedido());
            RemoverItemCommand = new RelayCommand(_ => RemoverItem(), _ => ItemSelecionado != null);
        }

        private void AdicionarProduto()
        {
            if (ProdutoSelecionado == null)
                return;

            if (!int.TryParse(Quantidade, out var qtd) || qtd <= 0)
            {
                MessageBox.Show("Informe uma quantidade válida.",
                "Quantidade inválida",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
                return;
            }

            var existente = ItensPedido.FirstOrDefault(p => p.Produto.Id == ProdutoSelecionado.Id);
            if (existente != null)
            {
                existente.Quantidade += qtd;
            }
            else
            {
                ItensPedido.Add(new ItemPedido
                {
                    Id = ItensPedido.Any() ? ItensPedido.Max(i => i.Id) + 1 : 1,
                    Produto = ProdutoSelecionado,
                    Quantidade = qtd
                });
            }

            Quantidade = string.Empty;
            ProdutoSelecionado = null;
            OnPropertyChanged(nameof(ValorTotal));
        }
        private void RemoverItem()
        {
            if (ItemSelecionado == null)
                return;

            var resultado = MessageBox.Show(
                $"Deseja realmente remover o item \"{ItemSelecionado.Produto?.ExibicaoFormatada}\" do pedido?",
                "Confirmar remoção",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                ItensPedido.Remove(ItemSelecionado);
                OnPropertyChanged(nameof(ValorTotal));
            }
        }
        private void FinalizarPedido()
        {
            var pessoa = PessoaSelecionada;

            var erros = PedidoValidator.Validar(this);

            if (erros.Any())
            {
                var mensagem = string.Join("\n• ", erros.Prepend("Corrija os seguintes erros:"));
                MessageBox.Show(mensagem, "Erros de validação", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var pedido = new Pedido
            {
                Id = _context.Pedidos.Any() ? _context.Pedidos.Max(p => p.Id) + 1 : 1,
                PessoaId = pessoa.Id,
                Produtos = ItensPedido.Select(i => new ItemPedido
                {
                    Produto = i.Produto,
                    Quantidade = i.Quantidade
                }).ToList(),
                FormaPagamento = (FormaPagamento)Enum.Parse(typeof(FormaPagamento), FormaPagamentoSelecionada),
                Status = StatusPedido.Pendente,
                DataVenda = DateTime.Now
            };

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            PessoaSelecionada = null;
            FormaPagamentoSelecionada = null;
            ItensPedido.Clear();
            OnPropertyChanged(nameof(ValorTotal));
        }
    }
}
