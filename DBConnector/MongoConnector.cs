using MongoDB.Bson;
using MongoDB.Driver;

namespace DBConnector;

public class MongoConnector : IDBConnector
{
    private readonly string _connectionString;

    public MongoConnector(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<bool> Ping()
    {
        try
        {
            var client = new MongoClient(_connectionString);
            var database = client.GetDatabase("admin");
            var command = new BsonDocument("ping", 1);
            var result = await database.RunCommandAsync<BsonDocument>(command);

            Console.WriteLine("Ping successful: " + result.ToJson());
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ping failed: " + ex.Message);
            return false;
        }
    }
}
