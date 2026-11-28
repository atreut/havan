using Havan.Clientes.Application.Abstracoes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Havan.Clientes.Tests.Api;

/// <summary>
/// Sobe a API em memória com um banco SQLite temporário (criado do zero) e
/// um serviço de CEP falso, para não depender da internet nem do banco versionado.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _caminhoBanco =
        Path.Combine(Path.GetTempPath(), $"havan-clientes-testes-{Guid.NewGuid():N}.db");

    public CepServiceFalso Cep { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Clientes"] = $"Data Source={_caminhoBanco}",
        }));

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ICepService>();
            services.AddSingleton<ICepService>(Cep);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (File.Exists(_caminhoBanco))
            File.Delete(_caminhoBanco);
    }
}
