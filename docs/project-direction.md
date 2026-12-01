# Project direction

Investec MCP is an open-source, sandbox-first MCP server. The project should feel like an installable local plugin: a user installs a published package, chooses the Investec sandbox or production environment, supplies that environment's credentials through a secret-aware configuration prompt, and receives the same three read-only banking tools in either environment.

The repository is intended to be useful beyond its original maintainer. Users should be able to run the published server without building it, contributors should be able to test routine changes without banking credentials, and forks should be able to add their own read-only behavior without weakening the security boundary.

## Intended user experience

```text
MCP client
    | installs and launches a local stdio package
    v
Investec MCP
    | exchanges client credentials for a short-lived bearer token
    v
Investec sandbox or production API
```

The installation and banking authentication layers are separate:

1. The MCP client installs a versioned local package and launches it over `stdio`.
2. The user explicitly chooses `sandbox` or `production`.
3. The client or local configuration flow requests the Investec client ID, client secret, and API key as secrets.
4. The server requests only the fixed read scopes, obtains and refreshes the bearer token, discovers authorized accounts, and exposes the three read tools.

Users do not paste bearer tokens into MCP configuration. The server owns token acquisition, expiry, refresh, and redaction. Sandbox and production use the same tool and authentication behavior; only the fixed Investec origin and the supplied credentials differ.

## Sandbox first

The Investec mock sandbox is the primary onboarding and contribution environment. It lets a user validate installation, authentication, discovery, and calls without an Investec account or real financial data. The documented first-run path should be:

1. Install the published MCP package.
2. Select the sandbox environment.
3. Enter Investec's published sandbox client ID, client secret, and API key.
4. Run a connection check.
5. Discover exactly `get_accounts`, `get_account_balance`, and `get_account_transactions`.
6. Call the three tools against mock data.

Routine CI remains credential-free and deterministic with synthetic fixtures. A sandbox smoke test is an explicit external integration check: it must report clearly when credentials are missing, must never persist returned payloads, and must not gate unrelated pull requests on sandbox availability.

## Production use

Production uses the same local server and token flow. The user selects production and supplies credentials from an Investec Direct API connection restricted to the intended accounts and the three read permissions. Production access is optional for contributors and is not a prerequisite for participating in the project.

The local package model keeps banking credentials on the user's machine. A future shared remote connector would introduce multi-tenancy, remote MCP authorization, encrypted credential storage, consent, retention, and potential third-party banking approval. Treat that as a separate architecture and security project rather than an extension of the local `stdio` server.

## Distribution direction

The first public distribution target is a versioned OCI image in GitHub Container Registry with a `server.json` entry in the official MCP Registry. The release workflow and a manifest for the planned `v0.2.0` package are prepared; neither the image nor Registry listing is published yet. The manifest describes the `stdio` transport and requests:

- `INVESTEC_API_ENVIRONMENT`, with explicit `sandbox` and `production` choices;
- `INVESTEC_CLIENT_ID`, marked required and secret;
- `INVESTEC_CLIENT_SECRET`, marked required and secret;
- `INVESTEC_API_KEY`, marked required and secret; and
- `INVESTEC_ALLOWED_ACCOUNT_IDS`, optional and restrictive only.

The approved read scopes should become an application invariant rather than a value ordinary users must type. Clients without registry-driven configuration retain a documented private environment-file fallback. Later releases may add self-contained binaries or an MCP bundle for a no-Docker desktop installation.

## Open-source contribution model

The repository now uses the MIT License and has contribution and conduct guidance, a vulnerability-reporting policy, issue forms, and a pull-request template. GitHub's repository status API confirmed private vulnerability reporting enabled on 2026-12-01. Versioned public releases and protected required CI remain repository-level work. Contributor documentation must explain how to add or change behavior while preserving these invariants:

- read-only MCP tools and explicit registration;
- no generic HTTP method or arbitrary URL capability;
- fixed Investec sandbox and production origins;
- no credentials, tokens, or real banking payloads in source, fixtures, logs, issues, or CI;
- synthetic tests for normal pull requests and opt-in sandbox checks for external integration; and
- bounded, sanitized tool output with authorization before account-specific requests.

Forks may deliberately choose a different scope, but this upstream project remains read-only by construction. Payment and transfer capabilities will not be accepted as incidental additions to the existing gateway or tool set.

## Roadmap priority

1. OSS foundation and contributor guidance.
2. Sandbox-first setup, connection diagnostics, and explicit environment selection.
3. Published OCI package and MCP Registry metadata with secret inputs.
4. Cross-client install and sandbox acceptance.
5. Optional production compatibility evidence and API contract refinement.
6. Additional read-only tools and derived features after their contracts and privacy impact are understood.
