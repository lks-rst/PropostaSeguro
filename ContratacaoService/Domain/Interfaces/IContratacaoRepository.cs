using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Domain.Interfaces
{
    public interface IContratacaoRepository
    {
        Task AdicionarAsync(Contratacao contratacao);
        Task<IEnumerable<Contratacao>> ListarAsync();
        Task<Contratacao?> ObterPorIdAsync(Guid id);
    }
}
