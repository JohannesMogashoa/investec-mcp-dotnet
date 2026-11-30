# Investec MCP implementation plan

This document turns [the backlog](../GITHUB_BACKLOG.md) and [project direction](project-direction.md) into delivery workstreams. Planning identifiers refer to the Markdown backlog until corresponding GitHub issues are created.

## Current state

- **V1 complete:** the .NET 11 `stdio` server exposes exactly three read-only tools with a fixed-origin Investec gateway, client-credentials token management, restrictive account authorization, bounded output, sanitized errors, and synthetic protocol coverage.
- **Sandbox verified:** Codex and the opt-in smoke test completed account, balance, and short-range transaction calls against Investec's mock sandbox without persisting returned payloads.
- **Delivery verified:** native and restricted Docker protocol checks passed. The tagged `v0.1.0` commit is on GitHub and its first hosted CI run passed.
- **Current limitation:** users still build the source or local Docker image and supply environment variables manually. There is no published package, MCP Registry entry, secret-aware installation prompt, or connection diagnostic command.
- **Public project gap:** licensing, contribution governance, issue templates, protected required CI, and public release packaging remain to be completed.

## Product principles

1. Sandbox is the primary onboarding and external integration environment.
2. Routine contributor tests are synthetic, deterministic, and credential-free.
3. Installation configuration collects a sandbox/production choice plus Investec client ID, client secret, and API key; users never manage bearer tokens.
4. Sandbox and production run the same server, tools, authorization, and token flow against different fixed origins.
5. Production credentials and real financial data are optional and must never be required to contribute.
6. This upstream remains read-only. A hosted multi-user connector or write capability requires a separate security design.

## Active workstreams

| Workstream | Tickets | Work and handoff |
| --- | --- | --- |
| OSS foundation | #28 | Select a license; add contribution, conduct, security-reporting, issue, and PR guidance; document the invariants contributors must preserve. |
| Sandbox onboarding | #29–31 | Add placeholder configuration, canonical quickstart, explicit connection diagnostics, honest missing-credential behavior, explicit environment choice, and fixed read scopes. |
| Package delivery | #32 | Publish versioned multi-architecture OCI images to GHCR with protocol, isolation, integrity, and supply-chain evidence. |
| MCP discovery | #33 | Add validated `server.json` metadata for the OCI `stdio` package and declare credential fields as required secrets. |
| Client acceptance | #20–21, #34 | Install from the published metadata in supported clients, enter sandbox credentials through their documented secret mechanisms, and call all three tools. |
| Desktop packaging research | #35 | After registry installation is proven, evaluate self-contained binaries or an MCP bundle for a no-Docker experience. |
| API contract refinement | #03, #12, #14, #24 | Keep paging fail-safe behavior. Verify sandbox date/error behavior and optional production compatibility without blocking OSS participation. |

## Delivery sequence

1. Complete #28 so reuse, contribution, and vulnerability reporting are unambiguous.
2. Complete #29–31 and prove the sandbox-first flow from a fresh checkout without weakening production safeguards.
3. Publish and verify the versioned image in #32.
4. Publish registry metadata in #33 with secret inputs and immutable package coordinates.
5. Perform cross-client sandbox acceptance in #34 and update client-specific recovery guidance from observed behavior.
6. Evaluate desktop-friendly packaging in #35 only after the registry package contract is stable.
7. Pursue production compatibility and additional read-only features independently of the contributor path.

## Required acceptance paths

### Contributor path

1. Clone the repository.
2. Run locked restore, formatting, build, synthetic tests, and protocol tests without Investec credentials.
3. Optionally provide sandbox credentials and run the explicit external smoke test.
4. Submit changes without banking payloads or secret-bearing logs.

### Installed user path

1. Find and install a released package through compatible MCP tooling.
2. Explicitly choose sandbox or production.
3. Enter the client ID, client secret, and API key in secret-marked inputs.
4. Let the server acquire and refresh the bearer token.
5. Run a sanitized connection check and discover exactly the three read tools.
6. Call the tools against sandbox mock data before considering production.

## Safety and evidence rules

- Use sandbox credentials only against `https://openapisandbox.investec.com` and production credentials only against `https://openapi.investec.com`.
- Request only `accounts`, `balances`, and `transactions`; never exercise sandbox write scopes merely because the mock environment offers them.
- Do not commit credentials, access tokens, private environment files, or returned banking data.
- External smoke checks record sanitized step results, not response bodies or account identifiers.
- A missing optional sandbox configuration must be visibly skipped or rejected; it must not masquerade as a successful integration run.
- Treat sandbox observations as sandbox evidence. Production behavior is unconfirmed until separately and consensually tested with a restricted key.
- Update backlog criteria only when the relevant behavior is observed and reproducible.
