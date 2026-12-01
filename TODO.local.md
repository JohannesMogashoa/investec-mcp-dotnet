# Local execution TODO

Maintainer-only, intentionally untracked execution ledger for the sandbox-first OSS roadmap. Keep this file local; do not add it to a commit. Update each checkbox only after the action is complete and evidenced.

## Completed: OSS governance (#28)

- [x] Add contributor guidance and document the read-only/security invariants.
- [x] Add a community conduct policy.
- [x] Add vulnerability reporting instructions that direct reports to private disclosure.
- [x] Add defect and feature issue forms, security contact link, and PR template.
- [x] Apply the maintainer-selected MIT license, add its notice, and update contributor-facing license references.
- [x] Verify GitHub private vulnerability reporting. The repository status API returned `enabled: true` on 2026-12-01.
- [x] Review the governance files and complete #28 after confirming the private reporting setting and credential-free contributor commands.

## Completed: sandbox onboarding (#29)

- [x] Add a placeholder-only sandbox environment template.
- [x] Add the explicit opt-in sandbox smoke command and require sandbox credentials.
- [x] Make direct xUnit invocation report a real skip when the opt-in environment file is absent.
- [x] Lead the README with the sandbox path, source public sandbox credentials from Investec's API reference, explain token refresh, and list the three read calls.
- [x] Confirm the production path uses the same flow and a restricted key.
- [ ] Fresh-check the sandbox quickstart end to end with sandbox credentials only; record pass/fail without banking payloads. This external check was not part of the credential-free review.

## Next implementation: diagnostics and configuration invariants (#30–31)

- [x] Add a local connection diagnostic for configuration, exact tool set, token acquisition, and account discovery.
- [x] Make environment selection explicit and fix the requested OAuth scopes to the three read scopes.
- [x] Make a missing opt-in smoke configuration visible instead of silently returning success.
- [x] Keep connection diagnostic failures sanitized, including unexpected failures and timeout.
- [ ] Add or update synthetic checks for diagnostic success, configuration failure, and sanitized output.
- [x] `dotnet restore --locked-mode` passed.
- [x] `dotnet build -c Release --no-restore` passed with zero warnings.
- [x] `dotnet test -c Release --no-restore` passed: 64 passed, zero failed; no Investec credentials were used.
- [ ] Run the sandbox smoke only when explicitly configured; it was intentionally not run during the credential-free contributor check.
- [ ] Update roadmap acceptance status only after results are observed.

## Package sequence (#32–35)

- [x] Add the signed-tag GHCR workflow with multi-architecture builds, existing-version rejection, SBOM/provenance, and published-image protocol/isolation gates.
- [x] Prepare `server.json` for the planned `v0.2.0` OCI image, with explicit environment choices and secret credential fields.
- [ ] Publish the `v0.2.0` image after release review and confirm the digest, public access, SBOM, provenance, and protocol/isolation gates.
- [ ] Validate and publish Registry metadata against the released image.
- [ ] Validate install, configuration, launch, and the three read tools in supported clients with sandbox data.
- [ ] Evaluate desktop-friendly packaging after registry acceptance.

## Repository-level follow-ups

- [ ] Enable Dependabot alerts, secret scanning, push protection, default-branch protection, and required CI checks.
- [ ] Keep optional production compatibility, date/paging contract verification, and additional read-only tools outside the contributor-path critical path.
