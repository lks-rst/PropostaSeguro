using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Entities;

namespace PropostaService.Infrastructure.Persistence
{
    public class PropostaDbContext : DbContext
    {
        public DbSet<Proposta> Propostas { get; set; }

        public PropostaDbContext(DbContextOptions<PropostaDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurações da entidade Proposta
            modelBuilder.Entity<Proposta>(entity =>
            {
                entity.ToTable("Propostas");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.NomeCliente)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(p => p.Valor)
                      .HasPrecision(18, 2)
                      .IsRequired();

                entity.Property(p => p.Status)
                      .IsRequired();

                entity.Property(p => p.DataCriacao)
                      .HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
