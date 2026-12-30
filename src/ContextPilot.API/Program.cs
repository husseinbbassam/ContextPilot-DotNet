using ContextPilot.API.Middleware;
using ContextPilot.Core.Configuration;
using ContextPilot.Core.Interfaces;
using ContextPilot.Infrastructure.Services;
using Microsoft.Extensions.Options;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((_, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {CorrelationId}{NewLine}{Exception}"));

builder.Services.Configure<AgentOptions>(builder.Configuration.GetSection(AgentOptions.SectionName));
builder.Services.Configure<OllamaOptions>(builder.Configuration.GetSection(OllamaOptions.SectionName));
builder.Services.Configure<ContextOptions>(builder.Configuration.GetSection(ContextOptions.SectionName));
builder.Services.PostConfigure<ContextOptions>(options => options.ContextDirectory =
    Path.GetFullPath(options.ContextDirectory, builder.Environment.ContentRootPath));

builder.Services.AddSingleton<IContextProcessor, FileSystemContextProcessor>();
builder.Services.AddSingleton<IContextService, ContextService>();
builder.Services.AddSingleton<IContentFilter, ContentFilter>();
builder.Services.AddHttpClient<IChatModel, OllamaChatModel>((services, client) =>
{
    var ollama = services.GetRequiredService<IOptions<OllamaOptions>>().Value;
    client.BaseAddress = new Uri(ollama.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(ollama.TimeoutSeconds);
});

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Without this check the assistant would start and answer without knowing any document
var documents = app.Services.GetRequiredService<IOptions<ContextOptions>>().Value.ContextDirectory;
if (!Directory.Exists(documents))
{
    throw new InvalidOperationException($"The document folder '{documents}' does not exist. Set Context:ContextDirectory.");
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Says that the API runs. It does not check the model
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
