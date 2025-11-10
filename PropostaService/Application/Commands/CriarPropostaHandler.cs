using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;

namespace PropostaService.Application.Commands
{
    public class CriarPropostaHandler
    {
        private readonly IPropostaRepository _repository;

        public CriarPropostaHandler(IPropostaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Proposta> HandleAsync(string nomeCliente, decimal valor)
        {
            // Cria a proposta usando as regras do domínio
            var proposta = new Proposta(nomeCliente, valor);

            // Persiste no repositório (a implementação virá na camada Infrastructure)
            await _repository.AdicionarAsync(proposta);

            return proposta;
        }
    }
}
