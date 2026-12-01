# Codex setup and acceptance

This guide tests the local Docker stdio server through both a direct Codex MCP entry and a repo-local plugin marketplace. Neither path requires publishing an image or putting credentials in Codex configuration. Codex documents repo-local marketplaces for desktop testing in its [plugin guide](https://developers.openai.com/plugins/build/plugins).

## Build and prepare sandbox credentials

Build the production image from the repository root:

```sh
docker build --target production -t investec-mcp:codex-test .
```

Create `${XDG_CONFIG_HOME:-$HOME/.config}/investec-mcp/sandbox.env` from [.env.sandbox.example](../.env.sandbox.example), fill in Investec's published sandbox credentials from the [Private Bank API reference](sa-pb-account-information.yaml), and set permissions to `600`. The server requests only the three approved read scopes. Never paste credentials into `codex mcp add` arguments or plugin manifests.

## Direct Codex MCP entry

Register the stdio server:

```sh
codex mcp add investecSandbox -- docker run --rm -i --env-file "$HOME/.config/investec-mcp/sandbox.env" --read-only --cap-drop=ALL --security-opt=no-new-privileges --tmpfs /tmp investec-mcp:codex-test
codex mcp get investecSandbox
```

The registered command contains a file path but no credential values. Restart Codex desktop after registration. The container uses stdin/stdout for MCP and opens no listening port. It needs outbound HTTPS to reach Investec's sandbox, so do not add `--network=none` for this live mock-data check.

In Codex desktop, confirm the three tools `get_accounts`, `get_account_balance`, and `get_account_transactions` are available. Call `get_accounts`, then use a returned mock account ID for `get_account_balance` and a one-day `get_account_transactions` range. Sandbox results are mock data, but conversations can still be retained by the client or model provider.

## Local plugin marketplace

The repo-local marketplace is defined in `.agents/plugins/marketplace.json`; its plugin launches the same image through `plugins/investec-mcp/run-local-container.sh`. The launcher uses the sandbox file above, verifies mode `600`, and refuses to start unless the selected environment is `sandbox`.

Restart Codex desktop with this repository open and trusted, then open **Plugins** and select the `investec-local` marketplace and `Investec MCP` plugin. Disable or remove the direct `investecSandbox` entry while testing the plugin so duplicate tool sets are not active. Repeat exact tool discovery and all three sandbox calls. Re-enable the direct entry for production validation.

## Restricted production acceptance

Create a separate private production environment file outside the repository with `INVESTEC_API_ENVIRONMENT=production`, the restricted production credentials, and `INVESTEC_ALLOWED_ACCOUNT_IDS` set to the approved test account ID. Keep its permissions at `600`. Register it as a separate direct MCP entry using the same image. In a new isolated Codex conversation, call account discovery, balance, and one day of transactions for that account. Production results enter the conversation and model context; keep them out of logs, screenshots, and acceptance notes. The local plugin launcher deliberately refuses production credentials.

## Automated checks and troubleshooting

For credential-free checks, run:

```sh
dotnet restore --locked-mode
dotnet format --verify-no-changes --no-restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
```

For an explicit live sandbox smoke, run `./scripts/test-sandbox.sh "$HOME/.config/investec-mcp/sandbox.env"`; it records test pass/fail only. Full Docker synthetic checks are described in [Docker setup](docker.md).

If the direct server is unavailable, check `codex mcp get investecSandbox`, Docker daemon access, the image tag, the environment-file path, and file permissions. For plugin issues, verify the repo marketplace path and restart Codex desktop. Startup configuration failures name the setting without printing its value. Rebuild the image after code changes.

Local acceptance on 2026-11-24 covered the direct Codex server against sandbox data. Current implementation checks also passed the plugin launcher’s MCP handshake, exact three-tool discovery, and all three sandbox reads through the Docker wrapper. Install and call the plugin inside Codex desktop, and the restricted production test, remain to be completed before desktop or production acceptance is marked complete.
