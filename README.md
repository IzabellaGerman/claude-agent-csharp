# Claude Agent in C#

A minimal AI agent built from scratch in C# with the official [Anthropic SDK](https://www.nuget.org/packages/Anthropic). No agent frameworks: just the raw tool use loop.

## How it works

1. The user's question goes to Claude together with a tool description (`list_files`).
2. If Claude decides it needs the tool, it replies with `stop_reason = tool_use`.
3. The program runs the tool (a plain C# method) and sends the result back.
4. The loop repeats until Claude answers with text (`end_turn`) or hits the iteration limit (10).

## Run

```
setx ANTHROPIC_API_KEY "your-key"   # Windows; restart the terminal afterwards
dotnet run
```

## Example

```
--- Step 1: stop reason = "tool_use"
Model wants: list_files(".")
Tool result: .gitignore, ClaudeAgent.csproj, Program.cs
--- Step 2: stop reason = "end_turn"
Text: The current folder contains three files: ...
```

## Next steps

- More tools: read files, run tests
- Token usage logging
- Confirmation before risky actions

# Agent 1 (Python)
Тот же агент, что и на C#: модель сама вызывает list_files.

## Запуск
python -m venv .venv
.venv\Scripts\Activate.ps1
pip install -r requirements.txt
python agent.py