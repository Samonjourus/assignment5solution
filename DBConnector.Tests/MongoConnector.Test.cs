using Xunit;
using DBConnector;

namespace DBConnector.Tests
{
    public class MongoConnectorTests
    {
        [Fact]
        public void Ping_ReturnsExpectedMessage()
        {
            var connector = new MongoConnector();
            var result = connector.Ping();

            Assert.Equal("Pinging MongoDB... Connection successful!", result);
        }
    }
}
