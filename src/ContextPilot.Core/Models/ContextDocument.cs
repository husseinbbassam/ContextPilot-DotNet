namespace ContextPilot.Core.Models;

/// <summary>
/// Represents a document loaded from the context directory
/// </summary>
public class ContextDocument
{
    /// <summary>
    /// The file path of the document relative to the context root
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// The content of the document
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// The file type/extension
    /// </summary>
    public string FileType { get; set; } = string.Empty;

    /// <summary>
    /// When the document was last modified
    /// </summary>
    public DateTime LastModified { get; set; }

    /// <summary>
    /// Size of the document in bytes
    /// </summary>
    public long SizeInBytes { get; set; }
}
