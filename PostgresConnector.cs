using System;
using System.Threading.Tasks;

namespace DBConnector;

public class PostgresConnector : IDBConnector
{
    private readonly string _connectionString;

    public PostgresConnector(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<bool> Ping()
    {
        try
        {
            // Normally you'd use Npgsql for real Postgres access,
            // but here we’ll simulate the ping.
            await Task.Delay(100); // simulate async work
            Console.WriteLine("Pinging PostgreSQL database...");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ping failed: " + ex.Message);
            return false;
        }
    }
}
