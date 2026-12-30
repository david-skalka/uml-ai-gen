# uml-ai-gen

UML-driven CRUD generator reference app (JHipster-style): ASP.NET Core API, Avalonia desktop client, and integration tests.

## Projects

| Project | Description |
|---------|-------------|
| `UmlAiGenApi` | REST API (SQLite, EF Core) |
| `UmlAiGen` | Avalonia desktop client (Prism, NSwag) |
| `UmlAiGenTest` | NUnit integration and E2E tests (API in-process + Avalonia headless UI) |

## UML model

Entity and action definitions live in [`todo-list.puml`](todo-list.puml).

## Requirements

- .NET 8 (desktop client)
- .NET 9 (API and tests)

## Build and test

```bash
dotnet restore UmlAiGen.sln
dotnet build UmlAiGen.sln
dotnet test UmlAiGenTest
```

## Run

```bash
dotnet run --project UmlAiGenApi
dotnet run --project UmlAiGen
```
