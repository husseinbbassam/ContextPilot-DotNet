# About ContextPilot

This is a sample document. Replace the files in the `Context` folder with your own `.md` and `.txt` files.

## What is ContextPilot?

ContextPilot is a small web API that answers questions about a folder of documents. It sends the documents and the
question to a language model that runs on your own computer with Ollama.

## Which files are read?

All `.md` and `.txt` files in the `Context` folder and its subfolders. They are read once, with the first question.
Restart the application after you change them.

## Where do the documents go?

Only to the Ollama server in the settings. By default it runs on the same computer.
