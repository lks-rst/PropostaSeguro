using System;
using System.Threading;
using System.Threading.Tasks;
using ContratacaoService.Application;
using ContratacaoService.Application.Commands;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Interfaces;
using Moq;
using Xunit;

namespace ContratacaoService.Tests.Unit
{
    public class CriarContratacaoHandlerTests
    {
        [Fact]
        public async Task DeveCriarContratacao_QuandoPropostaAprovada()
        {
            // Arrange
            var repoMock = new Mock<IContratacaoRepository>();
            var propostaApiMock = new Mock<IPropostaApiClient>();
            propostaApiMock.Setup(p => p.ObterStatusPropostaAsync(It.IsAny<Guid>()))
                           .ReturnsAsync("Aprovada");

            var handler = new CriarContratacaoHandler(propostaApiMock.Object, repoMock.Object);
            var propostaId = Guid.NewGuid();

            // Act
            var result = await handler.HandleAsync(propostaId);

            // Assert
            repoMock.Verify(r => r.AdicionarAsync(It.IsAny<Contratacao>()), Times.Once);
            Assert.Equal(propostaId, result.PropostaId);
        }

        [Fact]
        public async Task DeveFalhar_QuandoPropostaNaoAprovada()
        {
            var repoMock = new Mock<IContratacaoRepository>();
            var propostaApiMock = new Mock<IPropostaApiClient>();
            propostaApiMock.Setup(p => p.ObterStatusPropostaAsync(It.IsAny<Guid>()))
                           .ReturnsAsync("Rejeitada");

            var handler = new CriarContratacaoHandler(propostaApiMock.Object, repoMock.Object);
            var propostaId = Guid.NewGuid();

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.HandleAsync(propostaId));
        }
    }
}
