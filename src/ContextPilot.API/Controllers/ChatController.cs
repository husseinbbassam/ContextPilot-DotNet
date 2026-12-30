using System.ComponentModel.DataAnnotations;
using ContextPilot.Core.Configuration;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ContextPilot.API.Controllers;

/// <summary>
/// Answers questions about the documents
/// </summary>
[ApiController]
[Route("api/chat")]
public class ChatController(
    IContextService contextService,
    IChatModel chatModel,
    IContentFilter contentFilter,
    IOptions<AgentOptions> options) : ControllerBase
{
    /// <summary>
    /// Asks a question. Send the returned conversation ID again to ask a follow-up question
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ChatResponse>> AskAsync(ChatRequest request, CancellationToken cancellationToken)
    {
        var conversationId = string.IsNullOrWhiteSpace(request.ConversationId)
            ? Guid.NewGuid().ToString()
            : request.ConversationId;

        var conversation = await contextService.GetOrCreateContextAsync(conversationId, cancellationToken);
        var question = new ChatMessage { Role = "user", Content = request.Message };

        var answer = new AgentResponse
        {
            Content = await chatModel.CompleteAsync(
                conversation.SystemContext, [.. conversation.Messages, question], cancellationToken)
        };

        if (options.Value.EnableContentFiltering)
        {
            answer = await contentFilter.FilterResponseAsync(answer, cancellationToken);
        }

        // Only now: a question without an answer would confuse the model in the next round
        await contextService.AddMessageAsync(conversationId, question, cancellationToken);
        await contextService.AddMessageAsync(
            conversationId, new ChatMessage { Role = "assistant", Content = answer.Content }, cancellationToken);

        return new ChatResponse(conversationId, answer.Content, answer.IsFiltered, answer.FilterReason);
    }

    /// <summary>
    /// Returns the messages of a conversation
    /// </summary>
    [HttpGet("{conversationId}")]
    public ActionResult<ConversationResponse> GetConversation(string conversationId)
    {
        var conversation = contextService.FindContext(conversationId);
        return conversation is null
            ? NotFound()
            : new ConversationResponse(
                conversation.ConversationId, conversation.Messages, conversation.StartedAt, conversation.LastActivityAt);
    }
}

public class ChatRequest
{
    [StringLength(100)]
    public string? ConversationId { get; set; }

    [Required, StringLength(4000)]
    public string Message { get; set; } = string.Empty;
}

public record ChatResponse(string ConversationId, string Message, bool IsFiltered, string? FilterReason);

public record ConversationResponse(
    string ConversationId, IReadOnlyList<ChatMessage> Messages, DateTime StartedAt, DateTime LastActivityAt);
