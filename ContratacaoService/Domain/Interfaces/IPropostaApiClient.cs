using System;
using System.Threading.Tasks;

namespace ContratacaoService.Domain.Interfaces
{
    public interface IPropostaApiClient
    {
        Task<string> ObterStatusPropostaAsync(Guid propostaId);
    }
}
