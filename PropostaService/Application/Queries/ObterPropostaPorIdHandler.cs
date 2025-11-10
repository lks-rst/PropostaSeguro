using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;

namespace PropostaService.Application.Queries
{
    public class ObterPropostaPorIdHandler
    {
        private readonly IPropostaRepository _repository;

        public ObterPropostaPorIdHandler(IPropostaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Proposta?> HandleAsync(Guid id)
        {
            return await _repository.ObterPorIdAsync(id);
        }
    }
}
