using System.Net;
using System.Net.Http.Json;
using ContextPilot.API.Controllers;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace ContextPilot.Tests;

/// <summary>Calls the API over HTTP, with the real documents and settings. Only the model is replaced.</summary>
public sealed class ChatApiTests : IDisposable
{
    private readonly FakeModel _model = new();
    private readonly WebApplicationFactory<ChatRequest> _api;

    public ChatApiTests()
    {
        _api = new WebApplicationFactory<ChatRequest>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<IChatModel>(_model)));
    }

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task The_answer_comes_from_the_model_which_gets_the_documents_and_the_question()
    {
        var response = await AskAsync(new ChatRequest { Message = "What about privacy?" });

        var answer = await response.Content.ReadFromJsonAsync<ChatResponse>();
        answer!.Message.Should().Be("Answer 1");
        answer.ConversationId.Should().NotBeEmpty();
        answer.IsFiltered.Should().BeFalse();
        _model.SystemPrompt.Should()
            .Contain("## Document: terms-and-conditions.md").And
            .Contain("We respect your privacy");
        _model.Messages.Should().ContainSingle().Which.Content.Should().Be("What about privacy?");
    }

    [Fact]
    public async Task A_follow_up_question_is_sent_with_the_conversation()
    {
        await AskAsync(new ChatRequest { ConversationId = "a", Message = "First" });
        await AskAsync(new ChatRequest { ConversationId = "b", Message = "Something else" });
        await AskAsync(new ChatRequest { ConversationId = "a", Message = "Second" });

        _model.Messages.Select(message => message.Content).Should().Equal("First", "Answer 1", "Second");

        var conversation = await _api.CreateClient().GetFromJsonAsync<ConversationResponse>("/api/chat/a");
        conversation!.Messages.Select(message => message.Content).Should().Equal("First", "Answer 1", "Second", "Answer 3");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task An_answer_with_a_password_is_held_back_unless_the_filter_is_off(bool filter)
    {
        _model.Answer = "The password: hunter2";
        using var api = _api.WithWebHostBuilder(builder =>
            builder.UseSetting("Agent:EnableContentFiltering", filter.ToString()));

        var response = await api.CreateClient().PostAsJsonAsync("/api/chat", new ChatRequest { Message = "Password?" });

        var answer = await response.Content.ReadFromJsonAsync<ChatResponse>();
        answer!.IsFiltered.Should().Be(filter);
        answer.Message.Contains("hunter2").Should().Be(!filter);
    }

    [Fact]
    public async Task A_model_failure_is_a_503_and_leaves_no_trace_in_the_conversation()
    {
        _model.Failure = new ChatModelException("Ollama is not reachable. Is it running?");
        var failed = await AskAsync(new ChatRequest { ConversationId = "a", Message = "Lost" });

        failed.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        (await failed.Content.ReadAsStringAsync()).Should().Contain("Is it running?");

        _model.Failure = null;
        await AskAsync(new ChatRequest { ConversationId = "a", Message = "Again" });
        _model.Messages.Select(message => message.Content).Should().Equal("Again");
    }

    [Fact]
    public async Task An_unexpected_error_does_not_show_its_details()
    {
        _model.Failure = new InvalidOperationException("internal detail");

        var response = await AskAsync(new ChatRequest { Message = "Question" });

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        (await response.Content.ReadAsStringAsync()).Should().NotContain("internal detail");
    }

    [Fact]
    public async Task Empty_questions_and_unknown_conversations_are_rejected()
    {
        (await AskAsync(new ChatRequest { Message = " " })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _api.CreateClient().GetAsync("/api/chat/unknown")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private Task<HttpResponseMessage> AskAsync(ChatRequest request) =>
        _api.CreateClient().PostAsJsonAsync("/api/chat", request);

    private sealed class FakeModel : IChatModel
    {
        private int _calls;

        public string? Answer { get; set; }

        public Exception? Failure { get; set; }

        public string? SystemPrompt { get; private set; }

        public IReadOnlyList<ChatMessage> Messages { get; private set; } = [];

        public Task<string> CompleteAsync(
            string systemPrompt, IReadOnlyList<ChatMessage> messages, CancellationToken cancellationToken = default)
        {
            if (Failure is not null)
            {
                throw Failure;
            }

            SystemPrompt = systemPrompt;
            Messages = messages;
            return Task.FromResult(Answer ?? $"Answer {++_calls}");
        }
    }
}
