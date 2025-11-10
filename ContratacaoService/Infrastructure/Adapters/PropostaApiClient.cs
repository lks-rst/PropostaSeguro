using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using ContratacaoService.Domain.Interfaces;
using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Infrastructure.Adapters
{
    public class PropostaApiClient : IPropostaApiClient
    {
        private readonly HttpClient _httpClient;

        public PropostaApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> ObterStatusPropostaAsync(Guid propostaId)
        {
            var response = await _httpClient.GetAsync($"api/propostas/{propostaId}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var proposta = JsonSerializer.Deserialize<PropostaDto>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return proposta?.Status ?? "Desconhecido";
        }

        private class PropostaDto
        {
            public Guid Id { get; set; }
            public string Cliente { get; set; }
            public decimal Valor { get; set; }
            public string Status { get; set; }
        }
    }
}
