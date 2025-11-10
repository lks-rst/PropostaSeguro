namespace PropostaService.Api.DTOs
{
    public class CriarPropostaRequest
    {
        public string NomeCliente { get; set; } = string.Empty;
        public decimal Valor { get; set; }
    }
}
