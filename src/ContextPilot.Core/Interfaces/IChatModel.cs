using ContextPilot.Core.Models;

namespace ContextPilot.Core.Interfaces;

/// <summary>
/// A language model that continues a conversation
/// </summary>
public interface IChatModel
{
    /// <param name="systemPrompt">Instructions and documents</param>
    /// <param name="messages">The conversation, ending with the new question</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <exception cref="ChatModelException">The model gave no answer</exception>
    Task<string> CompleteAsync(string systemPrompt, IReadOnlyList<ChatMessage> messages, CancellationToken cancellationToken = default);
}

/// <summary>
/// The model gave no answer. The message is written for the caller of the API
/// </summary>
public class ChatModelException(string message, Exception? innerException = null) : Exception(message, innerException);
