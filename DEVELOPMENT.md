# ContextPilot Development Guide

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Extending the Solution](#extending-the-solution)
3. [Adding GitHub Copilot SDK Integration](#adding-github-copilot-sdk-integration)
4. [Deployment Guide](#deployment-guide)
5. [Best Practices](#best-practices)

## Architecture Overview

### Layer Responsibilities

#### Core Layer (`ContextPilot.Core`)
- **Purpose**: Domain logic and abstractions
- **Contains**: Interfaces, Models, Configuration classes
- **Dependencies**: None (Pure C#)
- **Key Principle**: No dependencies on external frameworks

#### Infrastructure Layer (`ContextPilot.Infrastructure`)
- **Purpose**: Implementation of core interfaces
- **Contains**: Services, Data access, External integrations
- **Dependencies**: Core, Microsoft.Extensions.*
- **Key Services**:
  - `FileSystemContextProcessor`: Loads context from files
  - `ContextService`: Manages conversation state
  - `ContentFilter`: Safety and security checks

#### API Layer (`ContextPilot.API`)
- **Purpose**: HTTP endpoints and middleware
- **Contains**: Controllers, Middleware, Startup configuration
- **Dependencies**: Core, Infrastructure, ASP.NET Core
- **Key Components**:
  - `CopilotExtensionController`: Main API endpoints
  - `GlobalExceptionHandlingMiddleware`: Error handling
  - `CorrelationIdMiddleware`: Request tracking

## Extending the Solution

### Adding New Context Sources

To add support for additional file types or context sources:

1. **Extend `IContextProcessor` interface** (if needed):
```csharp
public interface IContextProcessor
{
    Task<IEnumerable<ContextDocument>> LoadContextDocumentsAsync(
        CancellationToken cancellationToken = default);
    
    // Add new method for your source
    Task<IEnumerable<ContextDocument>> LoadFromDatabaseAsync(
        CancellationToken cancellationToken = default);
}
```

2. **Create a new processor**:
```csharp
public class DatabaseContextProcessor : IContextProcessor
{
    private readonly IDbConnection _connection;
    private readonly ILogger<DatabaseContextProcessor> _logger;

    public async Task<IEnumerable<ContextDocument>> LoadContextDocumentsAsync(
        CancellationToken cancellationToken = default)
    {
        // Implementation
    }
}
```

3. **Register in DI container** (`Program.cs`):
```csharp
builder.Services.AddSingleton<IContextProcessor, DatabaseContextProcessor>();
```

### Adding Vector Search

To implement semantic search for better context retrieval:

1. **Install vector database package**:
```bash
dotnet add package Qdrant.Client
# or
dotnet add package Pinecone.Client
```

2. **Create vector service interface**:
```csharp
public interface IVectorSearchService
{
    Task<IEnumerable<ContextDocument>> SearchSimilarAsync(
        string query, 
        int topK = 5,
        CancellationToken cancellationToken = default);
}
```

3. **Implement the service**:
```csharp
public class QdrantVectorSearchService : IVectorSearchService
{
    // Implementation using embeddings
}
```

### Customizing Content Filtering

To add custom safety rules:

1. **Update `ContentFilter` class**:
```csharp
private static readonly string[] _customPatterns = new[]
{
    @"\b(your|custom|pattern)\b",
    // Add your patterns
};
```

2. **Or create a new filter**:
```csharp
public class CustomContentFilter : IContentFilter
{
    public async Task<bool> IsSafeContentAsync(
        string content, 
        CancellationToken cancellationToken = default)
    {
        // Your custom logic
        return await Task.FromResult(true);
    }
}
```

## Adding GitHub Copilot SDK Integration

### Step 1: Install GitHub Copilot SDK
```bash
dotnet add src/ContextPilot.API/ContextPilot.API.csproj package GitHub.Copilot.SDK
```

### Step 2: Create Copilot Agent Handler

Create `CopilotAgentHandler.cs`:

```csharp
using GitHub.Copilot.SDK;
using ContextPilot.Core.Interfaces;
using ContextPilot.Core.Models;

namespace ContextPilot.Infrastructure.Copilot;

public class CopilotAgentHandler : ICopilotAgentHandler
{
    private readonly IContextService _contextService;
    private readonly IContentFilter _contentFilter;
    private readonly ILogger<CopilotAgentHandler> _logger;

    public CopilotAgentHandler(
        IContextService contextService,
        IContentFilter contentFilter,
        ILogger<CopilotAgentHandler> logger)
    {
        _contextService = contextService;
        _contentFilter = contentFilter;
        _logger = logger;
    }

    public async Task<CopilotResponse> HandleRequestAsync(
        CopilotRequest request,
        CancellationToken cancellationToken)
    {
        var conversationId = request.ConversationId ?? Guid.NewGuid().ToString();
        
        // Get conversation context
        var context = await _contextService.GetOrCreateContextAsync(
            conversationId, 
            cancellationToken);

        // Build messages for LLM
        var messages = new List<CopilotMessage>
        {
            new CopilotMessage 
            { 
                Role = "system", 
                Content = context.SystemContext 
            }
        };

        messages.AddRange(context.Messages.Select(m => new CopilotMessage
        {
            Role = m.Role,
            Content = m.Content
        }));

        messages.Add(new CopilotMessage
        {
            Role = "user",
            Content = request.Message
        });

        // Call Copilot LLM (implementation depends on SDK)
        var llmResponse = await CallCopilotLLMAsync(messages, cancellationToken);

        // Apply content filtering
        var filteredResponse = await _contentFilter.FilterResponseAsync(
            new AgentResponse { Content = llmResponse },
            cancellationToken);

        // Save to conversation
        await _contextService.AddMessageAsync(
            conversationId,
            new ChatMessage 
            { 
                Role = "user", 
                Content = request.Message 
            },
            cancellationToken);

        await _contextService.AddMessageAsync(
            conversationId,
            new ChatMessage 
            { 
                Role = "assistant", 
                Content = filteredResponse.Content 
            },
            cancellationToken);

        return new CopilotResponse
        {
            ConversationId = conversationId,
            Message = filteredResponse.Content,
            IsFiltered = filteredResponse.IsFiltered
        };
    }

    private async Task<string> CallCopilotLLMAsync(
        List<CopilotMessage> messages,
        CancellationToken cancellationToken)
    {
        // Implement actual SDK call here
        // This is a placeholder
        await Task.CompletedTask;
        return "Response from Copilot LLM";
    }
}
```

### Step 3: Register the Handler

In `Program.cs`:
```csharp
builder.Services.AddSingleton<ICopilotAgentHandler, CopilotAgentHandler>();
```

### Step 4: Add Copilot Endpoint

Create a new controller or add to existing:
```csharp
[HttpPost("copilot")]
public async Task<IActionResult> ProcessCopilotRequestAsync(
    [FromBody] CopilotRequest request,
    CancellationToken cancellationToken)
{
    var handler = HttpContext.RequestServices
        .GetRequiredService<ICopilotAgentHandler>();
    
    var response = await handler.HandleRequestAsync(request, cancellationToken);
    return Ok(response);
}
```

## Deployment Guide

### Docker Deployment

1. **Create Dockerfile**:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/ContextPilot.API/ContextPilot.API.csproj", "src/ContextPilot.API/"]
COPY ["src/ContextPilot.Core/ContextPilot.Core.csproj", "src/ContextPilot.Core/"]
COPY ["src/ContextPilot.Infrastructure/ContextPilot.Infrastructure.csproj", "src/ContextPilot.Infrastructure/"]
RUN dotnet restore "src/ContextPilot.API/ContextPilot.API.csproj"
COPY . .
WORKDIR "/src/src/ContextPilot.API"
RUN dotnet build "ContextPilot.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ContextPilot.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY Context/ /app/Context/
ENTRYPOINT ["dotnet", "ContextPilot.API.dll"]
```

2. **Build and run**:
```bash
docker build -t contextpilot .
docker run -p 8080:80 contextpilot
```

### Azure App Service

1. **Create App Service**:
```bash
az webapp create \
  --resource-group myResourceGroup \
  --plan myAppServicePlan \
  --name contextpilot-api \
  --runtime "DOTNET|10.0"
```

2. **Deploy**:
```bash
dotnet publish -c Release
cd src/ContextPilot.API/bin/Release/net10.0/publish
zip -r deploy.zip .
az webapp deployment source config-zip \
  --resource-group myResourceGroup \
  --name contextpilot-api \
  --src deploy.zip
```

### Kubernetes

See `k8s/` directory for Kubernetes manifests (to be created).

## Best Practices

### 1. Security
- Always validate input
- Use HTTPS in production
- Rotate API keys regularly
- Implement rate limiting
- Use Azure Key Vault for secrets

### 2. Performance
- Cache context documents
- Use async/await throughout
- Implement connection pooling for databases
- Consider Redis for distributed caching
- Monitor with Application Insights

### 3. Logging
- Use structured logging (Serilog)
- Include correlation IDs
- Log at appropriate levels
- Don't log sensitive data
- Use log aggregation (e.g., ELK stack)

### 4. Testing
- Write unit tests for all business logic
- Use integration tests for APIs
- Mock external dependencies
- Test error scenarios
- Aim for >80% code coverage

### 5. Monitoring
- Set up health checks
- Monitor API response times
- Track error rates
- Set up alerts
- Use distributed tracing

## Common Patterns

### Pattern: Retry Logic
```csharp
public async Task<T> ExecuteWithRetryAsync<T>(
    Func<Task<T>> operation,
    int maxRetries = 3)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            return await operation();
        }
        catch (Exception ex) when (i < maxRetries - 1)
        {
            _logger.LogWarning(ex, "Retry {Attempt} of {MaxRetries}", i + 1, maxRetries);
            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, i)));
        }
    }
    throw new Exception("Max retries exceeded");
}
```

### Pattern: Circuit Breaker
```csharp
// Using Polly
var circuitBreakerPolicy = Policy
    .Handle<HttpRequestException>()
    .CircuitBreakerAsync(
        exceptionsAllowedBeforeBreaking: 3,
        durationOfBreak: TimeSpan.FromSeconds(30)
    );
```

## Troubleshooting

### Issue: High Memory Usage
- Check for memory leaks in conversation storage
- Implement conversation cleanup/expiration
- Use weak references where appropriate

### Issue: Slow Response Times
- Enable response caching
- Optimize context loading
- Use pagination for large contexts
- Consider CDN for static content

### Issue: Build Failures
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Restore packages: `dotnet restore`
- Check .NET SDK version

## Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [GitHub Copilot SDK](https://github.com/features/copilot)
- [Serilog Best Practices](https://github.com/serilog/serilog/wiki/Best-Practices)
