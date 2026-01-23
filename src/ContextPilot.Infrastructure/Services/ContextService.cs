using ContextPilot.Core.Configuration;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace ContextPilot.Infrastructure.Services;

/// <summary>
/// Service for managing conversation contexts
/// </summary>
public class ContextService : IContextService
{
    private readonly IContextProcessor _contextProcessor;
    private readonly CopilotAgentOptions _options;
    private readonly ILogger<ContextService> _logger;
    private readonly ConcurrentDictionary<string, ConversationContext> _conversations;
    private string? _cachedSystemContext;

    public ContextService(
        IContextProcessor contextProcessor,
        IOptions<CopilotAgentOptions> options,
        ILogger<ContextService> logger)
    {
        _contextProcessor = contextProcessor ?? throw new ArgumentNullException(nameof(contextProcessor));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _conversations = new ConcurrentDictionary<string, ConversationContext>();
    }

    /// <inheritdoc />
    public async Task<ConversationContext> GetOrCreateContextAsync(string conversationId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
        {
            throw new ArgumentException("Conversation ID cannot be null or empty", nameof(conversationId));
        }

        if (_conversations.TryGetValue(conversationId, out var existingContext))
        {
            _logger.LogDebug("Retrieved existing conversation: {ConversationId}", conversationId);
            return existingContext;
        }

        _logger.LogInformation("Creating new conversation: {ConversationId}", conversationId);

        var systemContext = await GetSystemContextAsync(cancellationToken);
        var context = new ConversationContext
        {
            ConversationId = conversationId,
            SystemContext = systemContext,
            StartedAt = DateTime.UtcNow,
            LastActivityAt = DateTime.UtcNow
        };

        _conversations.TryAdd(conversationId, context);
        return context;
    }

    /// <inheritdoc />
    public Task AddMessageAsync(string conversationId, ChatMessage message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
        {
            throw new ArgumentException("Conversation ID cannot be null or empty", nameof(conversationId));
        }

        if (message == null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        if (_conversations.TryGetValue(conversationId, out var context))
        {
            context.Messages.Add(message);
            context.LastActivityAt = DateTime.UtcNow;

            // Trim conversation history if it exceeds the limit
            if (context.Messages.Count > _options.MaxConversationHistory)
            {
                var messagesToRemove = context.Messages.Count - _options.MaxConversationHistory;
                context.Messages.RemoveRange(0, messagesToRemove);
                _logger.LogDebug("Trimmed {Count} messages from conversation {ConversationId}", 
                    messagesToRemove, conversationId);
            }

            _logger.LogDebug("Added message to conversation {ConversationId}. Role: {Role}", 
                conversationId, message.Role);
        }
        else
        {
            _logger.LogWarning("Attempted to add message to non-existent conversation: {ConversationId}", 
                conversationId);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<ConversationContext> GetFullContextAsync(string conversationId, CancellationToken cancellationToken = default)
    {
        var context = await GetOrCreateContextAsync(conversationId, cancellationToken);
        return context;
    }

    private async Task<string> GetSystemContextAsync(CancellationToken cancellationToken)
    {
        if (_cachedSystemContext != null)
        {
            return _cachedSystemContext;
        }

        var documents = await _contextProcessor.LoadContextDocumentsAsync(cancellationToken);
        var contextString = await _contextProcessor.BuildContextStringAsync(documents, cancellationToken);

        var systemMessage = $@"You are {_options.AgentName}, {_options.AgentDescription}.

Your purpose is to answer questions based on the following context information. 
Always identify yourself and the scope of your knowledge when appropriate.
Be helpful, accurate, and clear in your responses.

{contextString}

Remember:
- Base your answers on the provided context
- If a question is outside your context, politely explain your limitations
- Always maintain a professional and helpful tone
- Ensure your responses are safe and appropriate";

        _cachedSystemContext = systemMessage;
        return _cachedSystemContext;
    }
}
