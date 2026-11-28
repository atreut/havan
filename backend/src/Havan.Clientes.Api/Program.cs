using Havan.Clientes.Api.Erros;
using Havan.Clientes.Application;
using Havan.Clientes.Infrastructure;

const string PoliticaCorsFrontend = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorGlobalDeExcecoes>();
builder.Services.AddOpenApi();

// Injeção de dependência por camada.
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// O front-end roda em outra origem (http://localhost:5173), então a API libera CORS só para ela.
var origensPermitidas = builder.Configuration.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy(PoliticaCorsFrontend, policy =>
    policy.WithOrigins(origensPermitidas).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.Services.GarantirBancoDeDados();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI em /openapi/v1.json
    app.MapOpenApi();
}

app.UseCors(PoliticaCorsFrontend);
app.MapControllers();

app.Run();

// Exposto para os testes de integração (WebApplicationFactory<Program>).
public partial class Program { }
