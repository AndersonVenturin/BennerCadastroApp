using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Benner.CadastroApp.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int PessoaId { get; set; }
        public List<ItemPedido> Produtos { get; set; } = new List<ItemPedido>();
        public decimal ValorTotal => Produtos.Sum(p => p.Produto.Valor * p.Quantidade);
        public DateTime DataVenda { get; set; } = DateTime.Now;
        public FormaPagamento FormaPagamento { get; set; }
        public StatusPedido Status { get; set; } = StatusPedido.Pendente;
    }

    public class ItemPedido : INotifyPropertyChanged
    {
        public int Id { get; set; }
        private Produto _produto;
        public Produto Produto
        {
            get => _produto;
            set
            {
                _produto = value;
                OnPropertyChanged(nameof(Produto));
                OnPropertyChanged(nameof(Subtotal));
            }
        }
        private int _quantidade;
        public int Quantidade
        {
            get => _quantidade;
            set
            {
                _quantidade = value;
                OnPropertyChanged(nameof(Quantidade));
                OnPropertyChanged(nameof(Subtotal));
            }
        }
        public decimal Subtotal => Produto?.Valor * Quantidade ?? 0;
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string nome)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
        }
    }

    public enum FormaPagamento { Dinheiro, Cartao, Boleto }
    public enum StatusPedido { Pendente, Pago, Enviado, Recebido }
}
