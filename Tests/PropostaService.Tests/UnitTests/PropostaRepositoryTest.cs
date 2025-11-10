using System.Threading.Tasks;
using Moq;
using Xunit;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Interfaces;

namespace PropostaService.Tests.Unit
{
    public class PropostaRepositoryTests
    {
        [Fact]
        public async Task AddAsync_DeveChamarRepositorio()
        {
            // Arrange
            var repoMock = new Mock<IPropostaRepository>();
            var proposta = new Proposta("Cliente Teste", 1000);

            // Act
            await repoMock.Object.AdicionarAsync(proposta);

            // Assert
            repoMock.Verify(r => r.AdicionarAsync(proposta), Times.Once);
        }
    }
}
