using Xunit;
using DBConnector;
using System.Threading.Tasks;

public class PostgresConnectorTests
{
    [Fact]
    public async Task Ping_ShouldReturnTrue_WhenSuccessful()
    {
        // Arrange
        var connector = new PostgresConnector("fake-connection-string");

        // Act
        var result = await connector.Ping();

        // Assert
        Assert.True(result);
    }
}
