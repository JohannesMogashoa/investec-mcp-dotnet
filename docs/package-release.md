# OCI and MCP Registry release

The next planned package version is `0.2.0`. [server.json](../server.json) describes its fixed versioned OCI image and secret-marked Investec credentials. The image is not available until a signed `v0.2.0` tag is pushed and the **Publish OCI image** workflow succeeds. Do not tell users that Registry installation is available before that release exists.

## Release sequence

1. Finish review and merge the release source to the default branch.
2. Create and push a signed annotated `v0.2.0` tag for that commit. The workflow rejects unsigned tags, existing image tags, and retagging an existing image version.
3. Check the workflow's published-image steps. It builds `linux/amd64` and `linux/arm64`, attaches an SBOM and BuildKit provenance, publishes a GitHub build provenance attestation, and checks that the resulting production image runs as non-root, exposes no ports, and completes the production tool-discovery protocol check.
4. Make the GHCR package public in the GitHub package settings if it is not public already. Confirm the version tag resolves to the recorded digest.
5. Install the MCP Registry publisher and run `mcp-publisher validate server.json`. Confirm the package tag exists before publishing the metadata with `mcp-publisher login github` followed by `mcp-publisher publish server.json`.
6. Confirm the server appears in the official Registry and perform the cross-client sandbox acceptance in #34 before claiming installation support for a client.

The Registry package uses the standard OCI `stdio` transport. It asks the client to collect the selected environment and the three Investec credentials; credential fields are marked secret. `INVESTEC_ALLOWED_ACCOUNT_IDS` is optional and can only narrow the discovered account set. The container label identifies this server to the Registry. See the [Registry OCI package format](https://github.com/modelcontextprotocol/registry/blob/main/docs/modelcontextprotocol-io/package-types.mdx) and [publisher CLI](https://github.com/modelcontextprotocol/registry/blob/main/docs/reference/cli/commands.md).

## Current state

The release workflow and Registry manifest are prepared in the repository. No `v0.2.0` image or Registry listing is claimed as published. Client installation, secret-prompt behavior, and sandbox tool calls remain unverified until the external release and client acceptance steps complete.
