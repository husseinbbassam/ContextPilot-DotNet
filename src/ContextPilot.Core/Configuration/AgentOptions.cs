namespace ContextPilot.Core.Configuration;

/// <summary>
/// Settings of the assistant
/// </summary>
public class AgentOptions
{
    public const string SectionName = "Agent";

    /// <summary>
    /// Name of the assistant, used in the system prompt
    /// </summary>
    public string AgentName { get; set; } = "ContextPilot";

    /// <summary>
    /// Description of the assistant, used in the system prompt
    /// </summary>
    public string AgentDescription { get; set; } = "an assistant that answers questions about the documents below";

    /// <summary>
    /// Number of messages of a conversation that are kept and sent to the model
    /// </summary>
    public int MaxConversationHistory { get; set; } = 10;

    /// <summary>
    /// Number of conversations kept in memory. The one that was not used for the longest time is dropped first
    /// </summary>
    public int MaxConversations { get; set; } = 1000;

    /// <summary>
    /// Whether to hold back answers that look like they contain a password, key, card or social security number
    /// </summary>
    public bool EnableContentFiltering { get; set; } = true;
}
