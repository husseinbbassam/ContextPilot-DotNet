> **Historical note.** This file was written for the first version of the project (January 2026), which had no
> language model. Large parts are out of date and the examples were not checked again. Start with the
> [README](README.md).

# Quick Start Guide

Get ContextPilot running in 5 minutes!

## Prerequisites
- .NET 10.0 SDK ([Download](https://dotnet.microsoft.com/download))
- Git
- Your favorite code editor

## Step 1: Clone the Repository
```bash
git clone https://github.com/husseinbbassam/ContextPilot-DotNet.git
cd ContextPilot-DotNet
```

## Step 2: Build the Solution
```bash
dotnet build
```

## Step 3: Run Tests (Optional)
```bash
dotnet test
```

You should see:
```
Test Run Successful.
Total tests: 21
     Passed: 21
```

## Step 4: Add Your Context

Replace the example files in the `Context/` directory with your own:

```bash
# Remove examples
rm Context/*.md

# Add your documentation
cp /path/to/your/docs/*.md Context/
```

Supported file types:
- `.md` (Markdown)
- `.txt` (Plain text)

The system will automatically:
- Recursively scan subdirectories
- Load all supported files
- Build context for the agent

## Step 5: Run the API

```bash
cd src/ContextPilot.API
dotnet run
```

The API will start at: `https://localhost:5001` (or `http://localhost:5000`)

## Step 6: Test the API

### Using curl:
```bash
# Health check
curl http://localhost:5000/health

# Send a chat message
curl -X POST http://localhost:5000/api/chat \
  -H "Content-Type: application/json" \
  -d '{"message": "What are your main features?"}'

# Get conversation history
curl http://localhost:5000/api/chat/YOUR_CONVERSATION_ID
```

### Using Swagger UI:
1. Open browser to `http://localhost:5000/swagger`
2. Try the endpoints interactively

### Using the .http file:
If you're using Visual Studio 2022 or VS Code with REST Client extension:
1. Open `src/ContextPilot.API/ContextPilot.API.http`
2. Click "Send Request" on any endpoint

## Step 7: Customize Configuration

Edit `src/ContextPilot.API/appsettings.json`:

```json
{
  "Context": {
    "ContextDirectory": "Context",           // Your context directory
    "SupportedExtensions": [".md", ".txt"],  // Supported file types
    "MaxFileSizeBytes": 5242880,             // 5 MB max file size
    "RecursiveSearch": true                  // Search subdirectories
  },
  "Agent": {
    "AgentName": "My Custom Agent",          // Your agent name
    "AgentDescription": "A helpful assistant", // Agent description
    "MaxConversationHistory": 10,            // Messages to keep
    "RequestTimeoutSeconds": 30,             // Request timeout
    "EnableContentFiltering": true           // Safety filtering
  }
}
```

## Example Conversation

**Request:**
```json
POST /api/chat
{
  "message": "What can you help me with?"
}
```

**Response:**
```json
{
  "conversationId": "abc-123",
  "message": "I can help you with questions about the documentation...",
  "isFiltered": false,
  "filterReason": null
}
```

**Follow-up:**
```json
POST /api/chat
{
  "conversationId": "abc-123",
  "message": "Tell me more about feature X"
}
```

The agent remembers the conversation context!

## Project Structure

```
ContextPilot-DotNet/
├── Context/                    # Your documentation goes here
│   ├── welcome.md
│   └── terms-and-conditions.md
├── src/
│   ├── ContextPilot.Core/     # Domain models and interfaces
│   ├── ContextPilot.Infrastructure/  # Service implementations
│   └── ContextPilot.API/      # Web API
├── tests/
│   └── ContextPilot.Tests/    # Unit tests
└── README.md
```

## Common Tasks

### Add a new file type
Edit `appsettings.json`:
```json
"SupportedExtensions": [".md", ".txt", ".pdf", ".docx"]
```

Then implement a processor for that type in the Infrastructure layer.

### Change the port
Edit `src/ContextPilot.API/Properties/launchSettings.json`:
```json
"applicationUrl": "http://localhost:YOUR_PORT"
```

### Enable HTTPS only
In `Program.cs`, uncomment:
```csharp
app.UseHttpsRedirection();
```

### Add authentication
See `DEVELOPMENT.md` for instructions on adding authentication.

## Next Steps

1. **Read the full documentation**: Check out `README.md` for detailed information
2. **Explore the architecture**: See `DEVELOPMENT.md` for architecture details
3. **Contribute**: Read `CONTRIBUTING.md` to contribute to the project
5. **Deploy**: Docker, Azure, or Kubernetes deployment guides available

## Troubleshooting

### Port already in use
```bash
# Use a different port
dotnet run --urls "http://localhost:5555"
```

### Context files not loading
- Check the `ContextDirectory` path in appsettings.json
- Ensure files have `.md` or `.txt` extensions
- Check file permissions

### Tests failing
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
dotnet test
```

## Need Help?

- 📖 Read the [README](README.md)
- 🔧 Check [DEVELOPMENT.md](DEVELOPMENT.md)
- 💬 Open an [Issue](https://github.com/husseinbbassam/ContextPilot-DotNet/issues)
- 🤝 See [CONTRIBUTING.md](CONTRIBUTING.md)

## What's Next?

Now that you have ContextPilot running:
1. Replace the example context with your own documentation
2. Test the API with your content
4. Deploy to production
5. Build amazing context-aware agents!

Happy coding! 🚀
