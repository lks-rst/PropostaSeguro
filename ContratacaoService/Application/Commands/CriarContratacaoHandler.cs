using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Interfaces;

namespace ContratacaoService.Application.Commands
{
    public class CriarContratacaoHandler
    {
        private readonly IContratacaoRepository _repository;
        private readonly IPropostaApiClient _propostaClient;

        public CriarContratacaoHandler(IContratacaoRepository repository, IPropostaApiClient propostaClient)
        {
            _repository = repository;
            _propostaClient = propostaClient;
        }

        public async Task<Contratacao> Handle(Guid propostaId, CancellationToken cancellationToken)
        {
            var status = await _propostaClient.ObterStatusPropostaAsync(propostaId);
            if (status != "Aprovada")
                throw new InvalidOperationException("Proposta não está aprovada para contratação.");

            var contratacao = new Contratacao(propostaId);
            await _repository.AddAsync(contratacao);

            return contratacao;
        }
    }
}
