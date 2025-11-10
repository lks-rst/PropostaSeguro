using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Interfaces;
using PropostaService.Infrastructure.Persistence;
using PropostaService.Infrastructure.Repositories;
using PropostaService.Application.Commands;
using PropostaService.Application.Queries;
using PropostaService.Seed;

var builder = WebApplication.CreateBuilder(args);

// Configura o EF Core (exemplo com SQL Server)
builder.Services.AddDbContext<PropostaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Injeção de dependência dos repositórios
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();

// Injeção dos handlers (casos de uso)
builder.Services.AddScoped<CriarPropostaHandler>();
builder.Services.AddScoped<ListarPropostasHandler>();
builder.Services.AddScoped<ObterPropostaPorIdHandler>();

// Adiciona serviços de API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

DataSeeder.Initialize(app.Services);

app.Run();
