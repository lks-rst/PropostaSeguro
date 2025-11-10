using Microsoft.AspNetCore.Mvc;
using PropostaService.Api.DTOs;
using PropostaService.Application.Commands;
using PropostaService.Application.Queries;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;

namespace PropostaService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropostasController : ControllerBase
    {
        private readonly CriarPropostaHandler _criarHandler;
        private readonly ListarPropostasHandler _listarHandler;
        private readonly ObterPropostaPorIdHandler _obterHandler;
        private readonly IPropostaRepository _repo;

        public PropostasController(
            CriarPropostaHandler criarHandler,
            ListarPropostasHandler listarHandler,
            ObterPropostaPorIdHandler obterHandler,
            IPropostaRepository repo)
        {
            _criarHandler = criarHandler;
            _listarHandler = listarHandler;
            _obterHandler = obterHandler;
            _repo = repo;
        }

        // POST /api/propostas
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarPropostaRequest request)
        {
            var proposta = await _criarHandler.HandleAsync(request.NomeCliente, request.Valor);

            var response = new PropostaResponse
            {
                Id = proposta.Id,
                NomeCliente = proposta.NomeCliente,
                Valor = proposta.Valor,
                Status = proposta.Status,
                DataCriacao = proposta.DataCriacao
            };

            return CreatedAtAction(nameof(ObterPorId), new { id = proposta.Id }, response);
        }

        // GET /api/propostas
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var propostas = await _listarHandler.HandleAsync();

            var response = propostas.Select(p => new PropostaResponse
            {
                Id = p.Id,
                NomeCliente = p.NomeCliente,
                Valor = p.Valor,
                Status = p.Status,
                DataCriacao = p.DataCriacao
            });

            return Ok(response);
        }

        // GET /api/propostas/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var proposta = await _obterHandler.HandleAsync(id);
            if (proposta == null) return NotFound();

            var response = new PropostaResponse
            {
                Id = proposta.Id,
                NomeCliente = proposta.NomeCliente,
                Valor = proposta.Valor,
                Status = proposta.Status,
                DataCriacao = proposta.DataCriacao
            };

            return Ok(response);
        }

        // PUT /api/propostas/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] AtualizarStatusRequest request)
        {
            var proposta = await _repo.ObterPorIdAsync(id);
            if (proposta == null)
                return NotFound("Proposta não encontrada.");

            switch (request.NovoStatus)
            {
                case Domain.Enums.StatusProposta.Aprovada:
                    proposta.Aprovar();
                    break;
                case Domain.Enums.StatusProposta.Rejeitada:
                    proposta.Rejeitar();
                    break;
                default:
                    return BadRequest("Status inválido para atualização.");
            }

            await _repo.AtualizarAsync(proposta);
            return NoContent();
        }
    }
}
