using ContextPilot.Core.Models;

namespace ContextPilot.Core.Interfaces;

/// <summary>
/// Interface for managing conversation context and state
/// </summary>
public interface IContextService
{
    /// <summary>
    /// Gets or creates a conversation context
    /// </summary>
    /// <param name="conversationId">The conversation identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The conversation context</returns>
    Task<ConversationContext> GetOrCreateContextAsync(string conversationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a message to the conversation
    /// </summary>
    /// <param name="conversationId">The conversation identifier</param>
    /// <param name="message">The message to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddMessageAsync(string conversationId, ChatMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the full context for a conversation including system messages
    /// </summary>
    /// <param name="conversationId">The conversation identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The complete conversation context</returns>
    Task<ConversationContext> GetFullContextAsync(string conversationId, CancellationToken cancellationToken = default);
}
