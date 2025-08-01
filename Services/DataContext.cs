using System.Collections.Generic;
using Benner.CadastroApp.Models;

namespace Benner.CadastroApp.Services
{
    public class DataContext
    {
        private readonly IStorageService _storage;
        public List<Pessoa> Pessoas { get; set; }
        public List<Produto> Produtos { get; set; }
        public List<Pedido> Pedidos { get; set; }
        public DataContext(IStorageService storage)
        {
            _storage = storage;

            this.Recarregar();
        }
        public void Recarregar()
        {
            Pessoas = _storage.Load<Pessoa>("pessoas.json");
            Produtos = _storage.Load<Produto>("produtos.json");
            Pedidos = _storage.Load<Pedido>("pedidos.json");
        }

        public void SaveChanges()
        {
            _storage.Save("pessoas.json", Pessoas);
            _storage.Save("produtos.json", Produtos);
            _storage.Save("pedidos.json", Pedidos);
        }
    }
}
