using Microsoft.EntityFrameworkCore;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.Interfaces;
using ContratacaoService.Infrastructure.Persistence;

namespace ContratacaoService.Infrastructure.Repositories
{
    public class ContratacaoRepository : IContratacaoRepository
    {
        private readonly ContratacaoDbContext _context;

        public ContratacaoRepository(ContratacaoDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Contratacao contratacao)
        {
            await _context.Contratacoes.AddAsync(contratacao);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Contratacao>> ListarAsync()
        {
            return await _context.Contratacoes.AsNoTracking().ToListAsync();
        }

        public async Task<Contratacao?> ObterPorIdAsync(Guid id)
        {
            return await _context.Contratacoes.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
