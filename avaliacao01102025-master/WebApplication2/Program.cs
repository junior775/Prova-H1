using ApiVotacao.Repositories;
using ApiVotacao.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<aCandidatoRepository, CandidatoRepository>();
builder.Services.AddSingleton<aVotoRepository, VotoRepository>();
builder.Services.AddSingleton<CandidatoService>();
builder.Services.AddSingleton<VotoService>();

builder.Services.AddControllers();

var app = builder.Build();

app.UseRouting();
app.MapControllers();

app.Run();
