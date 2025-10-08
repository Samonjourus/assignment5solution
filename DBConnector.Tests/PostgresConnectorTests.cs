using Xunit;
using DBConnector;

namespace DBConnector.Tests
{
    public class PostgresConnectorTests
    {
        [Fact]
        public void Ping_ReturnsExpectedMessage()
        {
            var connector = new PostgresConnector();

            var result = connector.Ping();

            Assert.Equal("Pinging PostgreSQL... Connection successful!", result);
        }
    }
}
