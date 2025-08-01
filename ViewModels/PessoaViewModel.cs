using Benner.CadastroApp.Models;
using Benner.CadastroApp.Services;
using Benner.CadastroApp.Utils;
using Benner.CadastroApp.ViewModels;
using Benner.CadastroApp.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Benner.CadastroApp.ViewModels
{
    public class PessoaViewModel : BaseViewModel
    {
        private readonly DataContext _context;
        public ObservableCollection<Pessoa> Pessoas { get; set; }
        public ObservableCollection<Pessoa> PessoasFiltradas { get; set; }
        public ObservableCollection<Pedido> PedidosDaPessoa { get; private set; }
        public Pedido PedidoSelecionado { get; set; }
        private bool _mostrarSomentePagos;
        public bool MostrarSomentePagos
        {
            get => _mostrarSomentePagos;
            set
            {
                if (_mostrarSomentePagos == value) return;
                _mostrarSomentePagos = value;

                if (value)
                {
                    MostrarSomenteEnviados = false;
                    MostrarSomentePendentes = false;
                }

                OnPropertyChanged(nameof(MostrarSomentePagos));
                CarregarPedidosDaPessoa();
            }
        }

        private bool _mostrarSomenteEnviados;
        public bool MostrarSomenteEnviados
        {
            get => _mostrarSomenteEnviados;
            set
            {
                if (_mostrarSomenteEnviados == value) return;
                _mostrarSomenteEnviados = value;

                if (value)
                {
                    MostrarSomentePagos = false;
                    MostrarSomentePendentes = false;
                }

                OnPropertyChanged(nameof(MostrarSomenteEnviados));
                CarregarPedidosDaPessoa();
            }
        }

        private bool _mostrarSomentePendentes;
        public bool MostrarSomentePendentes
        {
            get => _mostrarSomentePendentes;
            set
            {
                if (_mostrarSomentePendentes == value) return;
                _mostrarSomentePendentes = value;

                if (value)
                {
                    MostrarSomentePagos = false;
                    MostrarSomenteEnviados = false;
                }

                OnPropertyChanged(nameof(MostrarSomentePendentes));
                CarregarPedidosDaPessoa();
            }
        }
        public ObservableCollection<string> OpcoesFiltro { get; set; } =
            new ObservableCollection<string> { "Nome", "CPF" };
        public string FiltroSelecionado { get; set; } = "Nome";
        public string ValorFiltro { get; set; }
        private Pessoa _pessoaSelecionada;
        public Pessoa PessoaSelecionada
        {
            get => _pessoaSelecionada;
            set
            {
                _pessoaSelecionada = value;
                OnPropertyChanged(nameof(PessoaSelecionada));
                CarregarPedidosDaPessoa();
            }
        }
        public ICommand FiltrarCommand { get; }
        public ICommand IncluirCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand ExcluirCommand { get; }
        public ICommand SalvarCommand { get; }
        public ICommand IncluirPedidoCommand { get; }
        public ICommand MarcarComoPagoCommand { get; }
        public ICommand MarcarComoEnviadoCommand { get; }
        public ICommand MarcarComoRecebidoCommand { get; }

        public PessoaViewModel()
        {
            _context = new DataContext(new JsonStorageService());

            Pessoas = new ObservableCollection<Pessoa>(_context.Pessoas);
            PessoasFiltradas = new ObservableCollection<Pessoa>(Pessoas);

            FiltrarCommand = new RelayCommand(_ => Filtrar());
            IncluirCommand = new RelayCommand(_ => Incluir());
            ExcluirCommand = new RelayCommand(_ => Excluir(), _ => PessoaSelecionada != null);
            EditarCommand = new RelayCommand(_ => Editar(), _ => PessoaSelecionada != null);
            SalvarCommand = new RelayCommand(_ => Salvar());
            IncluirPedidoCommand = new RelayCommand(_ => IncluirPedido(), _ => PessoaSelecionada != null);
            MarcarComoPagoCommand = new RelayCommand(_ => AlterarStatusPedido(StatusPedido.Pago), _ => PedidoSelecionado != null);
            MarcarComoEnviadoCommand = new RelayCommand(_ => AlterarStatusPedido(StatusPedido.Enviado), _ => PedidoSelecionado != null);
            MarcarComoRecebidoCommand = new RelayCommand(_ => AlterarStatusPedido(StatusPedido.Recebido), _ => PedidoSelecionado != null);
        }

        private void Filtrar()
        {
            var query = Pessoas.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(ValorFiltro))
            {
                if (FiltroSelecionado == "Nome")
                    query = query.Where(p => p.Nome?.Contains(ValorFiltro.ToUpperInvariant()) == true);
                else if (FiltroSelecionado == "CPF")
                    query = query.Where(p => p.CPF?.Contains(ValorFiltro) == true);
            }

            PessoasFiltradas.Clear();
            foreach (var pessoa in query)
                PessoasFiltradas.Add(pessoa);
        }

        private void Incluir()
        {
            var nova = new Pessoa
            {
                Id = Pessoas.Any() ? Pessoas.Max(p => p.Id) + 1 : 1,
                Nome = string.Empty,
                CPF = string.Empty,
                Endereco = string.Empty
            };

            Pessoas.Add(nova);
            PessoasFiltradas.Add(nova);
            PessoaSelecionada = nova;
        }
        private void Editar()
        {
            // Pede no teste, porém estamos editando diretamente pela grid.
        }
        private void Excluir()
        {
            if (PessoaSelecionada == null)
                return;

            var possuiPedidos = _context.Pedidos.Any(p => p.PessoaId == PessoaSelecionada.Id);
            if (possuiPedidos)
            {
                MessageBox.Show(
                    $"A pessoa \"{PessoaSelecionada.ExibicaoFormatada}\" possui pedidos vinculados e não pode ser excluída.",
                    "Exclusão não permitida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Deseja realmente excluir \"{PessoaSelecionada.ExibicaoFormatada}\"?",
                "Confirmar exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacao != MessageBoxResult.Yes)
                return;

            _context.Pessoas.Remove(PessoaSelecionada);
            Pessoas.Remove(PessoaSelecionada);
            PessoasFiltradas.Remove(PessoaSelecionada);

            PessoaSelecionada = null;

            _context.SaveChanges();
        }

        private void Salvar()
        {
            foreach (var pessoa in Pessoas)
            {
                pessoa.Padronizar();

                var erros = PessoaValidator.Validar(pessoa);
                if (erros.Any())
                {
                    var mensagem = $"Pessoa ID {pessoa.Id}:\n" + string.Join("\n", erros);
                    MessageBox.Show(mensagem, "Erro de Validação", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            _context.Pessoas = Pessoas.ToList();
            _context.SaveChanges();
            MessageBox.Show("Pessoas salvas com sucesso.", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            Filtrar();
        }

        private void IncluirPedido()
        {
            if (PessoaSelecionada == null)
                return;

            var pedidoView = new PedidoView(PessoaSelecionada); 
            pedidoView.ShowDialog();
            _context.Recarregar();
            CarregarPedidosDaPessoa();
        }
        private void CarregarPedidosDaPessoa()
        {
            if (PessoaSelecionada == null)
                return;

            if (PedidosDaPessoa == null)
                PedidosDaPessoa = new ObservableCollection<Pedido>();
            else
                PedidosDaPessoa.Clear();

            var pedidos = _context.Pedidos
                .Where(p => p.PessoaId == PessoaSelecionada.Id)
                .ToList();

            if (MostrarSomentePagos)
                pedidos = pedidos.Where(p => p.Status == StatusPedido.Pago).ToList();
            else if (MostrarSomenteEnviados)
                pedidos = pedidos.Where(p => p.Status == StatusPedido.Enviado).ToList();
            else if (MostrarSomentePendentes)
                pedidos = pedidos.Where(p => p.Status == StatusPedido.Pendente).ToList();

            foreach (var pedido in pedidos)
                PedidosDaPessoa.Add(pedido);
            OnPropertyChanged(nameof(PedidosDaPessoa));
        }

        private void AlterarStatusPedido(StatusPedido novoStatus)
        {
            if (PedidoSelecionado == null)
                return;

            PedidoSelecionado.Status = novoStatus;
            _context.SaveChanges();
            CarregarPedidosDaPessoa();
        }
    }
}
