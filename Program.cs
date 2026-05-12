using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var connectionString = config.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

try
{
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    Console.WriteLine($"Connected to SQL Server: {connection.DataSource} / {connection.Database}");

    const string sql = "SELECT TOP (@top) name, database_id, create_date FROM sys.databases ORDER BY name;";

    await using var command = new SqlCommand(sql, connection);
    command.Parameters.Add("@top", System.Data.SqlDbType.Int).Value = 10;

    await using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        var name = reader.GetString(0);
        var id = reader.GetInt32(1);
        var created = reader.GetDateTime(2);
        Console.WriteLine($"{id,4}  {name,-30}  {created:yyyy-MM-dd}");
    }
}
catch (SqlException ex)
{
    Console.Error.WriteLine($"SQL error {ex.Number}: {ex.Message}");
    Environment.ExitCode = 1;
}
