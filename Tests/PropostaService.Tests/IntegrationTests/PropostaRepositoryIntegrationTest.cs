using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Xunit;
using PropostaService.Infrastructure.Persistence;
using PropostaService.Infrastructure.Repositories;
using PropostaService.Domain.Entities;

namespace PropostaService.Tests.Integration
{
    public class PropostaRepositoryIntegrationTests
    {
        [Fact]
        public async Task AddAsync_DeveAdicionarPropostaNoBanco()
        {
            var options = new DbContextOptionsBuilder<PropostaDbContext>()
                .UseInMemoryDatabase("PropostaTestDb")
                .Options;

            using var context = new PropostaDbContext(options);
            var repo = new PropostaRepository(context);

            var proposta = new Proposta("Cliente Integração", 1500);
            await repo.AdicionarAsync(proposta);

            var propostas = await context.Propostas.ToListAsync();
            Assert.Single(propostas);
            Assert.Equal("Cliente Integração", propostas[0].NomeCliente);
        }
    }
}
