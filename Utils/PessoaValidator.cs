using System.Collections.Generic;
using Benner.CadastroApp.Models;

namespace Benner.CadastroApp.Utils
{
    public static class PessoaValidator
    {
        public static List<string> Validar(Pessoa pessoa)
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(pessoa.Nome))
                erros.Add("Nome é obrigatório.");

            if (pessoa.Nome?.Length > 100)
                erros.Add("Nome excede o limite de 100 caracteres.");

            if (pessoa.Endereco?.Length > 200)
                erros.Add("Nome excede o limite de 200 caracteres.");

            if (string.IsNullOrWhiteSpace(pessoa.CPF))
                erros.Add("CPF é obrigatório.");
            else if (!CpfValidator.IsValid(pessoa.CPF))
                erros.Add("CPF inválido.");

            return erros;
        }
    }
}
