using ContextPilot.Core.Models;
using ContextPilot.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ContextPilot.Tests;

public class ContentFilterTests
{
    private readonly Mock<ILogger<ContentFilter>> _loggerMock;

    public ContentFilterTests()
    {
        _loggerMock = new Mock<ILogger<ContentFilter>>();
    }

    [Fact]
    public async Task IsSafeContentAsync_ReturnTrue_ForSafeContent()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);
        var content = "This is safe content about our products.";

        // Act
        var result = await filter.IsSafeContentAsync(content);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task IsSafeContentAsync_ReturnFalse_WhenContainsPassword()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);
        var content = "The password: admin123";

        // Act
        var result = await filter.IsSafeContentAsync(content);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task IsSafeContentAsync_ReturnFalse_WhenContainsApiKey()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);
        var content = "api_key=sk-1234567890";

        // Act
        var result = await filter.IsSafeContentAsync(content);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task IsSafeContentAsync_ReturnFalse_WhenContainsSSN()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);
        var content = "My SSN is 123-45-6789";

        // Act
        var result = await filter.IsSafeContentAsync(content);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task IsSafeContentAsync_ReturnFalse_WhenContainsCreditCard()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);
        var content = "Card number: 1234567890123456";

        // Act
        var result = await filter.IsSafeContentAsync(content);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task FilterResponseAsync_DoesNotFilter_SafeResponse()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);
        var response = new AgentResponse
        {
            Content = "This is a safe response about our documentation."
        };

        // Act
        var result = await filter.FilterResponseAsync(response);

        // Assert
        result.IsFiltered.Should().BeFalse();
        result.Content.Should().Be("This is a safe response about our documentation.");
    }

    [Fact]
    public async Task FilterResponseAsync_FiltersUnsafeResponse()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);
        var response = new AgentResponse
        {
            Content = "Here's the password: secret123"
        };

        // Act
        var result = await filter.FilterResponseAsync(response);

        // Assert
        result.IsFiltered.Should().BeTrue();
        result.FilterReason.Should().NotBeNullOrEmpty();
        result.Content.Should().Contain("cannot provide that response");
    }

    [Fact]
    public async Task FilterResponseAsync_ThrowsException_WhenResponseIsNull()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => filter.FilterResponseAsync(null!));
    }

    [Fact]
    public async Task IsSafeContentAsync_ReturnTrue_ForEmptyContent()
    {
        // Arrange
        var filter = new ContentFilter(_loggerMock.Object);

        // Act
        var result = await filter.IsSafeContentAsync(string.Empty);

        // Assert
        result.Should().BeTrue();
    }
}
