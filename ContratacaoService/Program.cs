using Microsoft.EntityFrameworkCore;
using ContratacaoService.Infrastructure.Persistence;
using ContratacaoService.Infrastructure.Repositories;
using ContratacaoService.Application.Services;
using ContratacaoService.Application.Commands;
using ContratacaoService.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Configura o EF Core
builder.Services.AddDbContext<ContratacaoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositórios e Handlers
builder.Services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
builder.Services.AddScoped<IPropostaApiClient, PropostaApiClient>();
builder.Services.AddScoped<CriarContratacaoHandler>();

// HttpClient para chamar o PropostaService
builder.Services.AddHttpClient<IPropostaApiClient, PropostaApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:PropostaServiceBaseUrl"]);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IPropostaApiClient, PropostaApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PropostaService:BaseUrl"]);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
