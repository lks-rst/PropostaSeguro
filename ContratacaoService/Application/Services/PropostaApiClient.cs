using System.Net.Http.Json;
using ContratacaoService.Domain.Interfaces;

namespace ContratacaoService.Application.Services
{
    public class PropostaApiClient : IPropostaApiClient
    {
        private readonly HttpClient _httpClient;

        public PropostaApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> ObterStatusPropostaAsync(Guid propostaId)
        {
            var response = await _httpClient.GetAsync($"/api/propostas/{propostaId}");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadFromJsonAsync<PropostaResponseDto>();
            return json?.Status;
        }

        private class PropostaResponseDto
        {
            public Guid Id { get; set; }
            public string NomeCliente { get; set; } = string.Empty;
            public decimal Valor { get; set; }
            public string Status { get; set; } = string.Empty;
            public DateTime DataCriacao { get; set; }
        }
    }
}
