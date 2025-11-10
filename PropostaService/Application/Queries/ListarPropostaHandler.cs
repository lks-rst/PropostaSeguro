using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;

namespace PropostaService.Application.Queries
{
    public class ListarPropostasHandler
    {
        private readonly IPropostaRepository _repository;

        public ListarPropostasHandler(IPropostaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Proposta>> HandleAsync()
        {
            return await _repository.ListarAsync();
        }
    }
}
