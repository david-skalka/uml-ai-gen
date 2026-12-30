# Jukebox — Agent Instructions

C# style rules for this repository. Applies to Cursor and OpenCode alike.

## C# Core Style

- **Language:** Write all code, identifiers, and messages strictly in **English**.
- **No Comments:** Do not add code comments or XML docs. Code must be self-explanatory.
- **Complexity Goal:** Every user-defined method must have a **Cyclomatic Complexity of 1** for data processing.

### 1. Declarative Logic & LINQ (Complexity-1)

- **Data Transformations:** Use LINQ pipelines (Fluent Syntax) for all filtering, mapping, and data retrieval.
- **No Manual Control Flow:** In data methods, do not use `for`, `foreach`, `while`, or ternary operators.
- **Control Flow Delegation:** Delegate all branching and iteration to LINQ or framework internals.
- **Strict LINQ:** Use `.Single()` or `.First()`. Strictly avoid `OrDefault` variants.

### 2. Infrastructure & Null Safety

- **Not-Null Compliant:** Assume the entire domain is **Not-Null**. Never use nullable reference types (`?`).
- **DI & Binder Trust:** Trust that Dependency Injection and Model Binders provide valid, non-null instances.
- **Zero Guard Clauses:** Do not write `if (obj == null)`. Let the system fail naturally to provide a stack trace.

### 3. Concrete DI

- **Prefer concrete types.** Do not create `IFoo` + `Foo` for every service.
- **Register and inject concrete classes** (`ErrorHandlerService`, `MessageBus`, `CommandFactory`, `AppOverlayDialogService`, …).

### 4. Orchestration & Flow (The Exceptions)

- **Decision Making:** For state-dependent logic (e.g., property changes, dialog results, or domain events), use standard **`if`** or **`switch`** statements.
- **Simple Comparison:** Use the **`==`** operator for string comparisons. Do **not** use `string.Equals(..., StringComparison.Ordinal)`.
- **Anti-Pattern Warning:** Do NOT use LINQ (e.g., `.First(t => t.pred()).act()`) to emulate simple control flow. If the logic depends on values, use a simple `if`.
- **Readability over Purity:** The goal of "Complexity-1" applies to data transformation. For program flow control, use the most readable standard C# construct.

### 5. Data Pipeline (The Gold Standard)

```csharp
public UserResponse GetActiveUser(int id) =>
    _db.Users
        .Where(u => u.Id == id)
        .Select(u => new UserResponse(u.Name))
        .Single();
```

### Forbidden Patterns

```csharp
if (item == null) ...                              // No null checks
string.Equals(a, b, StringComparison.Ordinal)      // Use ==
public string? Name                                // No nullable types
```

## Avalonia + Prism MVVM (any Avalonia/Prism app)

Applies to any Avalonia + Prism + CommunityToolkit.Mvvm project.

### 1. Commands

- **No `[RelayCommand]` attributes.** Expose every command as a property built through the project's command factory (or `AsyncRelayCommand` wrapped by a central helper).
- **Naming:** Pass `nameof(ViewModel)` and `nameof(Command)` so logging and error handling are wired.
- **Sync vs Async:** Use the sync factory for UI state; the async factory for I/O work.
- **Loading:** Disable the global loading overlay for commands that must not show it.

```csharp
AddCommand = _commandFactory.CreateFromTask<TItem>(
    AddAsync, nameof(MyViewModel), nameof(AddCommand), false);

InitializeCommand = _commandFactory.CreateFromTask(
    InitializeCoreAsync, nameof(MyViewModel), nameof(InitializeCommand));
```

### 2. Error Handling

- **No `try-catch` in view models.** The command wrapper catches, logs, and forwards to the global error handler.
- **Fail-Fast:** A crash is the intended behavior for invalid states outside command execution. Errors are read from the stack trace.
- **Never swallow:** Do not catch and ignore. Let the wrapper / global handler deal with it.

### 3. Async Callbacks (Dialogs)

- When handling asynchronous logic inside a callback (e.g., after a dialog), route it through the command wrapper or the error handler so the safe execution context is preserved.

### 4. Property-Change Orchestration

- **Reactive subscriptions:** Use `this.WhenAnyValue(x => x.Prop).ObserveOn(AvaloniaScheduler.Instance).Subscribe(...)` and dispose with `.DisposeWith(_disposables)`.
- **Decision Making:** Inside the subscription use standard **`if`** / **`switch`** for state-dependent logic. Do not emulate flow with LINQ.

```csharp
var prev = string.Empty;
this.WhenAnyValue(x => x.SomeProperty)
    .ObserveOn(AvaloniaScheduler.Instance)
    .Subscribe(newValue =>
    {
        var oldValue = prev;
        prev = newValue;
        if (oldValue == newValue)
            return;

        if (newValue == "state")
        {
            ApplyState();
            return;
        }

        if (oldValue == "state")
            RestoreBaseState();
    }).DisposeWith(_disposables);
```

### 5. Forbidden Patterns

```csharp
[RelayCommand] private async Task Save() ...   // Use the command factory instead
try { ... } catch { ... } in a view model      // The wrapper + global error handler handle it
```

## Integration API Tests

### Scope

- Write **one test per API action** (controller method / endpoint operation).
- Cover the **happy path only**. Do not assert validation failures, unauthorized access, not-found, conflict, or other error responses.

### Arrange

- Load data **only** through `[Property("Seeder", …)]` (and identity via `[Property("MockApiUser", …)]` when the endpoint requires auth).
- **Never** arrange the database with extra HTTP calls (no create-before-update/delete via the API).
- When a test needs an existing row, take its identity from the seeder model (e.g. `new DefaultSeeder().Users.Single(…)`).

### Act & Assert

- Perform a **single** HTTP call under test (plus only what is required to read a seeded id from memory — not from another API round-trip).
- Assert success with `response.EnsureSuccessStatusCode()` (HTTP 2xx). Do not assert response body shape, counts, or error payloads.
- That is the full contract of an integration API test: seeder → call → 200-class success.
