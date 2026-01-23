# ContextPilot-DotNet

The ultimate "Bring Your Own Context" (BYOC) agent scaffold for GitHub Copilot. Transform your internal docs, Terms & Conditions, and FAQs into an intelligent .NET Core chatbot in minutes using the official Copilot SDK.

## 🌟 Overview

ContextPilot-DotNet is a production-ready, senior-level .NET Core Web API implementation that enables you to create custom GitHub Copilot agents powered by your own documentation and content. Built with Clean Architecture principles, it provides a robust foundation for building context-aware AI assistants.

## 🏗️ Architecture

The solution follows **Clean Architecture** principles with clear separation of concerns:

```
ContextPilot-DotNet/
├── src/
│   ├── ContextPilot.Core/           # Domain models, interfaces, configuration
│   │   ├── Configuration/           # Options pattern configurations
│   │   ├── Interfaces/              # Service interfaces
│   │   └── Models/                  # Domain models
│   ├── ContextPilot.Infrastructure/ # Implementation of core services
│   │   └── Services/                # Context processing, filtering
│   └── ContextPilot.API/           # Web API layer
│       ├── Controllers/             # API controllers
│       └── Middleware/              # Custom middleware
├── tests/
│   └── ContextPilot.Tests/         # Unit tests with xUnit and Moq
├── Context/                         # Your custom documentation goes here
└── .github/
    └── copilot-instructions.md     # Agent persona and behavior guidelines
```

## ✨ Key Features

### 🎯 Core Capabilities
- **Clean Architecture**: Separation of concerns with Core, Infrastructure, and API layers
- **Context Ingestion Engine**: Recursively reads Markdown and text files from the Context directory
- **GitHub Copilot SDK Integration**: Ready for JSON-RPC message loop integration
- **Multi-turn Conversation Management**: Maintains conversation history and context
- **Content Safety Filtering**: Prevents sensitive information leakage

### 🛠️ Senior-Level Patterns
- **Options Pattern**: Strongly-typed configuration
- **Dependency Injection**: Full DI container support
- **Structured Logging**: Serilog with correlation IDs
- **Global Exception Handling**: Centralized error management
- **CancellationToken Support**: Proper async/await patterns throughout
- **Unit Testing**: Comprehensive test coverage with xUnit, Moq, and FluentAssertions

### 🔒 Security & Safety
- **Content Filtering**: Regex-based detection of sensitive patterns (passwords, API keys, SSN, credit cards)
- **Scope Identification**: Agent clearly identifies its knowledge boundaries
- **Safe Defaults**: Conservative filtering and validation

## 🚀 Getting Started

### Prerequisites
- .NET 10.0 SDK or later
- Visual Studio 2022, VS Code, or Rider

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/husseinbbassam/ContextPilot-DotNet.git
   cd ContextPilot-DotNet
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run tests**
   ```bash
   dotnet test
   ```

5. **Run the API**
   ```bash
   cd src/ContextPilot.API
   dotnet run
   ```

The API will start on `https://localhost:5001` (or the port specified in launchSettings.json).

## 📝 Configuration

### appsettings.json

```json
{
  "Context": {
    "ContextDirectory": "Context",
    "SupportedExtensions": [".md", ".txt"],
    "MaxFileSizeBytes": 5242880,
    "RecursiveSearch": true
  },
  "CopilotAgent": {
    "AgentName": "ContextPilot Agent",
    "AgentDescription": "A custom context-aware assistant",
    "MaxConversationHistory": 10,
    "RequestTimeoutSeconds": 30,
    "EnableContentFiltering": true
  }
}
```

### Adding Your Own Context

1. Place your documentation files (`.md` or `.txt`) in the `Context/` directory
2. The system will automatically:
   - Recursively scan the directory
   - Load all supported file types
   - Build a consolidated context for the AI
3. Files are cached on first load for performance

Example structure:
```
Context/
├── welcome.md
├── terms-and-conditions.md
├── product-docs/
│   ├── features.md
│   └── api-reference.md
└── faqs/
    └── common-questions.txt
```

## 🔌 API Endpoints

### POST /api/CopilotExtension/chat
Process a chat message with the agent.

**Request:**
```json
{
  "conversationId": "optional-conversation-id",
  "message": "What are your main features?"
}
```

**Response:**
```json
{
  "conversationId": "unique-conversation-id",
  "message": "Based on the ContextPilot documentation...",
  "isFiltered": false,
  "filterReason": null
}
```

### GET /api/CopilotExtension/conversation/{conversationId}
Retrieve conversation history.

### GET /api/CopilotExtension/health
Health check endpoint.

### GET /health
Root health check endpoint.

## 🧪 Testing

The solution includes comprehensive unit tests covering:
- Context processor functionality
- Conversation management
- Content filtering
- Edge cases and error handling

Run tests:
```bash
dotnet test --verbosity normal
```

All 21 tests should pass:
- ✅ FileSystemContextProcessorTests (7 tests)
- ✅ ContextServiceTests (6 tests)
- ✅ ContentFilterTests (8 tests)

## 🏛️ Architecture Details

### Core Layer
- **Models**: `ContextDocument`, `ChatMessage`, `ConversationContext`, `AgentResponse`
- **Interfaces**: `IContextProcessor`, `IContextService`, `IContentFilter`
- **Configuration**: `ContextOptions`, `CopilotAgentOptions`

### Infrastructure Layer
- **FileSystemContextProcessor**: Loads and processes context documents
- **ContextService**: Manages conversation state and context
- **ContentFilter**: Safety checks and content validation

### API Layer
- **CopilotExtensionController**: Main chat processing endpoint
- **GlobalExceptionHandlingMiddleware**: Centralized error handling
- **CorrelationIdMiddleware**: Request tracking

## 📊 Logging

The application uses Serilog for structured logging with:
- Console sink with custom formatting
- Correlation ID enrichment
- Log level configuration per namespace
- Exception tracking

Example log output:
```
[18:30:45 INF] Starting ContextPilot API
[18:30:46 INF] Loading context documents from: /app/Context
[18:30:46 INF] Found 2 context files
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License.

## 🙏 Acknowledgments

- Built with the GitHub Copilot SDK
- Follows Microsoft's recommended .NET practices
- Inspired by Clean Architecture principles

## 🔗 Resources

- [GitHub Copilot SDK Documentation](https://github.com/features/copilot)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [.NET Best Practices](https://docs.microsoft.com/en-us/dotnet/standard/design-guidelines/)

## 📞 Support

For issues, questions, or contributions, please open an issue on GitHub.

---

**Built with ❤️ using .NET and Clean Architecture principles**

