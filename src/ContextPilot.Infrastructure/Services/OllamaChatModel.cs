using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ContextPilot.Core.Configuration;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using Microsoft.Extensions.Options;

namespace ContextPilot.Infrastructure.Services;

/// <summary>
/// Calls a local model through the chat API of Ollama: https://docs.ollama.com/api/chat
/// </summary>
public class OllamaChatModel(HttpClient httpClient, IOptions<OllamaOptions> options) : IChatModel
{
    private readonly OllamaOptions _options = options.Value;

    /// <inheritdoc />
    public async Task<string> CompleteAsync(
        string systemPrompt,
        IReadOnlyList<ChatMessage> messages,
        CancellationToken cancellationToken = default)
    {
        var request = new
        {
            model = _options.Model,
            stream = false,
            options = new { num_ctx = _options.ContextWindowTokens },
            messages = messages
                .Select(message => new { role = message.Role, content = message.Content })
                .Prepend(new { role = "system", content = systemPrompt })
        };

        try
        {
            using var response = await httpClient.PostAsJsonAsync("/api/chat", request, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ChatModelException(
                    $"Ollama does not have the model '{_options.Model}'. Download it with: ollama pull {_options.Model}");
            }

            response.EnsureSuccessStatusCode();
            var answer = await response.Content.ReadFromJsonAsync<OllamaResponse>(cancellationToken);

            return string.IsNullOrWhiteSpace(answer?.Message?.Content)
                ? throw new ChatModelException("The model returned an empty answer.")
                : answer.Message.Content;
        }
        catch (HttpRequestException exception)
        {
            throw new ChatModelException(exception.StatusCode is { } status
                ? $"Ollama answered with status {(int)status}."
                : "Ollama is not reachable. Is it running?", exception);
        }
        catch (JsonException exception)
        {
            throw new ChatModelException("The answer of Ollama could not be read.", exception);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ChatModelException($"The model did not answer within {_options.TimeoutSeconds} seconds.", exception);
        }
    }

    private sealed record OllamaResponse(OllamaMessage? Message);

    private sealed record OllamaMessage(string? Content);
}
