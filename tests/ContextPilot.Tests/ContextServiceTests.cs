using ContextPilot.Core.Configuration;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using ContextPilot.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ContextPilot.Tests;

public class ContextServiceTests
{
    private readonly Mock<IContextProcessor> _contextProcessorMock;
    private readonly Mock<IOptions<AgentOptions>> _optionsMock;
    private readonly Mock<ILogger<ContextService>> _loggerMock;
    private readonly AgentOptions _agentOptions;

    public ContextServiceTests()
    {
        _contextProcessorMock = new Mock<IContextProcessor>();
        _loggerMock = new Mock<ILogger<ContextService>>();
        _agentOptions = new AgentOptions
        {
            AgentName = "Test Agent",
            AgentDescription = "A test agent",
            MaxConversationHistory = 5
        };
        _optionsMock = new Mock<IOptions<AgentOptions>>();
        _optionsMock.Setup(x => x.Value).Returns(_agentOptions);
    }

    [Fact]
    public async Task GetOrCreateContextAsync_CreatesNewContext_WhenNotExists()
    {
        // Arrange
        _contextProcessorMock
            .Setup(x => x.LoadContextDocumentsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ContextDocument>());
        _contextProcessorMock
            .Setup(x => x.BuildContextStringAsync(It.IsAny<IEnumerable<ContextDocument>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Test context");

        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);
        var conversationId = "test-123";

        // Act
        var result = await service.GetOrCreateContextAsync(conversationId);

        // Assert
        result.Should().NotBeNull();
        result.ConversationId.Should().Be(conversationId);
        result.SystemContext.Should().NotBeEmpty();
        result.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task GetOrCreateContextAsync_ReturnsExistingContext_WhenExists()
    {
        // Arrange
        _contextProcessorMock
            .Setup(x => x.LoadContextDocumentsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ContextDocument>());
        _contextProcessorMock
            .Setup(x => x.BuildContextStringAsync(It.IsAny<IEnumerable<ContextDocument>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Test context");

        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);
        var conversationId = "test-123";

        // Act
        var result1 = await service.GetOrCreateContextAsync(conversationId);
        var result2 = await service.GetOrCreateContextAsync(conversationId);

        // Assert
        result1.Should().BeSameAs(result2);
        _contextProcessorMock.Verify(
            x => x.LoadContextDocumentsAsync(It.IsAny<CancellationToken>()), 
            Times.Once);
    }

    [Fact]
    public async Task AddMessageAsync_AddsMessageToConversation()
    {
        // Arrange
        _contextProcessorMock
            .Setup(x => x.LoadContextDocumentsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ContextDocument>());
        _contextProcessorMock
            .Setup(x => x.BuildContextStringAsync(It.IsAny<IEnumerable<ContextDocument>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Test context");

        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);
        var conversationId = "test-123";
        await service.GetOrCreateContextAsync(conversationId);

        var message = new ChatMessage
        {
            Role = "user",
            Content = "Hello"
        };

        // Act
        await service.AddMessageAsync(conversationId, message);

        // Assert
        var context = await service.GetOrCreateContextAsync(conversationId);
        context.Messages.Should().HaveCount(1);
        context.Messages.First().Content.Should().Be("Hello");
    }

    [Fact]
    public async Task AddMessageAsync_TrimsOldMessages_WhenExceedingLimit()
    {
        // Arrange
        _contextProcessorMock
            .Setup(x => x.LoadContextDocumentsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ContextDocument>());
        _contextProcessorMock
            .Setup(x => x.BuildContextStringAsync(It.IsAny<IEnumerable<ContextDocument>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Test context");

        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);
        var conversationId = "test-123";
        await service.GetOrCreateContextAsync(conversationId);

        // Act - Add more messages than the limit
        for (int i = 0; i < 10; i++)
        {
            await service.AddMessageAsync(conversationId, new ChatMessage
            {
                Role = "user",
                Content = $"Message {i}"
            });
        }

        // Assert
        var context = await service.GetOrCreateContextAsync(conversationId);
        context.Messages.Should().HaveCount(_agentOptions.MaxConversationHistory);
        context.Messages.First().Content.Should().Be("Message 5"); // First 5 should be trimmed
    }

    [Fact]
    public async Task GetOrCreateContextAsync_ThrowsException_WhenConversationIdIsNull()
    {
        // Arrange
        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetOrCreateContextAsync(null!));
    }

    [Fact]
    public async Task AddMessageAsync_ThrowsException_WhenMessageIsNull()
    {
        // Arrange
        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);
        var conversationId = "test-123";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => service.AddMessageAsync(conversationId, null!));
    }

    [Fact]
    public async Task GetOrCreateContextAsync_DropsTheOldestConversation_WhenThereAreTooMany()
    {
        _agentOptions.MaxConversations = 2;
        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);

        foreach (var id in new[] { "first", "second", "third" })
        {
            await service.GetOrCreateContextAsync(id);
            await Task.Delay(20);
        }

        service.FindContext("first").Should().BeNull();
        service.FindContext("second").Should().NotBeNull();
        service.FindContext("third").Should().NotBeNull();
    }

    [Fact]
    public async Task AddMessageAsync_KeepsEveryMessage_WhenCalledInParallel()
    {
        _agentOptions.MaxConversationHistory = 1000;
        var service = new ContextService(_contextProcessorMock.Object, _optionsMock.Object, _loggerMock.Object);
        var context = await service.GetOrCreateContextAsync("busy");

        await Parallel.ForEachAsync(Enumerable.Range(0, 500), async (i, token) =>
            await service.AddMessageAsync("busy", new ChatMessage { Role = "user", Content = $"{i}" }, token));

        context.Messages.Should().HaveCount(500);
    }
}
