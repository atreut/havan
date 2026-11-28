using Microsoft.Data.Sqlite;

namespace Havan.Clientes.Infrastructure.Persistencia;

internal static class SqliteConnectionStringResolver
{
    /// <summary>
    /// Converte um "Data Source" relativo em caminho absoluto a partir do content root da API,
    /// para que o banco versionado em database/clientes.db seja encontrado independentemente
    /// do diretório de onde o processo foi iniciado.
    /// </summary>
    public static string Resolver(string? connectionString, string contentRootPath)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("A connection string 'Clientes' não foi configurada.");

        var builder = new SqliteConnectionStringBuilder(connectionString);
        var dataSource = builder.DataSource;

        var emMemoria = dataSource == ":memory:" || builder.Mode == SqliteOpenMode.Memory;
        if (!emMemoria && !Path.IsPathRooted(dataSource))
            builder.DataSource = Path.GetFullPath(Path.Combine(contentRootPath, dataSource));

        return builder.ToString();
    }
}
