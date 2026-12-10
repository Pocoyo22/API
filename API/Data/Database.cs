
using System.Data.Common;
using MySqlConnector;
using Npgsql;

namespace JobsApi.Data;

public class Database
{
    private readonly string _connectionString;
    public bool IsMySql { get; }

    public Database(IConfiguration configuration)
    {
        var provider = configuration["DatabaseProvider"]
            ?? throw new InvalidOperationException(
                "No se configuró DatabaseProvider en appsettings.json."
            );

        IsMySql = provider == "MySql";

        if (provider != "MySql" && provider != "PostgreSql")
        {
            throw new InvalidOperationException(
                $"Proveedor no válido: {provider}"
            );
        }

        _connectionString = configuration.GetConnectionString(provider)
            ?? throw new InvalidOperationException(
                $"No se encontró la conexión para {provider}."
            );
    }

    public async Task<DbConnection> OpenConnectionAsync()
    {
        DbConnection connection = IsMySql
            ? new MySqlConnection(_connectionString)
            : new NpgsqlConnection(_connectionString);

        await connection.OpenAsync();
        return connection;
    }
}
