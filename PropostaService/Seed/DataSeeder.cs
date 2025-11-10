using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PropostaService.Domain.Entities;
using PropostaService.Infrastructure.Persistence;

namespace PropostaService.Seed;

public static class DataSeeder
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PropostaDbContext>();

        // Garante que o banco está criado e migrado
        context.Database.Migrate();

        // Se já houver dados, não insere novamente
        if (context.Propostas.Any())
            return;

        context.Propostas.AddRange(
            new Proposta("João Silva", 1200m),
            new Proposta("Maria Oliveira", 1500m),
            new Proposta("Carlos Santos", 950m)
        );

        context.SaveChanges();
    }
}
