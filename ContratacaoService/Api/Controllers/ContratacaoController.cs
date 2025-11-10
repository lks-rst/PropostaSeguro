using Microsoft.AspNetCore.Mvc;
using ContratacaoService.Application.Commands;
using ContratacaoService.Domain.Interfaces;
using ContratacaoService.Api.DTOs;

namespace ContratacaoService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContratacoesController : ControllerBase
    {
        private readonly CriarContratacaoHandler _handler;
        private readonly IContratacaoRepository _repo;

        public ContratacoesController(CriarContratacaoHandler handler, IContratacaoRepository repo)
        {
            _handler = handler;
            _repo = repo;
        }

        // POST /api/contratacoes
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarContratacaoRequest request)
        {
            var contratacao = await _handler.HandleAsync(request.PropostaId);

            if (contratacao == null)
                return BadRequest("A proposta informada não está aprovada ou não existe.");

            var response = new ContratacaoResponse
            {
                Id = contratacao.Id,
                PropostaId = contratacao.PropostaId,
                DataContratacao = contratacao.DataContratacao
            };

            return CreatedAtAction(nameof(ObterPorId), new { id = response.Id }, response);
        }

        // GET /api/contratacoes
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var contratacoes = await _repo.ListarAsync();

            var response = contratacoes.Select(c => new ContratacaoResponse
            {
                Id = c.Id,
                PropostaId = c.PropostaId,
                DataContratacao = c.DataContratacao
            });

            return Ok(response);
        }

        // GET /api/contratacoes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var contratacao = await _repo.ObterPorIdAsync(id);
            if (contratacao == null)
                return NotFound();

            var response = new ContratacaoResponse
            {
                Id = contratacao.Id,
                PropostaId = contratacao.PropostaId,
                DataContratacao = contratacao.DataContratacao
            };

            return Ok(response);
        }
    }
}
