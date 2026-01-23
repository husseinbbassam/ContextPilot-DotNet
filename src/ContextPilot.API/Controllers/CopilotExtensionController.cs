using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContextPilot.API.Controllers;

/// <summary>
/// Controller for handling Copilot extension requests
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CopilotExtensionController : ControllerBase
{
    private readonly IContextService _contextService;
    private readonly IContentFilter _contentFilter;
    private readonly ILogger<CopilotExtensionController> _logger;

    public CopilotExtensionController(
        IContextService contextService,
        IContentFilter contentFilter,
        ILogger<CopilotExtensionController> logger)
    {
        _contextService = contextService ?? throw new ArgumentNullException(nameof(contextService));
        _contentFilter = contentFilter ?? throw new ArgumentNullException(nameof(contentFilter));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Main endpoint for processing chat messages
    /// </summary>
    [HttpPost("chat")]
    public async Task<IActionResult> ProcessChatAsync(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message is required" });
        }

        var conversationId = request.ConversationId ?? Guid.NewGuid().ToString();
        
        try
        {
            _logger.LogInformation("Processing chat message for conversation: {ConversationId}", conversationId);

            // Get or create conversation context
            var context = await _contextService.GetOrCreateContextAsync(conversationId, cancellationToken);

            // Add user message
            var userMessage = new ChatMessage
            {
                Role = "user",
                Content = request.Message,
                Timestamp = DateTime.UtcNow
            };
            await _contextService.AddMessageAsync(conversationId, userMessage, cancellationToken);

            // Generate response (simplified - in real implementation would call LLM)
            var responseContent = await GenerateResponseAsync(context, request.Message, cancellationToken);

            // Create agent response
            var agentResponse = new AgentResponse
            {
                Content = responseContent
            };

            // Apply content filtering
            agentResponse = await _contentFilter.FilterResponseAsync(agentResponse, cancellationToken);

            // Add assistant message to conversation
            var assistantMessage = new ChatMessage
            {
                Role = "assistant",
                Content = agentResponse.Content,
                Timestamp = DateTime.UtcNow
            };
            await _contextService.AddMessageAsync(conversationId, assistantMessage, cancellationToken);

            return Ok(new ChatResponse
            {
                ConversationId = conversationId,
                Message = agentResponse.Content,
                IsFiltered = agentResponse.IsFiltered,
                FilterReason = agentResponse.FilterReason
            });
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Request cancelled for conversation: {ConversationId}", conversationId);
            return StatusCode(499); // Client Closed Request
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing chat message for conversation: {ConversationId}", conversationId);
            throw;
        }
    }

    /// <summary>
    /// Get conversation history
    /// </summary>
    [HttpGet("conversation/{conversationId}")]
    public async Task<IActionResult> GetConversationAsync(
        string conversationId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
        {
            return BadRequest(new { error = "Conversation ID is required" });
        }

        try
        {
            var context = await _contextService.GetFullContextAsync(conversationId, cancellationToken);
            
            return Ok(new
            {
                conversationId = context.ConversationId,
                messages = context.Messages,
                startedAt = context.StartedAt,
                lastActivityAt = context.LastActivityAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving conversation: {ConversationId}", conversationId);
            throw;
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    private async Task<string> GenerateResponseAsync(
        ConversationContext context,
        string userMessage,
        CancellationToken cancellationToken)
    {
        // This is a simplified implementation
        // In a real implementation, you would:
        // 1. Call the GitHub Copilot SDK with the system context and conversation history
        // 2. Get the AI-generated response
        // 3. Return it
        
        await Task.CompletedTask; // Placeholder for async operation
        
        return $"I am {context.ConversationId}'s assistant. Based on the context provided, I can help you with questions related to the loaded documents. You asked: '{userMessage}'. This is a placeholder response. In production, this would be replaced with actual AI-generated content using the GitHub Copilot SDK.";
    }
}

/// <summary>
/// Request model for chat messages
/// </summary>
public class ChatRequest
{
    public string? ConversationId { get; set; }
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Response model for chat messages
/// </summary>
public class ChatResponse
{
    public string ConversationId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsFiltered { get; set; }
    public string? FilterReason { get; set; }
}
