using System.Net.Http.Headers;
using Havan.Clientes.Application.Abstracoes;
using Havan.Clientes.Infrastructure.ServicoCep;
using Havan.Clientes.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Havan.Clientes.Infrastructure;

public static class DependencyInjection
{
    public const string NomeConnectionString = "Clientes";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Banco: a connection string é lida em tempo de execução (permite sobrescrever em testes).
        services.AddDbContext<ClientesDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            var environment = sp.GetRequiredService<IHostEnvironment>();
            var connectionString = SqliteConnectionStringResolver.Resolver(
                configuration.GetConnectionString(NomeConnectionString),
                environment.ContentRootPath);

            options.UseSqlite(connectionString);
        });

        services.AddScoped<IClienteRepository, ClienteRepository>();

        // Serviço de CEP: typed client registrado no IHttpClientFactory.
        services.AddOptions<ViaCepOptions>().BindConfiguration(ViaCepOptions.Secao);

        services.AddHttpClient<ICepService, ViaCepService>((sp, client) =>
        {
            var opcoes = sp.GetRequiredService<IOptions<ViaCepOptions>>().Value;
            client.BaseAddress = new Uri(opcoes.BaseUrl.EndsWith('/') ? opcoes.BaseUrl : opcoes.BaseUrl + "/");
            client.Timeout = TimeSpan.FromSeconds(opcoes.TimeoutSegundos);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });

        return services;
    }

    /// <summary>
    /// O arquivo database/clientes.db já vem versionado com as tabelas criadas, então isto
    /// normalmente não faz nada. Serve apenas de rede de segurança caso o arquivo seja apagado.
    /// </summary>
    public static void GarantirBancoDeDados(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClientesDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Havan.Clientes.Banco");

        var criado = db.Database.EnsureCreated();
        var caminho = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(db.Database.GetConnectionString()).DataSource;

        if (criado)
            logger.LogWarning("Banco SQLite não encontrado; criado um novo em {Caminho}.", caminho);
        else
            logger.LogInformation("Usando o banco SQLite em {Caminho}.", caminho);
    }
}
