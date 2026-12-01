#!/usr/bin/env bash
set -euo pipefail

env_file="${INVESTEC_MCP_ENV_FILE:-${XDG_CONFIG_HOME:-$HOME/.config}/investec-mcp/sandbox.env}"
if [[ ! -f "$env_file" ]]; then
    printf 'Investec sandbox environment file not found: %s\n' "$env_file" >&2
    printf 'Create it from .env.sandbox.example and set permissions to 600.\n' >&2
    exit 2
fi

if [[ "$(stat -c '%a' "$env_file")" != "600" ]]; then
    printf 'Investec environment file must have permissions 600: %s\n' "$env_file" >&2
    exit 2
fi

if ! grep -qx 'INVESTEC_API_ENVIRONMENT=sandbox' "$env_file"; then
    printf 'The Codex local plugin only accepts INVESTEC_API_ENVIRONMENT=sandbox.\n' >&2
    exit 2
fi

exec docker run --rm -i \
    --env-file "$env_file" \
    --read-only \
    --cap-drop=ALL \
    --security-opt=no-new-privileges \
    --tmpfs /tmp \
    investec-mcp:codex-test
