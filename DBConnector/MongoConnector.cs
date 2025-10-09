namespace DBConnector
{
    /// <summary>Example connector for MongoDB implementing IDBConnector.</summary>
    public class MongoConnector : IDBConnector
    {
        public string Ping()
        {
            // Real implementation would try an actual connection
            return "Pinging MongoDB... Connection successful!";
        }
    }
}
