namespace ContextPilot.Core.Models;

/// <summary>
/// Represents a response from the agent
/// </summary>
public class AgentResponse
{
    /// <summary>
    /// The response content
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Whether the response passed content filtering
    /// </summary>
    public bool IsFiltered { get; set; }

    /// <summary>
    /// The reason for filtering if IsFiltered is true
    /// </summary>
    public string? FilterReason { get; set; }

    /// <summary>
    /// Metadata about the response
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}
