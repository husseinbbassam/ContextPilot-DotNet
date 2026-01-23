using ContextPilot.Core.Models;

namespace ContextPilot.Core.Interfaces;

/// <summary>
/// Interface for content filtering and safety checks
/// </summary>
public interface IContentFilter
{
    /// <summary>
    /// Checks if content is safe and appropriate
    /// </summary>
    /// <param name="content">The content to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if content is safe, false otherwise</returns>
    Task<bool> IsSafeContentAsync(string content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Filters and sanitizes the response
    /// </summary>
    /// <param name="response">The response to filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A filtered agent response</returns>
    Task<AgentResponse> FilterResponseAsync(AgentResponse response, CancellationToken cancellationToken = default);
}
