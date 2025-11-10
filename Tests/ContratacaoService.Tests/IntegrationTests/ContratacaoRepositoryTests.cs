using System;
using System.Threading.Tasks;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Infrastructure.Persistence;
using ContratacaoService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Linq;

namespace ContratacaoService.Tests.IntegrationTests
{
    public class ContratacaoRepositoryTests
    {
        [Fact(DisplayName = "Deve salvar e recuperar contratação (InMemory)")]
        public async Task Deve_Salvar_E_Recuperar_Contratacao()
        {
            var options = new DbContextOptionsBuilder<ContratacaoDbContext>()
                .UseInMemoryDatabase(databaseName: "ContratacaoDb_Test")
                .Options;

            await using var context = new ContratacaoDbContext(options);
            var repo = new ContratacaoRepository(context);

            var contratacao = new Contratacao(Guid.NewGuid());
            await repo.AdicionarAsync(contratacao);

            var contratacoes = await repo.ListarAsync();

            Assert.Single(contratacoes);
            Assert.Equal(contratacao.PropostaId, contratacoes.First().PropostaId);
        }
    }
}
