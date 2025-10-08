namespace DBConnector
{
    /// <summary>Example connector for PostgreSQL implementing IDBConnector.</summary>
    public class PostgresConnector : IDBConnector
    {
        public string Ping()
        {
            // Real implementation would try an actual connection
            return "Pinging PostgreSQL... Connection successful!";
        }
    }
}
