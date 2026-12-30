namespace ContextPilot.Core.Configuration;

/// <summary>
/// Configuration options for the context processor
/// </summary>
public class ContextOptions
{
    /// <summary>
    /// Configuration section name
    /// </summary>
    public const string SectionName = "Context";

    /// <summary>
    /// The directory path containing context documents
    /// </summary>
    public string ContextDirectory { get; set; } = "Context";

    /// <summary>
    /// Supported file extensions
    /// </summary>
    public string[] SupportedExtensions { get; set; } = new[] { ".md", ".txt" };

    /// <summary>
    /// Maximum file size in bytes
    /// </summary>
    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024; // 5 MB

    /// <summary>
    /// Whether to recursively search subdirectories
    /// </summary>
    public bool RecursiveSearch { get; set; } = true;

    /// <summary>
    /// Maximum length of all documents together. The default is about 5000 tokens of English text,
    /// which leaves room for the conversation in <see cref="OllamaOptions.ContextWindowTokens"/>
    /// </summary>
    public int MaxTotalCharacters { get; set; } = 20_000;
}
