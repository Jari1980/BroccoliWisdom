using Broccoli.Api.Services;

namespace Broccoli.Api.Tests.Services;

public class WisdomServiceTests
{
    [Fact]
    public void GetCurrentWisdom_ReturnsInitialWisdom()
    {
        // Arrange
        var service = new WisdomService();

        // Act
        var wisdom = service.GetCurrentWisdom();

        // Assert
        Assert.NotNull(wisdom);
        Assert.InRange(wisdom.Id, 1, 10);
        Assert.False(string.IsNullOrWhiteSpace(wisdom.Text));
    }

    [Fact]
    public void SetNextWisdom_ReturnsDifferentWisdom()
    {
        // Arrange
        var service = new WisdomService();
        var current = service.GetCurrentWisdom();

        // Act
        var next = service.SetNextWisdom();

        // Assert
        Assert.NotEqual(current.Text, next.Text);
    }

    [Fact]
    public void SetNextWisdom_ReturnsValidWisdomId()
    {
        // Arrange
        var service = new WisdomService();

        // Act
        var next = service.SetNextWisdom();

        // Assert
        Assert.InRange(next.Id, 1, 10);
    }

    [Fact]
    public void SetNextWisdom_UpdatesTimestamp()
    {
        // Arrange
        var service = new WisdomService();
        var previous = service.GetCurrentWisdom();

        // Act
        var next = service.SetNextWisdom();

        // Assert
        Assert.True(next.UpdatedAt >= previous.UpdatedAt);
        Assert.Equal(DateTimeKind.Utc, next.UpdatedAt.Kind);
    }

    [Fact]
    public void SetNextWisdom_NeverReturnsSameWisdomTwiceInARow()
    {
        // Arrange
        var service = new WisdomService();
        var previous = service.GetCurrentWisdom();

        // Act & Assert
        for (var i = 0; i < 100; i++)
        {
            var next = service.SetNextWisdom();

            Assert.NotEqual(previous.Text, next.Text);

            previous = next;
        }
    }
}