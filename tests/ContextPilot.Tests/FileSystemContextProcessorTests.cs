using ContextPilot.Core.Configuration;
using ContextPilot.Core.Models;
using ContextPilot.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ContextPilot.Tests;

public class FileSystemContextProcessorTests
{
    private readonly Mock<ILogger<FileSystemContextProcessor>> _loggerMock;
    private readonly Mock<IOptions<ContextOptions>> _optionsMock;
    private readonly ContextOptions _contextOptions;

    public FileSystemContextProcessorTests()
    {
        _loggerMock = new Mock<ILogger<FileSystemContextProcessor>>();
        _contextOptions = new ContextOptions
        {
            ContextDirectory = Path.Combine(Path.GetTempPath(), "test-context-" + Guid.NewGuid()),
            SupportedExtensions = new[] { ".md", ".txt" },
            MaxFileSizeBytes = 5 * 1024 * 1024,
            RecursiveSearch = true
        };
        _optionsMock = new Mock<IOptions<ContextOptions>>();
        _optionsMock.Setup(x => x.Value).Returns(_contextOptions);
    }

    [Fact]
    public async Task LoadContextDocumentsAsync_WhenDirectoryDoesNotExist_ReturnsEmptyList()
    {
        // Arrange
        var processor = new FileSystemContextProcessor(_optionsMock.Object, _loggerMock.Object);

        // Act
        var result = await processor.LoadContextDocumentsAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task LoadContextDocumentsAsync_WhenDirectoryExists_LoadsMarkdownFiles()
    {
        // Arrange
        Directory.CreateDirectory(_contextOptions.ContextDirectory);
        var testFilePath = Path.Combine(_contextOptions.ContextDirectory, "test.md");
        await File.WriteAllTextAsync(testFilePath, "# Test Content");

        var processor = new FileSystemContextProcessor(_optionsMock.Object, _loggerMock.Object);

        try
        {
            // Act
            var result = await processor.LoadContextDocumentsAsync();

            // Assert
            result.Should().HaveCount(1);
            var doc = result.First();
            doc.FilePath.Should().Be("test.md");
            doc.Content.Should().Be("# Test Content");
            doc.FileType.Should().Be(".md");
        }
        finally
        {
            // Cleanup
            Directory.Delete(_contextOptions.ContextDirectory, true);
        }
    }

    [Fact]
    public async Task LoadContextDocumentsAsync_WhenDirectoryExists_LoadsTextFiles()
    {
        // Arrange
        Directory.CreateDirectory(_contextOptions.ContextDirectory);
        var testFilePath = Path.Combine(_contextOptions.ContextDirectory, "test.txt");
        await File.WriteAllTextAsync(testFilePath, "Test text content");

        var processor = new FileSystemContextProcessor(_optionsMock.Object, _loggerMock.Object);

        try
        {
            // Act
            var result = await processor.LoadContextDocumentsAsync();

            // Assert
            result.Should().HaveCount(1);
            var doc = result.First();
            doc.FilePath.Should().Be("test.txt");
            doc.Content.Should().Be("Test text content");
            doc.FileType.Should().Be(".txt");
        }
        finally
        {
            // Cleanup
            Directory.Delete(_contextOptions.ContextDirectory, true);
        }
    }

    [Fact]
    public async Task LoadContextDocumentsAsync_SkipsUnsupportedFileTypes()
    {
        // Arrange
        Directory.CreateDirectory(_contextOptions.ContextDirectory);
        await File.WriteAllTextAsync(Path.Combine(_contextOptions.ContextDirectory, "test.md"), "Markdown");
        await File.WriteAllTextAsync(Path.Combine(_contextOptions.ContextDirectory, "test.pdf"), "PDF");
        await File.WriteAllTextAsync(Path.Combine(_contextOptions.ContextDirectory, "test.docx"), "Word");

        var processor = new FileSystemContextProcessor(_optionsMock.Object, _loggerMock.Object);

        try
        {
            // Act
            var result = await processor.LoadContextDocumentsAsync();

            // Assert
            result.Should().HaveCount(1);
            result.First().FileType.Should().Be(".md");
        }
        finally
        {
            // Cleanup
            Directory.Delete(_contextOptions.ContextDirectory, true);
        }
    }

    [Fact]
    public async Task BuildContextStringAsync_FormatsDocumentsCorrectly()
    {
        // Arrange
        var processor = new FileSystemContextProcessor(_optionsMock.Object, _loggerMock.Object);
        var documents = new List<ContextDocument>
        {
            new ContextDocument
            {
                FilePath = "doc1.md",
                Content = "Content 1",
                FileType = ".md"
            },
            new ContextDocument
            {
                FilePath = "doc2.txt",
                Content = "Content 2",
                FileType = ".txt"
            }
        };

        // Act
        var result = await processor.BuildContextStringAsync(documents);

        // Assert
        result.Should().Contain("# Context Information");
        result.Should().Contain("## Document: doc1.md");
        result.Should().Contain("Content 1");
        result.Should().Contain("## Document: doc2.txt");
        result.Should().Contain("Content 2");
    }

    [Fact]
    public async Task BuildContextStringAsync_LeavesOutDocuments_ThatDoNotFit()
    {
        _contextOptions.MaxTotalCharacters = 200;
        var processor = new FileSystemContextProcessor(_optionsMock.Object, _loggerMock.Object);

        var result = await processor.BuildContextStringAsync(
        [
            new ContextDocument { FilePath = "long.md", Content = new string('x', 300) },
            new ContextDocument { FilePath = "short.md", Content = "Short content" }
        ]);

        result.Should().NotContain("long.md").And.Contain("Short content");
    }

    [Fact]
    public async Task LoadContextDocumentsAsync_WithCancellation_ThrowsOperationCanceledException()
    {
        // Arrange
        Directory.CreateDirectory(_contextOptions.ContextDirectory);
        await File.WriteAllTextAsync(Path.Combine(_contextOptions.ContextDirectory, "test.md"), "Test");

        var processor = new FileSystemContextProcessor(_optionsMock.Object, _loggerMock.Object);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        try
        {
            // Act & Assert
            await Assert.ThrowsAsync<OperationCanceledException>(
                () => processor.LoadContextDocumentsAsync(cts.Token));
        }
        finally
        {
            // Cleanup
            Directory.Delete(_contextOptions.ContextDirectory, true);
        }
    }
}
