namespace Benner.CadastroApp.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Codigo { get; set; }
        public decimal Valor { get; set; }
        public string ExibicaoFormatada => $"[{Id}] {Nome}";
        public void Padronizar()
        {
            Nome = Nome?.Trim().ToUpperInvariant();
            Codigo = Codigo?.Trim().ToUpperInvariant();
        }
    }
}
