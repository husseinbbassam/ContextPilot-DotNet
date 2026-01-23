namespace ContextPilot.Core.Configuration;

/// <summary>
/// Configuration options for the Copilot agent
/// </summary>
public class CopilotAgentOptions
{
    /// <summary>
    /// Configuration section name
    /// </summary>
    public const string SectionName = "CopilotAgent";

    /// <summary>
    /// The agent's identity/name
    /// </summary>
    public string AgentName { get; set; } = "ContextPilot Agent";

    /// <summary>
    /// The agent's description
    /// </summary>
    public string AgentDescription { get; set; } = "A custom context-aware agent";

    /// <summary>
    /// Maximum number of messages to keep in conversation history
    /// </summary>
    public int MaxConversationHistory { get; set; } = 10;

    /// <summary>
    /// Timeout for processing requests in seconds
    /// </summary>
    public int RequestTimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Whether to enable content filtering
    /// </summary>
    public bool EnableContentFiltering { get; set; } = true;
}
