namespace ContextPilot.Core.Models;

/// <summary>
/// Represents the context for a conversation
/// </summary>
public class ConversationContext
{
    /// <summary>
    /// Unique identifier for the conversation
    /// </summary>
    public string ConversationId { get; set; } = string.Empty;

    /// <summary>
    /// The system context injected from the Context directory
    /// </summary>
    public string SystemContext { get; set; } = string.Empty;

    /// <summary>
    /// List of messages in the conversation
    /// </summary>
    public List<ChatMessage> Messages { get; set; } = new();

    /// <summary>
    /// When the conversation started
    /// </summary>
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last activity timestamp
    /// </summary>
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
}
