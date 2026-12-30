# ContextPilot

[![CI](https://github.com/husseinbbassam/ContextPilot-DotNet/actions/workflows/ci.yml/badge.svg)](https://github.com/husseinbbassam/ContextPilot-DotNet/actions/workflows/ci.yml)

A small .NET 10 web API that answers questions about a folder of documents. It uses a language model that runs on your
own computer with [Ollama](https://ollama.com), so it needs no account and no API key, and the documents are not sent
to an outside service.

Every question is sent to the model together with the text of all documents and the last messages of the conversation.
There is no search step and no vector database, so it suits a few pages of text, not a large collection.

> **Not yet tested with a real model.** The API was run against a stand-in for Ollama's chat API, and the automated tests
> replace the model. How good the answers are has not been checked.

## Run it

You need the .NET 10 SDK and Ollama. The default model is a download of about 2 GB.

```bash
ollama pull llama3.2
dotnet run --project src/ContextPilot.API
```

```bash
curl -X POST http://localhost:5111/api/chat \
  -H "Content-Type: application/json" \
  -d '{"conversationId": "demo", "message": "May I use the service for commercial purposes?"}'
```

```json
{ "conversationId": "demo", "message": "<the answer of the model>", "isFiltered": false, "filterReason": null }
```

Send the same `conversationId` again to ask a follow-up question. To use your own documents, replace the `.md` and
`.txt` files in [`Context`](Context) and restart the API.

| Request | What it does |
|---|---|
| `POST /api/chat` | Asks a question. Returns 503 with a reason if the model gives no answer. |
| `GET /api/chat/{conversationId}` | Returns the messages of a conversation |
| `GET /health` | Says that the API runs. It does not check the model. |
| `/swagger` | Lets you try the API in a browser, in development only |

## How it works

```
POST /api/chat ─► ChatController ─► IContextService   documents and conversation
                         │
                         ├────────► IChatModel        OllamaChatModel calls POST /api/chat of Ollama
                         │
                         └────────► IContentFilter    holds back answers that look like secrets
```

`IChatModel` has one method. Implement it to use another model.

| Project | Contents |
|---|---|
| `ContextPilot.Core` | Interfaces, models and settings |
| `ContextPilot.Infrastructure` | Reading documents, conversations, the filter and the Ollama client |
| `ContextPilot.API` | The web API |

## Settings

In [`appsettings.json`](src/ContextPilot.API/appsettings.json). The most useful ones:

| Setting | Default | Meaning |
|---|---|---|
| `Ollama:Model` | `llama3.2` | Any chat model that Ollama has |
| `Ollama:TimeoutSeconds` | 120 | The first answer is slow, because the model has to be loaded |
| `Ollama:ContextWindowTokens` | 8192 | How much text the model can read at once |
| `Context:MaxTotalCharacters` | 20000 | Documents that do not fit are left out, with a warning in the log |
| `Agent:MaxConversationHistory` | 10 | Messages that are kept and sent for each conversation |
| `Agent:EnableContentFiltering` | true | Turns the filter on or off |

If you raise the character limit, raise the context window too. Ollama cuts off a prompt that is too long, without
an error.

## Tests

```bash
dotnet test
```

The tests need no model. They call the API with the sample documents and a fake model, and check the requests to Ollama
with a fake server.

## Limits

- The model can be wrong or invent things. The instructions tell it to answer only from the documents, but nothing
  enforces that.
- The filter is a short list of text patterns, such as `password:` or a 16-digit number. It misses many secrets and
  sometimes holds back harmless answers. Do not put secrets into the documents.
- Conversations are kept in memory only, and are lost on a restart.
- There is no login. Anyone who knows a conversation ID can read that conversation.
- Answers are returned when they are complete, not word by word.

## License

[MIT](LICENSE)
