using PropostaService.Domain.Enums;

namespace PropostaService.Api.DTOs
{
    public class PropostaResponse
    {
        public Guid Id { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public StatusProposta Status { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
