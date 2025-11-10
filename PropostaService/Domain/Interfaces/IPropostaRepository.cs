using PropostaService.Domain.Entities;

namespace PropostaService.Domain.Interfaces
{
    public interface IPropostaRepository
    {
        Task AdicionarAsync(Proposta proposta);
        Task AtualizarAsync(Proposta proposta);
        Task<Proposta> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Proposta>> ListarAsync();

    }
}
