# GenAI Tool Usage

## Tools Used

- **Claude Code (Anthropic)** — AI-assisted code generation and architectural planning

## How It Was Used

I used Claude Code as a pair-programming assistant throughout the development process:

1. **Architecture planning** — Discussed the Clean Architecture layout, layer responsibilities, and dependency direction before writing any code
2. **Scaffolding** — Generated the initial solution structure, project references, and NuGet package configurations
3. **Domain modeling** — Collaborated on entity design decisions like factory methods, private setters, and the `TaskItem` naming choice to avoid `System.Threading.Tasks.Task` collision
4. **Test-driven development** — Generated test cases alongside production code, following red-green-refactor for domain and application layers
5. **Infrastructure implementation** — Built raw ADO.NET repositories with parameterized queries, database initialization, and in-memory SQLite test fixtures
6. **Frontend development** — Scaffolded the React + TypeScript project with CSS Modules, auth context, and CRUD components
7. **Code review** — Used it to catch potential issues like SQL injection, improper error handling, and test isolation problems

## What I Changed

- Reviewed and adjusted all generated code for consistency with my coding style
- Made architectural decisions (validation strategy, error mapping, test structure) based on my own experience
- Refactored generated components to use CSS Modules instead of inline styles
- Ensured all repository queries use parameterized values and proper connection management

## Prompting Approach

I gave high-level instructions describing the feature or layer to implement, along with specific constraints (no Entity Framework, no Dapper, no MediatR, raw ADO.NET only). The AI generated code that I then reviewed, tested, and integrated incrementally.
