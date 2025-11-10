using PropostaService.Domain.Enums;

namespace PropostaService.Api.DTOs
{
    public class AtualizarStatusRequest
    {
        public StatusProposta NovoStatus { get; set; }
    }
}
