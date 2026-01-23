using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace ContextPilot.Infrastructure.Services;

/// <summary>
/// Content filter implementation for safety checks
/// </summary>
public class ContentFilter : IContentFilter
{
    private readonly ILogger<ContentFilter> _logger;
    private static readonly string[] _unsafePatterns = new[]
    {
        @"\b(password|secret|api[_-]?key|token|credential)\s*[:=]",
        @"\b\d{3}-\d{2}-\d{4}\b", // SSN pattern
        @"\b\d{16}\b", // Credit card pattern
    };

    public ContentFilter(ILogger<ContentFilter> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public Task<bool> IsSafeContentAsync(string content, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Task.FromResult(true);
        }

        // Check for potentially unsafe patterns
        foreach (var pattern in _unsafePatterns)
        {
            if (Regex.IsMatch(content, pattern, RegexOptions.IgnoreCase))
            {
                _logger.LogWarning("Detected potentially unsafe content pattern: {Pattern}", pattern);
                return Task.FromResult(false);
            }
        }

        return Task.FromResult(true);
    }

    /// <inheritdoc />
    public async Task<AgentResponse> FilterResponseAsync(AgentResponse response, CancellationToken cancellationToken = default)
    {
        if (response == null)
        {
            throw new ArgumentNullException(nameof(response));
        }

        var isSafe = await IsSafeContentAsync(response.Content, cancellationToken);
        
        if (!isSafe)
        {
            _logger.LogWarning("Response content failed safety check");
            response.IsFiltered = true;
            response.FilterReason = "Content contains potentially sensitive information";
            response.Content = "I apologize, but I cannot provide that response as it may contain sensitive information. Please rephrase your question.";
        }

        return response;
    }
}
