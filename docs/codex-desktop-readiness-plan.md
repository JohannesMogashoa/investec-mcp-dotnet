# Codex Desktop readiness plan

## Goal

Make the existing local Docker stdio server stable and testable from Codex desktop through both a direct user MCP server entry and a manually installed local plugin. Prove all three read-only tools against sandbox data through both paths, then exercise production once through the direct entry with a restricted key and one approved test account.

The production test returns banking data into the Codex conversation and model context. Keep it isolated, use a one-day transaction range, and do not retain results in logs, screenshots, or acceptance notes.

## Current baseline

- The server exposes `get_accounts`, `get_account_balance`, and `get_account_transactions` over stdio, with fixed sandbox/production origins and read scopes.
- A local Docker image and synthetic native/container protocol tests already exist.
- The connection diagnostic and explicit sandbox smoke command exist. Synthetic diagnostic behavior tests remain outstanding.
- The current Codex configuration has no `investecSandbox` entry; the account selected for production acceptance must be provided through a private local environment file.

## Implementation sequence

1. Add this plan and commit only this file as `docs: add Codex desktop readiness plan`. Preserve unrelated or untracked files.
2. Complete #30–31 synthetic coverage for missing/invalid settings, fixed scopes, diagnostic success and failure, timeout, and secret-free output. Add test seams without changing MCP tool contracts.
3. Build and validate the local Docker stdio image. Keep sandbox and production credentials in separate private environment files outside the repository; restrict the production file to one approved account.
4. Register the image as a direct Codex MCP server and create a manually installable local plugin/marketplace entry that launches the same image and reads the private environment file. Test one path at a time to avoid duplicate tool exposure.
5. Through each Codex desktop path, verify exact discovery of the three tools and call each against sandbox mock data using a short transaction range.
6. Through the direct entry only, call account discovery, balance, and one day of transactions for the restricted production test account. Record pass/fail only.
7. Run locked restore, format verification, Release build, the full credential-free test suite, and restricted Docker protocol checks. Update #27, #30–31, and release status only after their acceptance evidence exists.

## Acceptance criteria

- Synthetic configuration and diagnostic checks pass without Investec credentials and without leaking sentinel secrets.
- Native and restricted Docker protocol checks pass; the server exposes no write tools or non-GET banking operations.
- Codex desktop discovers exactly the three read tools through both local connection paths, and all three succeed against sandbox mock data.
- The restricted production test succeeds through the direct MCP entry. Its account and transaction values are absent from retained evidence.
- The readiness plan is committed separately. Do not include unrelated untracked files in that commit.

## Scope and assumptions

- Target the current Linux/WSL host with local Docker.
- A restricted production key and suitable test account are available at execution time through a private file; never request their values in chat or commit them.
- Do not change the MCP tool contract or add transaction paging without an authoritative Investec paging contract.
- GHCR/Registry publication, other client acceptance, public plugin submission, and desktop-friendly binary packaging remain separate follow-up work.
