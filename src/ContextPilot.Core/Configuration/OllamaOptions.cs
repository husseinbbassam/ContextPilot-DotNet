namespace ContextPilot.Core.Configuration;

/// <summary>
/// Settings of the local model
/// </summary>
public class OllamaOptions
{
    public const string SectionName = "Ollama";

    public string BaseUrl { get; set; } = "http://127.0.0.1:11434";

    public string Model { get; set; } = "llama3.2";

    /// <summary>
    /// A local model can be slow, above all for the first answer after it was loaded
    /// </summary>
    public int TimeoutSeconds { get; set; } = 120;

    /// <summary>
    /// Size of the model's context window in tokens. Ollama cuts off longer prompts without an error,
    /// so this must have room for the documents (see <see cref="ContextOptions.MaxTotalCharacters"/>)
    /// </summary>
    public int ContextWindowTokens { get; set; } = 8192;
}
