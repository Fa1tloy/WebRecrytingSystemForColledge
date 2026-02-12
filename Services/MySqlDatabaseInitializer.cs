using MySqlConnector;

namespace WebRecrytingSystemForColledge.Services;

public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}

public class MySqlDatabaseInitializer(IConfiguration configuration, IWebHostEnvironment environment) : IDatabaseInitializer
{
    private readonly string _serverConnectionString = configuration.GetConnectionString("VertrigoServer")
        ?? throw new InvalidOperationException("Connection string 'VertrigoServer' is not configured.");

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var schemaPath = Path.Combine(environment.ContentRootPath, "Database", "mysql_schema.sql");
        var seedPath = Path.Combine(environment.ContentRootPath, "Database", "mysql_seed.sql");

        if (!File.Exists(schemaPath))
        {
            throw new FileNotFoundException("Schema script was not found.", schemaPath);
        }

        await ExecuteScriptAsync(schemaPath, cancellationToken);

        if (File.Exists(seedPath))
        {
            await ExecuteScriptAsync(seedPath, cancellationToken);
        }
    }

    private async Task ExecuteScriptAsync(string path, CancellationToken cancellationToken)
    {
        var rawScript = await File.ReadAllTextAsync(path, cancellationToken);
        var scriptWithoutComments = string.Join(Environment.NewLine,
            rawScript
                .Split(Environment.NewLine)
                .Where(line => !line.TrimStart().StartsWith("--", StringComparison.Ordinal)));

        var batches = scriptWithoutComments
            .Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        await using var connection = new MySqlConnection(_serverConnectionString);
        await connection.OpenAsync(cancellationToken);

        foreach (var batch in batches)
        {
            await using var command = new MySqlCommand(batch, connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
