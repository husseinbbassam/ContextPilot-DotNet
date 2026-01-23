using ContextPilot.Core.Models;

namespace ContextPilot.Core.Interfaces;

/// <summary>
/// Interface for processing and loading context documents
/// </summary>
public interface IContextProcessor
{
    /// <summary>
    /// Loads all documents from the context directory
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of context documents</returns>
    Task<IEnumerable<ContextDocument>> LoadContextDocumentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds a formatted context string from documents
    /// </summary>
    /// <param name="documents">The documents to format</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A formatted context string</returns>
    Task<string> BuildContextStringAsync(IEnumerable<ContextDocument> documents, CancellationToken cancellationToken = default);
}
