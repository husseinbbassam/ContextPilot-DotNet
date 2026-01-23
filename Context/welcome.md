# Welcome to ContextPilot

This is a sample context document that demonstrates how to use ContextPilot for your own documentation.

## What is ContextPilot?

ContextPilot is a "Bring Your Own Context" (BYOC) agent for GitHub Copilot. It allows you to:

- Load your own documentation, FAQs, terms and conditions, or any text/markdown files
- Create an intelligent chatbot that answers questions based on your content
- Provide context-aware responses using the GitHub Copilot SDK

## How to Use

1. **Replace this file** with your own content in the `Context/` directory
2. **Add multiple files** - the agent will load all `.md` and `.txt` files recursively
3. **Start the API** and begin asking questions
4. **Get intelligent responses** based on your custom context

## Features

- **Clean Architecture**: Separation of concerns with Core, Infrastructure, and API layers
- **Structured Logging**: Uses Serilog with correlation IDs
- **Content Filtering**: Safety checks to prevent sensitive information leakage
- **Configuration**: Easy to configure through appsettings.json
- **Extensible**: Add your own processors and filters

## Example Questions

When you have your own content loaded, you can ask questions like:
- "What are the main features?"
- "How do I get started?"
- "What are the terms and conditions?"
- "Can you summarize the key points?"

Replace this example content with your own documentation to create a custom knowledge base!
