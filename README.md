# Keycloak Tasks

A small ASP.NET Core Razor Pages task list secured by Keycloak (OpenID Connect) and stored in SQLite.

## Features

- Keycloak login with an encrypted local auth cookie
- Per-user task lists (tasks are scoped to the OIDC `sub` claim)
- Add, edit, toggle, and delete tasks
- All / Open / Done filters with counts
- Clear completed tasks
- Server-side and client-side validation
- Responsive UI with page-scoped CSS

## Project layout

```
Keycloak/
├── Data/
│   └── AppDbContext.cs          EF Core context
├── Extensions/
│   └── ClaimsPrincipalExtensions.cs
│                                 Reads user id / display name from claims
├── Models/
│   ├── TaskItem.cs              Task entity
│   ├── TaskFilter.cs            All / Active / Completed
│   └── TaskCounts.cs            Total / Active / Completed counts
├── Pages/
│   ├── Index.cshtml(.cs)        Task list page + handlers
│   ├── Index.cshtml.css         Page-scoped styles for the task list
│   └── Shared/_Layout.cshtml    Shell, nav, user chip, footer
├── Services/
│   ├── ITaskService.cs          Task operations contract
│   └── TaskService.cs           EF Core implementation
├── wwwroot/css/site.css         Global theme and shared styles
├── app.db                       The single SQLite database
├── Program.cs                   DI, auth, EF, endpoints
└── appsettings.json             Connection string + Keycloak settings
```

## How it works

1. `IndexModel` is marked `[Authorize]`.
2. An unauthenticated request is challenged by the OpenID Connect handler and sent to Keycloak.
3. Keycloak redirects back to `/signin-oidc`; ASP.NET validates the response and issues an auth cookie.
4. `IndexModel` reads the user id from the `sub` claim and asks `ITaskService` for that user's tasks.
5. Task actions (add / edit / toggle / delete / clear) go through the service, which always filters by user id.

## Configuration

`appsettings.json`:

```json
"Keycloak": {
  "Authority": "https://your-keycloak.example.com/realms/your-realm",
  "ClientId": "YOUR_CLIENT_ID",
  "ClientSecret": "YOUR_CLIENT_SECRET"
}
```

The repository contains placeholders only. For local development, keep the real realm and client
values in the .NET user-secrets store (outside the repository):

```powershell
dotnet user-secrets set "Keycloak:Authority" "https://your-keycloak.example.com/realms/your-realm"
dotnet user-secrets set "Keycloak:ClientId" "<client-id>"
dotnet user-secrets set "Keycloak:ClientSecret" "<client-secret>"
```

For deployment, provide them through environment variables
(`Keycloak__Authority`, `Keycloak__ClientId`, `Keycloak__ClientSecret`) or a proper secret store.

Keycloak client settings:

- Client authentication: on (confidential client)
- Valid redirect URI: `https://localhost:7103/signin-oidc`
- Valid post-logout redirect URI: `https://localhost:7103/`
- Web origins: `https://localhost:7103` if needed by the client

## Run

```powershell
dotnet run --launch-profile https
```

Then open <https://localhost:7103>.

## Database

The app uses one SQLite file: `app.db`. On startup `Program.cs` calls `db.Database.EnsureCreated()`,
which creates the database and schema the first time it runs.

There are no migrations. This is intentional and keeps the project simple:

- **Inspect** `app.db` with [DB Browser for SQLite](https://sqlitebrowser.org/), the VS Code SQLite
  extension, or JetBrains DataGrip.
- **Change the schema** by updating the EF model, deleting `app.db`, and restarting. The new schema
  is created automatically. Deleting `app.db` also deletes all tasks.
- **Keep existing tasks** when changing the schema? Either make the matching change manually in a
  SQLite tool, or temporarily switch back to EF migrations. For this demo, deleting and recreating
  the database is the expected workflow.

`app.db` is ignored by `.gitignore` because it is local data. Remove that line if you want to ship a
specific database file with the app.
