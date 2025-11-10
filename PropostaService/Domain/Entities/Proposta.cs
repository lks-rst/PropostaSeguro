using PropostaService.Domain.Enums;

namespace PropostaService.Domain.Entities
{
    public class Proposta
    {
        public Guid Id { get; private set; } = new Guid();
        public string NomeCliente { get; private set; }
        public decimal Valor { get; private set; }
        public StatusProposta Status { get; private set; }
        public DateTime DataCriacao { get; private set; }

        protected Proposta() { }

        public Proposta(string nomeCliente, decimal valor)
        {
            if (string.IsNullOrWhiteSpace(nomeCliente))
                throw new ArgumentNullException("O nome do cliente é obrigatório.");

            if (valor <= 0)
                throw new ArgumentOutOfRangeException("O valor da proposta deve ser maior que zero.");

            NomeCliente = nomeCliente;
            Valor = valor;
        }

        public void Aprovar()
        {
            if (Status != StatusProposta.EmAnalise)
                throw new InvalidOperationException("Somente propostas em análise pode ser aprovadas.");

            Status = StatusProposta.Aprovada;
        }

        public void Rejeitar()
        {
            if (Status != StatusProposta.EmAnalise)
                throw new InvalidOperationException("Somente propostas em análise pode ser aprovadas.");

            Status = StatusProposta.Rejeitada;
        }
    }
}
