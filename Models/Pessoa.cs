namespace Benner.CadastroApp.Models
{
    public class Pessoa
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Endereco { get; set; }
        public string ExibicaoFormatada => $"[{Id}] {Nome}";
        public void Padronizar()
        {
            Nome = Nome?.Trim().ToUpperInvariant();
            Endereco = Endereco?.Trim().ToUpperInvariant();

            CPF = CPF?.Replace(".", "").Replace("-", "").Trim();

            if (!string.IsNullOrWhiteSpace(CPF) && CPF.Length == 11)
            {
                CPF = $"{CPF.Substring(0, 3)}.{CPF.Substring(3, 3)}.{CPF.Substring(6, 3)}-{CPF.Substring(9, 2)}";
            }
        }
    }
}
