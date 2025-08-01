using Benner.CadastroApp.Models;
using System.Collections.Generic;

namespace CadastroApp.Utils
{
    public static class ProdutoValidator
    {
        public static List<string> Validar(Produto produto)
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(produto.Nome))
                erros.Add("O nome do produto é obrigatório.");

            if (string.IsNullOrWhiteSpace(produto.Codigo))
                erros.Add("O código do produto é obrigatório.");

            if (produto.Valor <= 0)
                erros.Add("O preço do produto deve ser maior que zero.");

            return erros;
        }
    }
}
