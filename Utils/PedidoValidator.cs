using Benner.CadastroApp.ViewModels;
using System.Collections.Generic;

namespace CadastroApp.Utils
{
    public static class PedidoValidator
    {
        public static List<string> Validar(PedidoViewModel vm)
        {
            var erros = new List<string>();

            if (vm.PessoaSelecionada == null)
                erros.Add("Selecione uma pessoa para o pedido.");

            if (vm.ItensPedido == null || vm.ItensPedido.Count == 0)
                erros.Add("Adicione pelo menos um item ao pedido.");

            if (string.IsNullOrWhiteSpace(vm.FormaPagamentoSelecionada))
                erros.Add("Selecione uma forma de pagamento.");
            else if (!vm.FormasPagamento.Contains(vm.FormaPagamentoSelecionada))
                erros.Add("Forma de pagamento inválida.");

            return erros;
        }
    }
}
