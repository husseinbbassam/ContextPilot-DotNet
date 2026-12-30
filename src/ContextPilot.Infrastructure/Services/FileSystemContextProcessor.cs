using ContextPilot.Core.Configuration;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ContextPilot.Infrastructure.Services;

/// <summary>
/// Implementation of context processor that loads documents from the file system
/// </summary>
public class FileSystemContextProcessor : IContextProcessor
{
    private readonly ContextOptions _options;
    private readonly ILogger<FileSystemContextProcessor> _logger;

    public FileSystemContextProcessor(
        IOptions<ContextOptions> options,
        ILogger<FileSystemContextProcessor> logger)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ContextDocument>> LoadContextDocumentsAsync(CancellationToken cancellationToken = default)
    {
        var documents = new List<ContextDocument>();
        var contextPath = Path.GetFullPath(_options.ContextDirectory);

        if (!Directory.Exists(contextPath))
        {
            _logger.LogWarning("Context directory does not exist: {ContextPath}", contextPath);
            return documents;
        }

        _logger.LogInformation("Loading context documents from: {ContextPath}", contextPath);

        var searchOption = _options.RecursiveSearch 
            ? SearchOption.AllDirectories 
            : SearchOption.TopDirectoryOnly;

        var files = Directory.GetFiles(contextPath, "*.*", searchOption)
            .Where(f => _options.SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Order(StringComparer.Ordinal)
            .ToList();

        _logger.LogInformation("Found {FileCount} context files", files.Count);

        foreach (var filePath in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var fileInfo = new FileInfo(filePath);
                
                if (fileInfo.Length > _options.MaxFileSizeBytes)
                {
                    _logger.LogWarning("Skipping file {FilePath} - exceeds max size", filePath);
                    continue;
                }

                var content = await File.ReadAllTextAsync(filePath, cancellationToken);
                var relativePath = Path.GetRelativePath(contextPath, filePath);

                documents.Add(new ContextDocument
                {
                    FilePath = relativePath,
                    Content = content,
                    FileType = fileInfo.Extension,
                    LastModified = fileInfo.LastWriteTimeUtc,
                    SizeInBytes = fileInfo.Length
                });

                _logger.LogDebug("Loaded document: {FilePath}", relativePath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogError(ex, "Error loading file: {FilePath}", filePath);
            }
        }

        return documents;
    }

    /// <inheritdoc />
    public Task<string> BuildContextStringAsync(IEnumerable<ContextDocument> documents, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var contextBuilder = new System.Text.StringBuilder();
        contextBuilder.AppendLine("# Context Information");
        contextBuilder.AppendLine();

        foreach (var doc in documents)
        {
            // Ollama cuts off a prompt that is too long without an error, so leave out whole documents and say it
            if (contextBuilder.Length + doc.Content.Length > _options.MaxTotalCharacters)
            {
                _logger.LogWarning(
                    "{FilePath} is left out, because the documents are longer than {Limit} characters together",
                    doc.FilePath, _options.MaxTotalCharacters);
                continue;
            }

            contextBuilder.AppendLine($"## Document: {doc.FilePath}");
            contextBuilder.AppendLine();
            contextBuilder.AppendLine(doc.Content);
            contextBuilder.AppendLine();
            contextBuilder.AppendLine("---");
            contextBuilder.AppendLine();
        }

        return Task.FromResult(contextBuilder.ToString());
    }
}
