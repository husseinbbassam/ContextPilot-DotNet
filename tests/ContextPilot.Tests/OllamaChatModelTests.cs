using System.Net;
using System.Text;
using System.Text.Json;
using ContextPilot.Core.Configuration;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using ContextPilot.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace ContextPilot.Tests;

/// <summary>Checks the HTTP calls to Ollama with a fake server. No model is needed.</summary>
public class OllamaChatModelTests
{
    private static readonly ChatMessage[] Conversation =
    [
        new() { Role = "user", Content = "First question" },
        new() { Role = "assistant", Content = "First answer" },
        new() { Role = "user", Content = "Second question" }
    ];

    [Fact]
    public async Task It_sends_the_prompt_and_the_conversation_and_returns_the_answer()
    {
        var server = new FakeOllama(HttpStatusCode.OK,
            """{"model":"test-model","message":{"role":"assistant","content":"The answer"},"done":true}""");

        var answer = await CreateModel(server).CompleteAsync("System prompt", Conversation);

        answer.Should().Be("The answer");
        server.Path.Should().Be("/api/chat");
        var sent = JsonDocument.Parse(server.Body!).RootElement;
        sent.GetProperty("model").GetString().Should().Be("test-model");
        sent.GetProperty("stream").GetBoolean().Should().BeFalse();
        sent.GetProperty("options").GetProperty("num_ctx").GetInt32().Should().Be(4321);
        sent.GetProperty("messages").EnumerateArray()
            .Select(message => $"{message.GetProperty("role")}: {message.GetProperty("content")}")
            .Should().Equal(
                "system: System prompt",
                "user: First question",
                "assistant: First answer",
                "user: Second question");
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, """{"error":"model not found"}""", "*ollama pull test-model*")]
    [InlineData(HttpStatusCode.InternalServerError, """{"error":"out of memory"}""", "*status 500*")]
    [InlineData(HttpStatusCode.OK, """{"message":{"content":""}}""", "*empty answer*")]
    [InlineData(HttpStatusCode.OK, "not json", "*could not be read*")]
    public async Task A_useless_response_is_reported(HttpStatusCode status, string body, string message)
    {
        var ask = () => CreateModel(new FakeOllama(status, body)).CompleteAsync("System prompt", Conversation);

        await ask.Should().ThrowAsync<ChatModelException>().WithMessage(message);
    }

    [Fact]
    public async Task A_slow_model_is_reported_as_a_timeout()
    {
        var server = new FakeOllama(HttpStatusCode.OK, "{}") { Delay = TimeSpan.FromSeconds(30) };

        var ask = () => CreateModel(server, TimeSpan.FromMilliseconds(100)).CompleteAsync("System prompt", Conversation);

        await ask.Should().ThrowAsync<ChatModelException>().WithMessage("*did not answer within*");
    }

    [Fact]
    public async Task A_cancelled_request_is_not_reported_as_a_model_problem()
    {
        var server = new FakeOllama(HttpStatusCode.OK, "{}") { Delay = TimeSpan.FromSeconds(30) };
        using var cancellation = new CancellationTokenSource(100);

        var ask = () => CreateModel(server).CompleteAsync("System prompt", Conversation, cancellation.Token);

        await ask.Should().ThrowAsync<OperationCanceledException>();
    }

    private static OllamaChatModel CreateModel(FakeOllama server, TimeSpan? timeout = null) => new(
        new HttpClient(server) { BaseAddress = new Uri("http://ollama.test"), Timeout = timeout ?? TimeSpan.FromSeconds(20) },
        Options.Create(new OllamaOptions { Model = "test-model", ContextWindowTokens = 4321 }));

    private sealed class FakeOllama(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public TimeSpan Delay { get; init; }

        public string? Path { get; private set; }

        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Path = request.RequestUri!.AbsolutePath;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            await Task.Delay(Delay, cancellationToken);
            return new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }
}
