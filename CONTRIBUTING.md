# Contributing

Thanks for helping improve Investec MCP. The project is sandbox-first and remains a local, read-only MCP server.

## Before opening a change

- Search existing issues and pull requests. Backlog IDs in `GITHUB_BACKLOG.md` are planning identifiers, not GitHub issue numbers.
- For a substantial change, open a feature issue first so scope and security impact can be discussed.
- For a suspected vulnerability, follow [SECURITY.md](SECURITY.md). Do not open a public issue or pull request containing exploit details.
- The project is licensed under the [MIT License](LICENSE). Contributions are submitted under that license.

## Local development

Use the .NET SDK version pinned in `global.json`. Routine development and CI use synthetic fixtures and require no Investec credentials.

```sh
dotnet restore --locked-mode
dotnet build -c Release
dotnet test -c Release
```

The optional external sandbox smoke check is separate from routine tests. See [sandbox configuration](docs/configuration.md) and use `scripts/test-sandbox.sh` only with Investec's published sandbox credentials. Never use production credentials or commit an environment file.

## Security boundaries

Changes must preserve these project invariants:

- Keep the server local and `stdio`-only.
- Register only explicit MCP tools. Banking tools must remain read-only and must not expose payment, transfer, beneficiary, document, or generic HTTP capabilities.
- Keep OAuth and banking requests on the fixed sandbox or production Investec origins. Banking resource requests use the allowlisted GET routes.
- Request only the fixed `accounts`, `balances`, and `transactions` read scopes.
- Apply account authorization before account-specific requests; a local allowlist may only narrow bank-authorized accounts.
- Keep responses bounded and sanitized. Treat transaction descriptions as untrusted data.
- Never add credentials, bearer tokens, real banking data, or private environment files to source, fixtures, logs, issues, or CI artifacts.
- Keep routine CI synthetic and credential-free. External sandbox checks must be opt-in and report missing configuration clearly.

Payment or transfer support is outside this repository's scope and requires a separate architecture and security decision.

## Pull requests

- Use a short imperative title.
- Link the relevant backlog item or GitHub issue.
- Describe behavior and user-visible changes; call out MCP contract, permission, or data handling changes.
- Add or update synthetic tests for changed behavior and report the checks you ran.
- Keep changes focused and do not include generated banking responses or credentials.

The repository uses four-space C# indentation and the naming conventions in `AGENTS.md`. Do not claim package publication, registry installation, or client acceptance until its backlog acceptance criteria have been verified.
