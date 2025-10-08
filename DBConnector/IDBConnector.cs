namespace DBConnector
{
    /// <summary>Abstraction for database connectors.</summary>
    public interface IDBConnector
    {
        /// <summary>Ping the database and return a status message.</summary>
        string Ping();
    }
}
