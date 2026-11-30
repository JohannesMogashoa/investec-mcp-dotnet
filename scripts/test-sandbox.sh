#!/usr/bin/env bash
set -euo pipefail

env_file="${1:-.env.sandbox}"
if [[ ! -f "$env_file" ]]; then
    printf 'Sandbox check cannot start: environment file not found: %s\n' "$env_file" >&2
    printf 'Copy .env.sandbox.example to .env.sandbox and add the published sandbox credentials.\n' >&2
    exit 2
fi

while IFS= read -r line || [[ -n "$line" ]]; do
    [[ -z "$line" || "$line" == \#* ]] && continue
    if [[ "$line" != *=* ]]; then
        printf 'Invalid environment entry in %s. Expected KEY=value.\n' "$env_file" >&2
        exit 2
    fi
    key="${line%%=*}"
    value="${line#*=}"
    case "$key" in
        INVESTEC_API_ENVIRONMENT|INVESTEC_CLIENT_ID|INVESTEC_CLIENT_SECRET|INVESTEC_API_KEY|INVESTEC_ALLOWED_ACCOUNT_IDS|INVESTEC_HTTP_TIMEOUT_SECONDS|INVESTEC_MAX_TRANSACTION_DAYS|INVESTEC_MAX_TRANSACTION_ITEMS|INVESTEC_MAX_RESPONSE_BYTES)
            export "$key=$value"
            ;;
        *)
            printf 'Unsupported setting in %s: %s\n' "$env_file" "$key" >&2
            exit 2
            ;;
    esac
done < "$env_file"

if [[ "${INVESTEC_API_ENVIRONMENT:-}" != "sandbox" ]]; then
    printf 'Sandbox check requires INVESTEC_API_ENVIRONMENT=sandbox.\n' >&2
    exit 2
fi
for key in INVESTEC_CLIENT_ID INVESTEC_CLIENT_SECRET INVESTEC_API_KEY; do
    value="${!key:-}"
    if [[ -z "$value" || "$value" == *'<'*'>'* ]]; then
        printf 'Sandbox check requires a real value for %s.\n' "$key" >&2
        exit 2
    fi
done

export INVESTEC_SANDBOX_SMOKE_ENV_FILE="$env_file"
dotnet test -c Release --filter FullyQualifiedName~SandboxSmokeTests tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj
