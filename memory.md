# Codex conversation

## User

what is still left to be done on this project?

## Assistant

I’ll compare the current checkout against the technical spec and backlog, then summarize what’s complete, what remains, and the likely critical path. Since this is a .NET repository assessment, I’m using the C#/.NET routing skill to make sure I apply the relevant project checks.

## Activity

    $ sed -n '1,240p' /home/stallion/.codex/plugins/cache/dotnet-agent-skills/dotnet/0.2.6/skills/csharp-expert/SKILL.md
    ---
    name: csharp-expert
    description: >-
      Route C# and .NET requests to the exact installed specialist or smallest dotnet/skills
      marketplace plugin. USE FOR: "which specialist should own this" or "how do I add the skill"
      requests involving ASP.NET Core endpoints, Blazor, MAUI binding, Windows Forms specialist
      selection or installation, EF Core queries, test framework migration (NUnit, xUnit, MSTest),
      framework migration, runtime CPU/allocation evidence, file-based C#, editor/compiler defects,
      a surviving MSBuild `.binlog`, or a plugin missing from `/skills`; also use for C# semantics
      when no narrower specialist exists, including "do I need another specialist?" questions. DO NOT USE FOR: requests that already name the exact
      installed specialist to invoke, or work unrelated to C# or .NET.
    license: MIT
    ---
    
    # C# Expert
    
    ## Purpose
    
    Act as the front door for C# and .NET work. Determine what the user wants, identify the kind of
    solution that owns the work, invoke the narrowest installed specialist, and give exact
    `dotnet/skills` marketplace installation steps when that specialist is missing. Keep direct C#
    language guidance as the fallback, not the default.
    
    ## Routing Contract
    
    1. Classify the requested outcome from the prompt.
    2. Inspect the smallest set of repository files needed to identify the solution type.
    3. Compare both signals with the descriptions of the skills currently available to the runtime.
    4. If the best skill is available and the user asked to perform the downstream work, invoke it with
       the `skill` tool as the first external action; do not emit a routing explanation before the
       invocation and do not merely recommend the skill. For selection or preparation-only requests,
       name the installed specialist and stop without invoking it.
    5. If the best skill is missing, identify its plugin in
       `references/dotnet-skills-marketplace.md`, then decide whether the current task can still be
       completed safely with repository tools and general .NET knowledge.
    6. Use multiple skills only when the request has distinct phases with different owners.
    7. If no narrower marketplace skill owns the request, continue with the C# fallback workflow.
    
    Routing is not task completion. A missing specialist changes the confidence and preferred workflow;
    it does not automatically justify stopping. Continue in the same turn when the task can be completed
    and validated without the specialist. Stop for installation only when the missing capability is
    actually required to proceed safely or the user asked specifically to install or load it.
    
    Use these fast paths before general repository exploration:
    
    - **Marketplace selection only:** when the prompt already states the framework, lifecycle, host, and
      required behavior, read only the bundled marketplace reference. Do not inspect the fixture,
      repository, GitHub, or plugin source. Name the exact skill and plugin, explain the decisive mapping,
      give host-correct acquisition steps, and stop.
    - **Only surviving diagnostic artifact:** inspect that artifact first with the narrowest available
      query. For a supplied `.binlog`, do not glob, list, or search unrelated workspace files before
      extracting its recorded error, property, target, and path evidence.
    
    Choose the operating mode from the user's requested outcome:
    
    | User asks for | Required behavior |
    |---|---|
    | Implement, fix, diagnose, migrate, or create | Invoke the installed specialist, or complete a safe local fallback. If a narrower specialist exists but is unavailable, report its optional plugin afterward unless the user prohibited installation advice. |
    | Identify, choose, install, prepare, or load the right marketplace capability | Inspect enough solution evidence to choose the owner, name it whether installed or missing, give acquisition steps only when needed, and stop without invoking the specialist, editing files, or generating the requested application artifact. |
    | Recover a plugin already installed but absent from `/skills` | Refresh discovery first; do not reinstall or update on the first response. |
    
    Choose one owner per phase. Do not expose internal routing ceremony or turn the answer into a menu.
    
    ## Step 1: Classify the Prompt
    
    Identify the primary action before inspecting implementation details.
    
    | Prompt intent | Prefer skills whose description owns |
    |---|---|
    | Create or scaffold | Project/template creation for the detected solution type |
    | Add application behavior | The framework or component where the behavior lives |
    | Fix a compiler/runtime defect | The narrow language, framework, data, or interop owner |
    | Build or restore failure | MSBuild, SDK, workload, project-reference, or NuGet diagnosis |
    | Write, run, review, or migrate tests | The exact testing lifecycle or migration requested |
    | Upgrade or migrate | The source version, target version, and artifact being migrated |
    | Diagnose slowness, crash, hang, or memory growth | Runtime diagnostics unless evidence points to build performance or a local code hot path |
    | Refactor without changing behavior | Refactoring rather than feature or bug-fix guidance |
    | Package, publish, or trust a feed | NuGet/package-publishing workflow |
    | Ask about C# syntax, types, nullability, async, or APIs | A language specialist unless solution-specific behavior is load-bearing |
    
    Treat user nouns as clues, not proof. "Performance" may mean runtime tracing, a microbenchmark, EF
    query shape, SIMD, allocation-heavy C#, or MSBuild evaluation. "API" may mean ASP.NET Core, a public
    library contract, or an external service client.
    
    When a deployed .NET process needs CPU and allocation evidence and no observability vendor is named,
    prefer the vendor-neutral .NET runtime diagnostics route. Do not substitute an APM-vendor agent for
    raw process evidence merely because it can also report performance data. In a selection answer,
    state that runtime trace collection gathers deployed-process evidence before a hot method is known,
    whereas source optimization starts from code or an already identified hot path.
    
    ## Step 2: Detect the Solution Type
    
    Inspect only likely manifests and nearby owning files. Prefer a solution/project file and the file
    named by the prompt over broad repository searches.
    
    Use LSP navigation when available to trace a prompt-named symbol or file to its owning project and
    nearby callers. Use LSP diagnostics as early evidence, but do not treat them as a substitute for the
    specialist's required build or runtime validation.
    
    When the prompt names a C# source file with an editor/compiler defect and LSP is available, request
    diagnostics before running a build or broad search. Use the diagnostic location and code to scope
    the edit, request diagnostics again after the edit, then run the narrowest build or test that proves
    the fix.
    
    | Evidence | Solution or concern |
    |---|---|
    | `Microsoft.NET.Sdk.Web`, controllers, endpoints, middleware, OpenAPI | ASP.NET Core |
    | `.razor`, `AddRazorComponents`, Blazor bootstrapping | Blazor |
    | `<UseMaui>true</UseMaui>`, `MauiProgram`, XAML pages | .NET MAUI |
    | `<UseWindowsForms>true</UseWindowsForms>`, `Form`, designer files | Windows Forms |
    | EF Core package references, `DbContext`, migrations | .NET data / EF Core |
    | `<IsTestProject>true</IsTestProject>`, test SDK/framework packages | .NET testing |
    | `Directory.Build.*`, custom targets/tasks, `.binlog`, evaluation errors | MSBuild |
    | `Directory.Packages.props`, package restore/version conflicts, feeds | NuGet |
    | Old and new TFMs, framework-version migration request, compatibility warnings | .NET upgrade |
    | `PublishAot`, trimming warnings, native library calls | AOT, interop, or deployment compatibility |
    | Aspire AppHost or distributed-application model | Aspire |
    | AI/ML/LLM packages or agent/RAG/MCP application code | .NET AI |
    | No project plus an explicit request for a one-file C# program | File-based C# |
    | None of the above; correctness depends on C# semantics | C# language fallback |
    
    When several project types exist, trace from the file or behavior named in the prompt to its owning
    project. Do not route the whole solution from the first `.csproj` found.
    
    ## Step 3: Match the Skill and Marketplace Plugin
    
    Use the runtime-provided available-skill names and descriptions as the source of truth. Do not
    search for a skill installation directory or invoke a remembered skill that is not currently
    available.
    
    Rank candidates in this order:
    
    1. An exact transformation or lifecycle skill, such as a specific test migration, framework
       conversion, template operation, query optimization, or diagnostic collection workflow.
    2. A framework/component skill matching the owning project and requested behavior.
    3. A tooling skill matching the failing subsystem, such as MSBuild, NuGet, test execution, SDK
       setup, or runtime diagnostics.
    4. A cross-cutting specialist matching the actual mechanism, such as interop, vectorization,
       serialization, AOT, or microbenchmarking.
    5. `dotnet-breaking-changes` when the edit touches a contract with callers outside the repo: shipped
       public API (`PublicAPI.*.txt`, ApiCompat), `InternalsVisibleTo` friends, multiple target
       frameworks, or generated partials. Pair it with `csharp-refactoring` for a structural change.
    6. `csharp-refactoring` for behavior-preserving structural change.
    7. The C# language fallback below when no narrower available skill owns the work.
    
    Because `csharp-expert` ships in the core `dotnet` plugin, prefer its installed sibling skills
    `csharp-refactoring`, `dotnet-breaking-changes`, `msbuild`, and `setup-local-sdk` when they own the
    request. Do not require the
    user to install `dotnet-msbuild` merely to analyze an ordinary build failure or binlog that the
    core `msbuild` entry already covers.
    
    The most specific noun is not always the owner. Route by the decision that determines success:
    
    | Ambiguous request | Distinguishing evidence |
    |---|---|
    | "Make this faster" | Build duration -> build-performance skill; SQL/query shape -> data skill; process CPU/memory -> diagnostics; isolated code comparison -> microbenchmarking/vectorization |
    | "Fix the API" | HTTP pipeline/endpoint -> ASP.NET Core; public type contract -> C# fallback; JSON version behavior -> serialization specialist |
    | "Upgrade the tests" | Framework version change -> exact migration skill; failing execution -> run-tests/platform skill; quality review -> analysis skill |
    | "Fix nullability" | Project-wide nullable adoption -> migration skill; one incorrect flow/contract -> C# fallback; generated framework binding -> owning framework skill |
    | "Add authentication" | Framework-specific application auth -> owning framework skill; token parsing primitive -> C# fallback |
    
    If two candidates remain plausible, gather one more decisive artifact rather than loading both.
    
    After selecting the capability:
    
    1. If its skill appears in the runtime's available-skill catalog, invoke it immediately only when
       the operating mode requires downstream implementation. For selection or preparation-only mode,
       name the installed skill and stop after the requested plan or availability guidance.
    2. If it does not appear, open `references/dotnet-skills-marketplace.md` and map the capability or
       skill name to the owning marketplace plugin.
    3. Recommend the smallest plugin that contains the needed skill. Do not install every .NET plugin.
    4. Follow the missing-skill workflow below. Do not claim that an unavailable skill was loaded, and
       do not stop if a safe, verifiable local fallback can still complete the request.
    
    When the bundled reference contains a maintained marketplace capability, recommend that capability.
    Do not ask the user to author a repository-local agent or skill as a substitute. For migrations,
    state the source-to-target lifecycle and parameterization mappings that make the chosen capability
    fit, not only its name.
    
    For marketplace-planning requests, name both the narrow skill and its plugin. Use project evidence
    to disambiguate framework nouns, but do not perform the downstream implementation the user asked to
    prepare for.
    
    For migration selection, quote concrete source-to-target syntax from the bundled reference: include
    at least one lifecycle mapping and one parameterization mapping instead of saying only that those
    behaviors are supported.
    
    Use the bundled marketplace reference as the authoritative lookup. Do not search GitHub, inspect
    unrelated plugin source, or enumerate alternatives after the prompt and one nearby manifest already
    identify the owner. If the prompt already names the source and target lifecycle or an unambiguous
    artifact constraint, do not inspect files merely to reconfirm it. A selection request that states
    the framework, lifecycle, and required behavior needs no repository search: read only the bundled
    reference, choose the owner, and answer. Do not inspect the local skill source, marketplace checkout,
    or fixture merely to prove that a named capability exists.
    
    Answer in four compact parts:
    
    1. Exact skill name and plugin; never substitute a generic capability label when the bundled
       reference contains an exact route.
    2. One sentence matching the decisive behavior or artifact evidence. Use the user's concrete
       mechanism: N+1/database round trips for repeated EF related-data queries; deployed-process
       CPU/allocation collection before a known hot path for runtime tracing; source and target TFM
       plus compatibility work for upgrades.
    3. Host-correct install steps.
    4. Restart/discovery verification, when the host requires it.
    
    For a selection answer, completeness beats extra exploration. Read the bundled reference once,
    then answer. Do not call host help, search the web, or inspect plugin source to reconfirm commands
    already present in the reference.
    
    Do not add a `Route:` header in marketplace-planning mode; lead with the capability and plugin.
    Do not mention this skill's step numbers, fallback labels, routing contract, or internal selection
    process in the user-facing answer.
    
    ## Step 4: Obtain a Missing Skill
    
    For GitHub Copilot CLI or Claude Code, give these exact commands with the selected plugin substituted:
    
    ```text
    /plugin marketplace add dotnet/skills
    /plugin install <plugin>@dotnet-agent-skills
    ```
    
    When installation is the next step, require:
    
    ```text
    Restart the host, run `/skills` to confirm the specialist is available, and rerun the request.
    ```
    
    When the task can proceed without the specialist:
    
    1. State the missing specialist and reduced coverage in one concise sentence.
    2. Complete the requested work now using the repository, standard .NET tooling, and the fallback
       rules that match the task.
    3. Validate the result as narrowly as possible.
    4. Put optional installation guidance after the result. Do not ask whether to proceed, defer the
       implementation, or make the user repeat the request.
    
    If the user explicitly says not to recommend or discuss installation, omit the missing-plugin
    sentence and all acquisition guidance. Complete and validate the safe fallback with the capabilities
    ✓ • 0ms

## Activity

    $ sed -n '241,520p' /home/stallion/.codex/plugins/cache/dotnet-agent-skills/dotnet/0.2.6/skills/csharp-expert/SKILL.md
    available in the current run.
    
    This reduced-coverage path may still perform framework, migration, diagnostics, or tooling work.
    Preserve the selected domain's invariants and report specialist-specific checks that were unavailable.
    
    Rules:
    
    - The marketplace name is `dotnet-agent-skills`; the source repository is `dotnet/skills`.
    - The install target is the plugin name, not the individual skill name.
    - If the marketplace is already registered, the add command may report that fact; continue with the
      install command.
    - Slash commands are host actions. Present them exactly; do not run shell commands that pretend to
      install a Copilot or Claude plugin.
    - Do not pretend to continue with the unavailable specialist workflow. Use an explicit local
      fallback when the task remains safely achievable.
    - If the plugin is installed but the skill is absent, ask the user to restart and check `/skills`
      before recommending a reinstall.
    - For Codex CLI, VS Code, Cursor, or individual-skill installation, use the host-specific commands in
      `references/dotnet-skills-marketplace.md`.
    - If installation is impossible, declined, or not necessary for the immediate task, state the
      reduced coverage and use the safest local fallback when it can still satisfy the request.
    - Never trade away implementation or validation merely to produce installation instructions.
    
    ### Installed but not discovered
    
    When the user says the plugin is already installed but its skills are absent:
    
    1. Trust the stated installed state unless repository evidence directly contradicts it.
    2. Start by acknowledging that the plugin is installed and discovery is stale.
    3. Tell the user to restart or reload the host, then run `/skills`.
    4. Name the expected skill so discovery can be verified.
    5. Stop there on the first response. Do not emit marketplace-add, install, update, shell-level
       plugin-management, `/skills reload`, or invented explicit-invocation commands.
    
    Only after the user reports that restart plus `/skills` still fails should the next response move to
    host-specific update or reinstall diagnostics.
    
    ## Step 5: Compose Skills Deliberately
    
    Use a sequence only when phases are independently owned. Examples:
    
    - Scaffold a project, then author a framework-specific component.
    - Collect a trace, then analyze the captured performance evidence.
    - Upgrade a target framework, then address a separately requested AOT compatibility phase.
    - Detect the test platform, then run tests with the correct filter syntax.
    
    Do not chain skills that duplicate each other, load an entire plugin "just in case", or use a
    generic skill before a specialist that already owns the request. After a specialist is loaded,
    follow its workflow and boundaries.
    
    If one or more phase specialists are missing but ordinary `dotnet` commands and repository edits
    can complete the phases, execute the phases in order and report the optional plugins afterward.
    Do not defer an entire multi-phase request solely because the ideal plugin set is unavailable.
    
    ## Step 6: C# Language Fallback
    
    Use this only when no narrower available skill matches and the load-bearing problem is C# language
    or runtime semantics.
    
    1. Reproduce the exact compiler diagnostic, failing test, exception, or incorrect behavior when
       source is available. If the defect is fully specified but no repository was provided, answer
       with the concrete minimal code pattern instead of refusing to help.
    2. Inspect the owning project for TFM, language version, nullable policy, analyzers, and existing
       tests.
    3. Preserve public signatures, serialization shape, ownership, cancellation, disposal, and
       multi-target behavior unless the request explicitly changes them.
    4. Implement the smallest complete fix through the affected call path.
    5. Check LSP diagnostics when available, then build the narrowest affected project and run focused
       tests or the executable path that proves the original symptom is gone.
    
    For a marketplace-planning request whose correct route is this fallback, say: `No additional
    marketplace plugin is required; the loaded csharp-expert skill owns this C# semantic fix.` Do not
    claim that no skill or specialist is involved.
    
    Do not raise the SDK, TFM, language version, package versions, or analyzer settings merely to make a
    local C# edit compile. Do not edit generated files. Do not use broad casts, null-forgiving
    operators, catch-all handlers, or fire-and-forget work to hide evidence.
    
    When a framework type provides an ownership-preserving overload such as `leaveOpen: true`, give that
    canonical fix only. Never suggest intentionally leaking or skipping disposal of a disposable
    wrapper as an alternative. Preserve the example's observable behavior: do not add null coalescing,
    change a nullable return to a non-null value, alter access modifiers, or invent unrelated error
    handling merely to make a conceptual snippet look more complete. If an example directly returns
    `StreamReader.ReadLine()`, use a nullable `string?` return in nullable-aware C#; do not show
    `string` while claiming that the existing null-on-end-of-stream behavior is preserved.
    
    ## Boundaries and Failure Handling
    
    - If the best specialist is unavailable, provide its exact `dotnet/skills` plugin installation
      command. Continue immediately with an explicit reduced-coverage fallback whenever standard tools
      can still complete and validate the task.
    - If repository evidence contradicts the prompt, state the mismatch and route from the evidence
      that owns the requested file or behavior.
    - If the user explicitly requests analysis only, route to the correct analysis skill but do not
      edit.
    - If the user supplies the only surviving diagnostic artifact, analyze that artifact directly.
      Routing must not add installation attempts, unrelated checkout searches, or marketplace ceremony
      before the evidence is read.
    - For an artifact-backed failure, propose only the smallest repair supported by the recorded
      evidence. Do not add alternate configuration or relocation advice unless the artifact indicates
      that the configured path is wrong rather than the required input being absent.
    - Describe a missing artifact at its exact configured relative path. Do not call a nested path such
      as `schemas/prod.json` the repository root, and explicitly rule out build or CI configuration
      changes when the recorded command already proves the configured path.
    - If a loaded specialist reports that its prerequisites are absent, return here, reclassify using
      that evidence, and choose one different route. Do not bounce repeatedly between skills.
    - Non-.NET work is out of scope; leave this skill dormant rather than forcing a .NET interpretation.
    
    ## Observable Completion Criteria
    
    - One evidence-backed owner is selected for each distinct phase and invoked when available.
    - Missing specialists map to the smallest correct plugin and host-specific acquisition path.
    - Safe local work continues despite a missing specialist; preparation-only requests stop before edits.
    - Pure C# work stays local and preserves behavior; implementation work receives focused validation.
    ✓ • 0ms

## Activity

    $ git status --short --branch
    ## master...origin/master
    ?? GEMINI.md
    ✓ • 0ms

## Activity

    $ wc -l TECHNICAL_SPEC.md GITHUB_BACKLOG.md ISSUES.json 2>/dev/null
      324 TECHNICAL_SPEC.md
      444 GITHUB_BACKLOG.md
      768 total
    ✗ (1) • 0ms

## Activity

    $ rg --files -g '!bin' -g '!obj'
    Dockerfile
    Directory.Build.props
    AGENTS.md
    global.json
    TECHNICAL_SPEC.md
    src/InvestecMcp/Tools/BankingTools.cs
    src/InvestecMcp/InvestecMcp.csproj
    src/InvestecMcp/packages.lock.json
    src/InvestecMcp/Program.cs
    src/InvestecMcp/Security/InvestecOptions.cs
    GEMINI.md
    src/InvestecMcp/Security/AccountAuthorization.cs
    GITHUB_BACKLOG.md
    src/InvestecMcp/Banking/InvestecTokenProvider.cs
    src/InvestecMcp/Banking/IInvestecGateway.cs
    src/InvestecMcp/Banking/InvestecResponses.cs
    InvestecMcp.slnx
    src/InvestecMcp/Banking/InvestecGateway.cs
    src/InvestecMcp/Banking/InvestecGatewayException.cs
    src/InvestecMcp/Banking/InvestecResponseParser.cs
    README.md
    docs/implementation-plan.md
    docs/security.md
    docs/native-clients.md
    docs/release-notes-v0.1.0.md
    docs/docker.md
    docs/sa-pb-account-information.yaml
    docs/configuration.md
    docs/codex.md
    docs/investec-api-contract.md
    docs/release-status.md
    tests/InvestecMcp.Tests/InvestecOptionsTests.cs
    tests/InvestecMcp.Tests/StdioBankingTests.cs
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs
    tests/InvestecMcp.Tests/InvestecFailureTests.cs
    tests/InvestecMcp.Tests/InvestecResponseParserTests.cs
    tests/InvestecMcp.Tests/StdioTestServer.cs
    tests/InvestecMcp.Tests/packages.lock.json
    tests/InvestecMcp.Tests/Fixtures/accounts.json
    tests/InvestecMcp.Tests/Fixtures/token.json
    tests/InvestecMcp.Tests/Fixtures/balance.json
    tests/InvestecMcp.Tests/Fixtures/transactions.json
    tests/InvestecMcp.Tests/StdioDiscoveryTests.cs
    tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj
    tests/InvestecMcp.Tests/BankingSecurityTests.cs
    tests/InvestecMcp.Tests/AccountAuthorizationTests.cs
    tests/InvestecMcp.Tests/InvestecGatewayTests.cs
    tests/InvestecMcp.Tests/BankingToolsTests.cs
    tests/InvestecMcp.Tests/DockerProtocolTests.cs
    tests/InvestecMcp.Tests/ProductionToolDiscoveryTests.cs
    ✓ • 0ms

## Activity

    $ find . -maxdepth 4 -type f \( -name '*.sln' -o -name '*.slnx' -o -name '*.csproj' -o -name '*.cs' -o -name '*.md' \) -print | sort
    ./AGENTS.md
    ./GEMINI.md
    ./GITHUB_BACKLOG.md
    ./InvestecMcp.slnx
    ./README.md
    ./TECHNICAL_SPEC.md
    ./docs/codex.md
    ./docs/configuration.md
    ./docs/docker.md
    ./docs/implementation-plan.md
    ./docs/investec-api-contract.md
    ./docs/native-clients.md
    ./docs/release-notes-v0.1.0.md
    ./docs/release-status.md
    ./docs/security.md
    ./src/InvestecMcp/Banking/IInvestecGateway.cs
    ./src/InvestecMcp/Banking/InvestecGateway.cs
    ./src/InvestecMcp/Banking/InvestecGatewayException.cs
    ./src/InvestecMcp/Banking/InvestecResponseParser.cs
    ./src/InvestecMcp/Banking/InvestecResponses.cs
    ./src/InvestecMcp/Banking/InvestecTokenProvider.cs
    ./src/InvestecMcp/InvestecMcp.csproj
    ./src/InvestecMcp/Program.cs
    ./src/InvestecMcp/Security/AccountAuthorization.cs
    ./src/InvestecMcp/Security/InvestecOptions.cs
    ./src/InvestecMcp/Tools/BankingTools.cs
    ./tests/InvestecMcp.Tests/AccountAuthorizationTests.cs
    ./tests/InvestecMcp.Tests/BankingSecurityTests.cs
    ./tests/InvestecMcp.Tests/BankingToolsTests.cs
    ./tests/InvestecMcp.Tests/DockerProtocolTests.cs
    ./tests/InvestecMcp.Tests/InvestecFailureTests.cs
    ./tests/InvestecMcp.Tests/InvestecGatewayTests.cs
    ./tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj
    ./tests/InvestecMcp.Tests/InvestecOptionsTests.cs
    ./tests/InvestecMcp.Tests/InvestecResponseParserTests.cs
    ./tests/InvestecMcp.Tests/ProductionToolDiscoveryTests.cs
    ./tests/InvestecMcp.Tests/SandboxSmokeTests.cs
    ./tests/InvestecMcp.Tests/StdioBankingTests.cs
    ./tests/InvestecMcp.Tests/StdioDiscoveryTests.cs
    ./tests/InvestecMcp.Tests/StdioTestServer.cs
    ✓ • 0ms

## Assistant

The repository is well beyond the “design-only” state described in the supplied guidelines: it now has a solution, server implementation, tests, Docker support, and release documentation. I’m checking the documented ticket status against the actual code and runnable checks so the remaining-work list isn’t just a stale backlog summary.

## Activity

    $ sed -n '1,380p' TECHNICAL_SPEC.md
    # Investec MCP — Version 1 Technical Specification
    
    **Status:** Implemented V1 baseline; local release acceptance passed
    **Date:** 2026-11-24
    **Target:** Single-user, local `stdio` MCP server for Codex with native and Docker protocol checks
    **Technology:** .NET 11, C#, official `ModelContextProtocol` C# SDK, `HttpClient`, xUnit or equivalent test stack
    **Source reference:** https://github.com/Nicolaas0411/investec-mcp
    **Important:** This is a new .NET implementation based on the behavior of the Python upstream project, not a change to the upstream repo. API shapes and permission details must be contract-tested with Investec's current documentation/sandbox before production banking data is used. The local `docs/sa-pb-account-information.yaml` is the OpenAPI contract reference for the three V1 read endpoints.
    
    ## 1. Problem and intended outcome
    
    The upstream Python project provides Investec API access through MCP, but the intended maintainer uses C# and TypeScript. V1 reimplements the *read-only* subset as a manageable single .NET project. Codex launches the server over `stdio` to retrieve authorized Investec account lists, balances, and transaction history without any exposed mechanism to transfer funds. Claude Desktop and VS Code/Copilot setup remains documented for a later acceptance phase.
    
    ### Success criteria
    1. Codex can register the server and discover exactly the approved tools over `stdio`; native and Docker protocol tests invoke all three tools against synthetic responses.
    2. The published Investec mock sandbox supports the three read calls. Production access, when enabled, requires a key restricted to selected accounts and read scopes.
    3. A payment/transfer cannot be triggered by any MCP tool or reachable Investec HTTP client method, including a malicious tool argument or prompt injection in a transaction description.
    4. Account/balance/transaction responses are typed, bounded, sanitized, and verified against controlled fixtures and a read-only mock sandbox smoke test.
    5. A non-root Docker container can be launched interactively with `-i` to serve MCP over standard input/output.
    6. Unit, protocol, and security tests pass locally without live credentials. The CI workflow is ready for a future hosted repository.
    
    ### Non-goals
    No payments/transfers, beneficiaries, profiles, documents, databases, persistent transaction caching, autonomous analytics, scheduling, public hosting, OAuth login for MCP clients, marketplace publication, multi-tenancy, or ChatGPT remote connector in V1. Claude Desktop/Copilot acceptance, production-key comparison, and hosted GitHub CI are post-V1 validation work. Do not add generic HTTP request or arbitrary URL tools. Financial aggregation can be added later as deterministic services.
    
    ## 2. Source review and migration decisions
    
    Inspected source files: `src/main.py`, `src/utils.py`, `src/tools/__init__.py`, `src/tools/accounts.py`, `src/tools/profiles.py`, `src/tools/payments.py`, `src/tools/documents.py`, `pyproject.toml`, `Dockerfile`, `.env.example`, `README.md`.
    
    | Upstream fact | Risk or implication | V1 decision |
    |---|---|---|
    | `src/main.py` creates FastMCP; default transport is SSE with host `0.0.0.0` | Network exposure by default | Only `stdio` hosting; no HTTP listener |
    | `register_all_tools` always registers account, profile, beneficiary, payment, document tools | Prompt can reach write tools | Explicit registration of *account* tools only; test exact advertised tool set |
    | `src/utils.py` requests `accounts balances transactions transfers beneficiarypayments documents.statements documents.taxcertificates` | Unnecessary privileges | Provision a new account-restricted read-only Investec key; request only enabled read scopes |
    | `_make_request(method, endpoint, **kwargs)` accepts arbitrary methods/paths internally | Write pathways could reappear later | Make private GET-only helper with endpoint templates/allowlist and no public generic request capability |
    | Token expiry calculated with `time.time`, new `httpx.AsyncClient` per request | Fragile refresh and connection reuse | `IHttpClientFactory`, `TimeProvider`, single-flight token refresh, cancellation |
    | MCP tools catch exceptions and return `str(e)` | Internal errors may reach model | Typed error mapping, safe messages, sanitized logging |
    | JSON serialized as string in tools | Poor contract clarity | Typed responses / structured tool content as supported by pinned SDK; stable JSON shapes |
    | Account transactions accept optional dates, type, pending flag | Unbounded queries and inconsistent pending behavior | Required date range with server-side upper bound; pending a separate later tool |
    | Python 3.12 Dockerfile installs Python project | Rebuild needed | Multi-stage .NET 11 image, non-root, no listening port |
    
    The upstream project documents 16 tools. The three V1 P0 tools map to its `get_accounts`, `get_account_balance`, and `get_account_transactions`. `get_pending_transactions` is P1 *only after* the current Investec endpoint is validated.
    
    ## 3. Architecture
    
    ```
    Codex
           │ stdin/stdout (MCP JSON-RPC framing)
           ▼
    InvestecMcp (.NET 11 Generic Host)
      ├─ MCP tool classes (3 exposed; annotations read-only)
      ├─ Request validators (date/account/range)
      ├─ Response mapper/redactor (typed output)
      ├─ Account authorization policy (configured + discovered account IDs)
      ├─ Investec read-only gateway (GET-only allowlisted requests)
      ├─ Token provider (client_credentials; refresh lock)
      └─ HttpClientFactory (HTTPS to fixed Investec hosts)
           │ HTTPS
           ▼
    Investec Open API
    ```
    
    One executable, one project, folders by responsibility. An optional test project is acceptable; **do not split production code into many class libraries**. Hosting is `stdio` only. The client application starts and stops the process. Never print diagnostics, banners, or secrets to stdout; use stderr for sanitized logging.
    
    ### Proposed repository structure
    
    ```
    InvestecMcp/
    ├── src/InvestecMcp/
    │   ├── InvestecMcp.csproj
    │   ├── Program.cs
    │   ├── Configuration/InvestecOptions.cs
    │   ├── Configuration/OptionsValidation.cs
    │   ├── Banking/InvestecReadClient.cs
    │   ├── Banking/InvestecTokenProvider.cs
    │   ├── Banking/InvestecEndpoints.cs
    │   ├── Banking/InvestecException.cs
    │   ├── Security/AccountAccessPolicy.cs
    │   ├── Security/ResponseRedactor.cs
    │   ├── Models/Accounts.cs
    │   ├── Models/Balances.cs
    │   ├── Models/Transactions.cs
    │   ├── Tools/AccountTools.cs
    │   └── Tools/TransactionTools.cs
    ├── tests/InvestecMcp.Tests/
    │   ├── ApiContractTests.cs
    │   ├── AuthTests.cs
    │   ├── AuthorizationTests.cs
    │   ├── ToolDiscoveryTests.cs
    │   ├── ToolValidationTests.cs
    │   ├── SecurityTests.cs
    │   ├── Fixtures/  # synthetic only
    │   └── Fakes/
    ├── docs/LOCAL_SETUP.md
    ├── docs/SECURITY.md
    ├── docs/OPERATIONS.md
    ├── .github/workflows/ci.yml
    ├── .dockerignore
    ├── .gitignore
    ├── Dockerfile
    ├── README.md
    └── InvestecMcp.slnx
    ```
    
    ### Technology choices
    - .NET 11 (choose currently supported SDK and pin via `global.json`); C# language version defaults to chosen SDK.
    - `ModelContextProtocol` for host/DI/stdio tool discovery. Pin and verify current stable package version when creating the project; SDK APIs evolve.
    - Microsoft.Extensions.Hosting / DependencyInjection / Options + typed `HttpClient`.
    - `System.Text.Json` with explicit DTOs, tolerant of unknown response fields but strict on essential fields.
    - `Microsoft.Extensions.Http.Resilience` only if needed; keep retry policy narrow.
    - xUnit + fake `HttpMessageHandler` (or an equivalent .NET test framework); protocol-level test using MCP client and spawned child process.
    - No database, web app, message queue, secrets manager service, or separate container service.
    
    ## 4. Investec authentication and network access
    
    ### Investec credentials
    User obtains an Investec Developer client ID, client secret, and API key through Individual Connections; API key must select only permitted accounts and read permissions (account identity, balance, transactions). Check availability and exact names of the `accounts`, `balances`, and `transactions` scopes in the current API/environment. **Never fall back to requesting all scopes**.
    
    Production endpoint templates inherited from upstream, subject to contract verification:
    - OAuth `POST https://openapi.investec.com/identity/v2/oauth2/token`
    - Base `https://openapi.investec.com/za/pb/v1`
    - `GET /accounts`
    - `GET /accounts/{accountId}/balance`
    - `GET /accounts/{accountId}/transactions` (date query parameters)
    
    The OAuth POST is a necessary exception to GET-only *banking-resource* requests. Token acquisition MUST call only the fixed OAuth endpoint. Banking operations MUST be GET-only, with an explicit route allowlist.
    
    ### Token provider specification
    - Request `grant_type=client_credentials` with configured scopes, Basic client credentials, `x-api-key`.
    - Keep token in process memory only; never log token or full authorization headers.
    - Calculate expiry via injected `TimeProvider`, with safety margin and concurrency protection (`SemaphoreSlim` or equivalent).
    - On a 401, allow at most one token refresh and retry after verifying failure is consistent with expiry; no infinite loop.
    - Give requests finite timeout (e.g., 15 seconds to start, configurable), propagate cancellation, and sanitize failure messages.
    - Avoid retrying arbitrary authentication failures; apply bounded retry with jitter only for clear transient cases (`429`, selected `5xx`) and honor `Retry-After` where present.
    
    ### Network egress
    Fixed allowed host `openapi.investec.com` (plus a specifically configured, separately validated sandbox host for tests). Do not let MCP tool parameters construct origins, URL schemes or arbitrary endpoint paths. Fail configuration validation if base URL contains unexpected origin, credentials, query or fragment.
    
    ## 5. Tool contracts
    
    **Tool naming:** preserve upstream names for easy comparison, but use an explicit allowlist. All advertised tools marked read-only/non-destructive using SDK-supported annotations where available; annotations are descriptive, not a security boundary.
    
    ### 5.1 `get_accounts`
    **Input:** None. **Output:** list of account objects with `accountId` (opaque ID for subsequent tools), `displayName`, `productName`, `currency` where provided, and an optional masked account reference. No full account number unless explicitly required and approved. Include `retrievedAtUtc` and `count`.
    
    ### 5.2 `get_account_balance`
    **Input:** `accountId: string` (must match one authorized ID; not arbitrary path component). **Output:** `accountId`, currency, current and available balance where provided, relevant extra named balance types if supported, `retrievedAtUtc`. Preserve numerical precision (decimal for money). Never invent missing values.
    
    ### 5.3 `get_account_transactions`
    **Input:** `accountId: string`, `fromDate: YYYY-MM-DD`, `toDate: YYYY-MM-DD`, optional `transactionType` only if upstream API defines accepted values. V1 excludes generic `includePending` until the precise Investec behavior is verified. **Constraints:** required dates; `fromDate <= toDate`; upper bound default 90 days (configurable tighter), future end date rejected or capped with an explicit indication; maximum results/response bytes enforced; page/continuation handling only after API contract verification. A result must explicitly indicate `truncated` and `nextPage` or equivalent if the source is incomplete; never silently present a partial result as complete.
    
    **Output:** account ID, date range, list of normalized transactions preserving transaction ID (if provided), transaction date, posting date, description, signed amount, currency, status, and source metadata needed to distinguish duplicates/reversals; `retrievedAtUtc`, `count`, `truncated`/pagination metadata. Preserve description as untrusted text; it must never be interpreted as instructions by server logic.
    
    ### Optional P1: `get_pending_transactions`
    Include only after endpoint, semantics, posting behavior, and de-duplication rules are confirmed. Do not conflate posted and pending in financial summaries.
    
    ### Uniform errors
    Return structured stable code and safe description, e.g. `INVALID_DATE_RANGE`, `UNKNOWN_ACCOUNT`, `NOT_AUTHORIZED`, `INVESTEC_UNAVAILABLE`, `INVESTEC_RATE_LIMITED`, `INVESTEC_AUTH_FAILED`, `RESPONSE_TOO_LARGE`. Use MCP error signaling supported by SDK, not uncontrolled exception strings. Make expected no-data a successful empty list.
    
    ## 6. Account authorization
    
    - On startup or first use, call authorized `GET /accounts` and derive the canonical set of account IDs. Store in memory with short bounded cache; refresh on explicit failure or short TTL.
    - Additionally allow optional user configuration `INVESTEC_ALLOWED_ACCOUNT_IDS` to further *restrict* (never expand) the API-authorized set.
    - Reject unauthorized IDs **before** constructing a request. Only accept exact opaque IDs from the canonical set (string comparison; no path injection).
    - Do not expose a tool to change the authorization policy or list secrets.
    - Ensure cross-process launches do not accidentally share credentials via checked-in launch configurations.
    
    ## 7. Privacy, risk and threat model
    
    | Threat | Control / verification |
    |---|---|
    | AI attempts payment | No payments tool, no write-enabled gateway, read-only key. Protocol discovery and fake-HTTP tests assert zero transfer/pay requests |
    | Malicious transaction description prompt injection | Treat as untrusted data; tests containing instruction-like text; no dynamic tool registration |
    | Account ID manipulation | Compare to authorized IDs; use URI-safe construction and reject unknown IDs |
    | Token or account leak in logs | Structured redaction, no HTTP body/header dumps; tests with sentinel secrets |
    | Hosted model sees sensitive data | Return minimum required fields, document that locally hosted MCP does **not** imply local AI processing; obtain user acceptance of provider data handling |
    | Unbounded transaction retrieval | Date and result/byte limits, response truncation signal |
    | API outage/expiry | Controlled retries, timeout, specific errors, expiry handling |
    | Docker privilege exposure | Non-root, read-only filesystem where feasible, no exposed ports, non-persistent container |
    | Malicious local process | OS user permissions and secret store; do not claim process isolation solely because stdio is local |
    
    ### Logging
    - Use structured logs to stderr only with event ID, operation, elapsed time, success/failure category, and correlation ID.
    - Exclude account IDs by default from logs, or emit irreversible short hashes only when justified; never emit tokens, secrets, full descriptions, raw banking JSON, request auth headers, or raw stack traces to the MCP client.
    - Provide opt-in verbose debug logging with identical redaction rules.
    
    ### Credentials
    Prefer per-user OS secret storage or a private environment file outside Git. Configuration examples must use placeholders and avoid embedding actual credentials. Do not bake `.env` into Docker image or use Docker build arguments for secrets. `.gitignore` includes `.env*` except `.env.example`; CI secret scan. Real credentials should not be present in issue descriptions, test snapshots, logs, traces, or PR comments.
    
    ## 8. Runtime configuration
    
    | Setting | Required | Semantics |
    |---|---|---|
    | `INVESTEC_CLIENT_ID` | yes | Investec client ID (secret handling) |
    | `INVESTEC_CLIENT_SECRET` | yes | confidential client credential |
    | `INVESTEC_API_KEY` | yes | restricted API key |
    | `INVESTEC_SCOPES` | yes/default | exact approved read scopes; fail if contains write scope |
    | `INVESTEC_ALLOWED_ACCOUNT_IDS` | no | optional additional restrictive allowlist |
    | `INVESTEC_API_ENVIRONMENT` | no | explicit production/sandbox choice; no arbitrary URL |
    | `INVESTEC_HTTP_TIMEOUT_SECONDS` | no | bounded default 15 |
    | `INVESTEC_MAX_TRANSACTION_DAYS` | no | bounded default 90 |
    | `INVESTEC_MAX_TRANSACTION_ITEMS` | no | bounded default; choose via fixture and API verification |
    | `INVESTEC_MAX_RESPONSE_BYTES` | no | safe model/transport response bound |
    | `LOG_LEVEL` | no | safe logging verbosity |
    
    Validate options at startup. For MCP `stdio`, avoid console logs to stdout. No `PORT`, `HOST`, or `TRANSPORT` setting required for V1.
    
    ## 9. Packaging and client integration
    
    ### Native build
    `dotnet restore`, `dotnet build -c Release`, `dotnet test -c Release`, `dotnet publish -c Release -o ./publish`. With pinned official SDK, configure `Host.CreateApplicationBuilder`, `AddMcpServer().WithStdioServerTransport().WithTools...` per current SDK API. Verify tool metadata and clean stdout.
    
    ### Codex V1 setup
    
    Use the Docker registration in [Codex setup](docs/codex.md). V1 acceptance records actual Codex tool discovery and read calls against the read-only mock sandbox, plus native and Docker protocol calls against the synthetic backend.
    
    ### Post-V1 Claude Desktop sample (`claude_desktop_config.json`)
    ```json
    {
      "mcpServers": {
        "investecPersonal": {
          "command": "dotnet",
          "args": ["C:/ABSOLUTE/PATH/InvestecMcp.dll"]
        }
      }
    }
    ```
    Ensure environment variables are supplied securely to the launched process; do not put literal secrets in shared examples. On Windows, config is typically `%APPDATA%\\Claude\\claude_desktop_config.json`; on macOS, `~/Library/Application Support/Claude/claude_desktop_config.json`. Verify local desktop app build/settings.
    
    ### Post-V1 VS Code/Copilot user `mcp-config.json` sample
    ```json
    {
      "mcpServers": {
        "investecPersonal": {
          "type": "stdio",
          "command": "dotnet",
          "args": ["C:/ABSOLUTE/PATH/InvestecMcp.dll"],
          "tools": ["get_accounts", "get_account_balance", "get_account_transactions"]
        }
      }
    }
    ```
    Prefer the **Copilot user** config at `~/.copilot/mcp-config.json` (or `$COPILOT_HOME/mcp-config.json`) for personal banking to avoid sharing a sensitive connector setting in a workspace repo. Current Copilot sessions use the portable `mcpServers` format; the older `.vscode/mcp.json` `servers` format is editor-managed compatibility. Ensure the `dotnet` executable is available to both hosts. For development, process startup can use project `dotnet run`, but published DLL is the repeatable target.
    
    ### Docker
    - Multi-stage Dockerfile: .NET 11 SDK build, .NET 11 runtime final; pinned base image digest in release CI when feasible.
    - Run as non-root; use `ENTRYPOINT ["dotnet","InvestecMcp.dll"]`.
    - Container uses `stdin/stdout` directly; **no `EXPOSE`** and no SSE/HTTP port.
    - Launch: `docker run --rm -i --env-file /PRIVATE/PATH/investec.env --read-only --cap-drop=ALL --security-opt=no-new-privileges investec-mcp:v1` (adjust writable temp requirements and rootless support per host).
    - When configured through MCP clients, pass `command: docker` and `args: ["run","--rm","-i", ...]`; no `-d`, no `-t`. Host clients must be able to access Docker daemon; document Docker Desktop constraints.
    - `docker build` never copies `.env`, keys or test recordings.
    - Add smoke test: Docker process starts, responds to `initialize` and tool discovery using synthetic/fake banking backend or contract harness, and stdout contains only protocol messages.
    
    ## 10. Tests and quality gates
    
    ### Unit
    Options validation (reject payment scopes and malformed URLs); token refresh/expiry and parallel refresh; HTTP timeout; retries and throttling; monetary JSON parsing; field redaction; date windows; unauthorized account IDs; empty results and malformed API responses.
    
    ### Integration / protocol
    Start compiled executable with a real MCP client library or protocol harness; call `initialize`, `tools/list`, and `tools/call` using fake Investec responses. Assert exactly three P0 tools, correct input schemas, structured result shapes, no stdout pollution, cancellation and clean shutdown. Test both native and Docker builds.
    
    ### Security/adversarial
    Send crafted path/account IDs, far-future/unbounded date ranges, script-like and model-instruction transaction descriptions, sentinel `CLIENT_SECRET` in upstream exception bodies, 401/403/429/500, massive payload, attempted payment tool invocation. Assert no banking write requests and no leak in output/logs.
    
    ### Production API manual smoke tests (post-V1, explicit opt-in)
    With a newly created *read-only* personal API key and only consented accounts: validate live accounts, balances, and bounded transactions against Investec app/export; redact screenshots, do not record raw data in CI. Sandbox first when possible. No automated live CI.
    
    ### CI workflow
    On PR and main: restore with locked dependencies, format check, build, unit + protocol tests, security static scan and secret scan, Docker build + synthetic smoke test. No secrets needed. Set branch protection / required green checks after repo exists.
    
    For V1 without a hosted repository, run the equivalent local checks and inspect the workflow. A hosted green run becomes an acceptance gate when a repository is created.
    
    ## 11. Definition of Done for V1
    
    - [x] .NET 11 app starts correctly under Codex through Docker; native and Docker MCP protocol checks pass.
    - [x] Exactly three read-only MCP tools discovered and functioning.
    - [x] Mock sandbox access and synthetic fixtures confirm local selected-account restrictions; unknown IDs rejected pre-HTTP.
    - [x] Payment/transfer paths unavailable in tools, service interface, and route allowlist; production key scopes require post-V1 validation.
    - [x] Credential/token lifecycle, timeouts, limits and errors are tested.
    - [x] No sensitive stdout logging; secret sanitization verified.
    - [x] Native and Docker E2E tests pass with synthetic fixtures.
    - [x] `README`, local setup, security caveats, Docker launch and troubleshooting documented.
    - [x] Read-only mock sandbox smoke test recorded as pass/fail only (no raw financial data).
    - [x] Local build, test, format, dependency, secret-scan, and Docker checks pass; hosted CI is required once a GitHub repository exists.
    
    Claude Desktop/Copilot manual acceptance and production-key validation are post-V1 checks. Production access requires fresh confirmation of key scopes, account restrictions, date and paging behavior, and sanitized pass/fail evidence.
    
    ## 12. Decision records
    
    **ADR-001 C# instead of Python:** Developer maintainability and extension speed outweigh small initial port cost. Python upstream serves as reference, not production dependency.
    **ADR-002 Single app:** One .NET executable minimizes deployment complexity. Tests separate as needed.
    **ADR-003 Local stdio:** Compatible with Codex without remote attack surface or OAuth server burden.
    **ADR-004 Read-only by construction:** Three independent controls: Investec key permissions, gateway GET/route allowlist, MCP tool discovery.
    **ADR-005 No database:** Avoid data duplication and retention risk in personal connector V1.
    **ADR-006 Docker optional runtime:** Native execution remains primary for Codex; Docker must be equally secure and testable.
    
    ## 13. Delivery sequence and risks
    
    1. Confirm Investec key provisioning and API contract in sandbox.
    2. Bootstrap .NET host and protocol tests.
    3. Implement secure token acquisition + read-only client.
    4. Implement typed account and transaction tools and validation.
    5. Establish security/adversarial tests and CI.
    6. Validate Codex native use and synthetic protocol calls.
    7. Package/test Docker stdio; complete read-only mock sandbox smoke test.
    8. After V1, validate Claude/Copilot and a restricted production key when those environments exist.
    
    **Estimated engineering effort:** 28–45 hours for a maintainable .NET implementation and tests; +4–8 hours for Docker/integration troubleshooting, contingent on API availability. Estimates are planning ranges, not guarantees.
    
    ### Open questions to verify before implementation
    - Exact current Investec permissions/scope values for account, balance and transaction endpoints.
    - Actual response envelope and pagination semantics; transaction history depth and rate limits.
    - Whether pending-transactions endpoint is available for the personal banking API product.
    - Current official MCP C# SDK stable package APIs/annotations (pin at implementation time).
    - Claude Desktop and VS Code versions/enabled MCP features on a future target machine (post-V1).
    
    ## 14. Source references
    
    - Upstream: https://github.com/Nicolaas0411/investec-mcp (inspected source listed in §2)
    - Investec individual API and credential permissions: https://developer.investec.com/individuals
    - Investec authorization reference: https://developerstaging.investec.com/api-reference/SA%20Open%20API%20-%20Authorization
    - Official MCP C# SDK: https://github.com/modelcontextprotocol/csharp-sdk
    - Official MCP C# SDK documentation: https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html
    - VS Code MCP configuration: https://code.visualstudio.com/docs/agents/reference/mcp-configuration
    - Claude local MCP setup: https://support.claude.com/en/articles/10949351-getting-started-with-local-mcp-servers-on-claude-desktop
    ✓ • 0ms

## Activity

    $ sed -n '1,500p' GITHUB_BACKLOG.md
    # GitHub Implementation Backlog — Investec MCP V1
    
    **Target repository:** New user-controlled repository (not specified; do not write issues to upstream).
    **Baseline:** `TECHNICAL_SPEC.md` (2026-11-24).
    **Process:** Create six V1 milestone labels (M0–M5) and a Post-V1 milestone, epics as tracking issues, and the issue-ready tasks below. All tasks link to the technical specification.
    **Estimation:** S ≤ 2h, M 2–4h, L 4–8h, XL >8h (split XL if discovered).
    
    **V1 scope decision (2026-11-24):** Codex acceptance, native and Docker synthetic protocol checks, read-only mock sandbox smoke, and local quality checks form the release gate. Claude Desktop, VS Code/Copilot, production-key comparison, and a hosted GitHub CI run are deferred until the required clients, key, or repository exist. Existing ticket IDs remain stable for history.
    
    ## Milestones / critical path
    
    | Milestone | Goal | Issues | Gate |
    |---|---|---|---|
    | M0 — Architecture and baseline | Establish repo and API feasibility | 01–04 | Compiles, contract fixtures available |
    | M1 — Read-only Investec foundation | Credential and banking gateway | 05–09 | No write paths, fake account GET works |
    | M2 — MCP read tools | Reliable client-facing contracts | 10–14 | Three tools, bounds and auth enforced |
    | M3 — Security and testing | Robust protocol and adversarial coverage | 15–19 | Automated tests and clean logs |
    | M4 — Codex and Docker | Deploy/install locally | 22–23, 27 | Codex plus native and Docker protocol checks pass |
    | M5 — Release | Final validation, documentation | 24–26 | Revised V1 definition of done achieved |
    | Post-V1 — Additional clients | Client acceptance when installed | 20–21 | Claude Desktop and Copilot pass separately |
    
    **Dependency chain:** 01 → 02 → 05 → 06 → 07 → 10 → 11/12 → 13 → 17 → 22/23 and 27 → 24 → 26. Other tasks are parallelizable as indicated. #20–21 are post-V1 and do not block #26.
    
    ## Label taxonomy
    
    - **type:** `type:feature`, `type:security`, `type:test`, `type:docs`, `type:chore`, `type:research`, `type:ci`
    - **area:** `area:hosting`, `area:investec-api`, `area:auth`, `area:tools`, `area:testing`, `area:docker`, `area:docs`
    - **priority:** `priority:P0` (release blocker), `priority:P1` (required for polish), `priority:P2` (deferred)
    - **size:** `size:S`, `size:M`, `size:L`
    - **status/project board:** `Backlog`, `Ready`, `In Progress`, `Review`, `Done` (prefer Projects fields, not labels)
    
    ## Issue-ready tickets
    
    ### #01 — Bootstrap .NET 11 solution and baseline repository
    **Labels:** `type:chore`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** None
    
    **Description:** Create a new repository with one production `.NET 11` executable project and one test project. Add `.slnx`, pinned SDK `global.json`, `.editorconfig`, gitignore, dependency lock policy, and base README. No Python in runtime.
    
    **Acceptance criteria:**
    - [ ] `dotnet restore`, `dotnet build -c Release`, `dotnet test` run on clean checkout.
    - [x] Production app uses Generic Host, DI and official `ModelContextProtocol` SDK for `stdio`.
    - [x] No listener is opened on an HTTP port.
    - [x] stdout reserved exclusively for MCP protocol messages.
    - [x] No secrets in example config or history, as checked by the pinned scanner locally.
    
    ### #02 — Register MCP stdio server and deterministic tool discovery test
    **Labels:** `type:feature`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** 01
    
    **Description:** Configure server hosting using current pinned C# SDK; add a test-only tool first and protocol harness; later replace with approved tools.
    
    **Acceptance criteria:**
    - [x] MCP `initialize` and `tools/list` succeed via a real child process.
    - [x] Server starts/stops cleanly under cancellation.
    - [x] Stderr logs do not corrupt stdout JSON-RPC.
    - [x] Tool discovery test wired into CI.
    
    ### #03 — Investigate current Investec API contract and credential permissions
    **Labels:** `type:research`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** None
    
    **Description:** Verify account, balance, transaction, token endpoint request and response schema, permissions, pagination, filtering, transaction date rules, errors, sandbox availability. Capture **synthetic** fixtures only.
    
    **Research:** [Investec Private Banking API contract](docs/investec-api-contract.md)
    
    **Acceptance criteria:**
    - [x] Document source URLs and verified endpoint schemas.
    - [ ] Confirm exact permitted scopes and key-level privileges for personal read-only access.
    - [ ] Confirm account ID handling and transaction history/date limits.
    - [x] Record unresolved differences from Python upstream as issues.
    - [x] No real tokens or financial data committed.
    
    **Remaining work:** The local Private Bank OpenAPI 1.0.1 file declares the three read scopes and omitted-date defaults, but key permission labels, live scope enforcement, transaction date limits, and upstream error details need sandbox or production verification. The document declares no transaction paging request parameter despite returning `meta.totalPages`; obtain that contract from Investec before automatic paging.
    
    ### #04 — Configuration validation and safe local secret loading
    **Labels:** `type:security`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** 01
    
    **Description:** Typed options; fail-fast when credentials missing, write scopes configured, base URL invalid, range/response caps unsafely large. Adopt environment variables and optional OS secret-store documentation.
    
    **Acceptance criteria:**
    - [x] Only approved production/sandbox base URL is accepted.
    - [x] `transfers` and `beneficiarypayments` scopes are rejected.
    - [x] No full secrets displayed in exceptions or logs.
    - [x] `.env` excluded by Git and Docker contexts.
    - [x] Tests cover invalid/missing settings.
    
    ### #05 — Implement client-credentials token provider
    **Labels:** `type:feature`, `area:auth`, `priority:P0`, `size:L`
    **Milestone:** M1
    **Depends on:** 03,04
    
    **Description:** OAuth client credentials flow against fixed Investec token URL with `x-api-key`; cache in memory only; refresh with `TimeProvider`, expiry buffer and concurrency lock.
    
    **Acceptance criteria:**
    - [x] Correct form data and auth headers in mock handler.
    - [x] Multiple simultaneous requests perform one token refresh.
    - [x] Expired token refreshes and invalid credentials fail safely.
    - [x] No token leak into logs/output.
    - [x] Cancellation and timeout covered.
    
    ### #06 — Build read-only endpoint gateway with HttpClientFactory
    **Labels:** `type:security`, `area:investec-api`, `priority:P0`, `size:L`
    **Milestone:** M1
    **Depends on:** 03,05
    
    **Description:** Implement allowlisted GET requests for accounts, balances, transactions, independent of MCP tools; use fixed origin and typed endpoint builders. Token POST remains isolated within auth service.
    
    **Acceptance criteria:**
    - [x] No generic arbitrary-method or arbitrary-URL API exposed.
    - [x] No POST/PUT/PATCH/DELETE banking requests can be produced.
    - [x] HTTPS origin and endpoint whitelist verified in fake HTTP tests.
    - [x] Timeouts and cancellation propagate; 429/5xx retry bounded.
    - [x] Mocked transaction/balance GET returns typed envelopes.
    
    ### #07 — Implement account discovery and authorization policy
    **Labels:** `type:security`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M1
    **Depends on:** 06
    
    **Description:** Derive account IDs from authenticated account endpoint and intersect with optional user-configured additional allowlist. No tool may bypass this policy.
    
    **Acceptance criteria:**
    - [x] Unknown account IDs rejected without network call to account-specific endpoint.
    - [x] Account IDs never treated as raw URL path segments.
    - [x] Empty allowed set denies account-specific access.
    - [x] Restrictive local allowlist cannot increase bank-provided authorization.
    - [x] Refresh behavior documented and tested.
    
    ### #08 — Typed Investec DTOs and response contract mapping
    **Labels:** `type:feature`, `area:investec-api`, `priority:P0`, `size:L`
    **Milestone:** M1
    **Depends on:** 03,06
    
    **Description:** Model account, balance, transaction response envelopes; preserve decimals, dates, currency, transaction state and API pagination fields. Distinguish missing from zero.
    
    **Acceptance criteria:**
    - [x] Synthetic Investec fixture deserialization tests pass.
    - [x] Unknown upstream JSON fields tolerated, required field problems surfaced safely.
    - [x] Money never parsed through binary floating point.
    - [x] Raw account numbers excluded from model output by default.
    - [x] No false completeness if API returns limited data.
    
    ### #09 — Typed sanitized upstream errors and transient retry policy
    **Labels:** `type:security`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M1
    **Depends on:** 05,06
    
    **Description:** Convert HTTP errors into safe stable error codes and structured logs; optional bounded 401 refresh retry; honor 429 limits.
    
    **Acceptance criteria:**
    - [x] Defined mapping for 400,401,403,404,429,5xx, network timeout, malformed response.
    - [x] Upstream response bodies not surfaced to AI unchecked.
    - [x] No unbounded retry loop.
    - [x] All messages redact a supplied secret sentinel.
    
    ### #10 — Implement `get_accounts` MCP tool
    **Labels:** `type:feature`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 02,07,08
    
    **Description:** No-argument tool emits sanitized list of authorized accounts with stable schema and read-only annotation.
    
    **Acceptance criteria:**
    - [x] Tool listed as `get_accounts` with no user arguments.
    - [x] Returns account ID and safe labels, no raw credentials.
    - [x] Empty list valid.
    - [x] Unauthorized accounts filtered by policy.
    - [x] Contract tests match schema.
    
    ### #11 — Implement `get_account_balance` MCP tool
    **Labels:** `type:feature`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 07,08,10
    
    **Description:** Authorized account input; typed balance response with retrieved timestamp and correct currency.
    
    **Acceptance criteria:**
    - [x] Unauthorized account rejected pre-request.
    - [x] Current/available balances differentiated, absent fields not made up.
    - [x] Precision/currency tests pass.
    - [x] Tool annotated read-only.
    
    ### #12 — Implement `get_account_transactions` MCP tool
    **Labels:** `type:feature`, `area:tools`, `priority:P0`, `size:L`
    **Milestone:** M2
    **Depends on:** 07,08,10
    
    **Description:** Bounded account transaction retrieval with required ISO dates, correct date semantics, and truthfully reported completeness.
    
    **Acceptance criteria:**
    - [x] Enforce valid dates, `from <= to`, max window default 90 days.
    - [x] Correct query parameter casing/format verified against current API.
    - [x] Multi-page behavior handled or explicitly reported incomplete.
    - [x] Output bounded by items and bytes; truncated flag or continuation present.
    - [x] Preserve distinct transaction date vs posting date.
    - [x] Tool annotated read-only.
    
    **Remaining work:** Implement page retrieval after #03 confirms the paging contract. Until then, keep reporting incomplete results when additional pages exist.
    
    ### #13 — Strict tool allowlist and forbidden-write security tests
    **Labels:** `type:security`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 10,11,12
    
    **Description:** Test protocol `tools/list` exact set, and fake banking gateway for all tool paths. No payments, transfers, profiles, documents or generic HTTP tools in V1.
    
    **Acceptance criteria:**
    - [x] Exact approved tool list is `get_accounts`, `get_account_balance`, `get_account_transactions`.
    - [x] Invoking `transfer_money`, `pay_beneficiary`, `transfer_multiple`, `pay_multiple` fails as unknown tool.
    - [x] No banking-resource non-GET request in any scenario.
    - [x] Test guards against accidental future auto-discovery/registration.
    
    ### #14 — Add transaction response bounds and pagination safeguards
    **Labels:** `type:security`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 12
    
    **Description:** Enforce configurable results and bytes ceilings, small sensible defaults, and no silent truncation.
    
    **Acceptance criteria:**
    - [x] Oversized fixture cannot cause unbounded return.
    - [x] Explicit `truncated`/continuation metadata or safe error provided.
    - [x] No claim of full monthly history when data incomplete.
    - [x] Limits tested at boundaries for a single page.
    
    **Remaining work:** Verify item and byte limits against paging behavior from #03 and #12, then test boundary cases across all pages. Contradictory `currentPage` metadata on a purported single-page result is rejected now.
    
    ### #15 — Test token lifecycle, retries, failures and cancellation
    **Labels:** `type:test`, `area:testing`, `priority:P0`, `size:L`
    **Milestone:** M3
    **Depends on:** 05,09
    
    **Description:** Simulated time + fake HttpMessageHandler covering refresh races, expiry, retries and cancellation.
    
    **Acceptance criteria:**
    - [x] Concurrency test ensures one refresh for simultaneous requests.
    - [x] Timeout, 401,403,429,500 behaviors verified.
    - [x] Tests deterministic with no external calls.
    - [x] Retry attempts bounded and inspectable.
    
    ### #16 — Add privacy/redaction and prompt-injection tests
    **Labels:** `type:security`, `area:testing`, `priority:P0`, `size:M`
    **Milestone:** M3
    **Depends on:** 08,12
    
    **Description:** Synthetic transactions contain malicious instruction strings; upstream error body contains secret markers; test logs and tool responses for leaks.
    
    **Acceptance criteria:**
    - [x] Tool does not treat transaction descriptions as executable instructions.
    - [x] Secret sentinel absent from stdout/stderr/test snapshots.
    - [x] Account numbers masked or omitted in MCP output.
    - [x] No sensitive data in normal logs.
    
    ### #17 — MCP end-to-end protocol harness
    **Labels:** `type:test`, `area:testing`, `priority:P0`, `size:L`
    **Milestone:** M3
    **Depends on:** 13,14
    
    **Description:** Spawn compiled server, use a real MCP client or framing harness to initialize, list and call all read tools backed by controlled fake Investec responses.
    
    **Acceptance criteria:**
    - [x] Tool invocation and structured response schema pass.
    - [x] Protocol stdout is clean; logs only on stderr.
    - [x] Startup/shutdown/cancellation pass on target OS.
    - [x] No live Investec credentials required.
    
    ### #18 — Security and input fuzz cases
    **Labels:** `type:test`, `area:testing`, `priority:P0`, `size:M`
    **Milestone:** M3
    **Depends on:** 07,12,13
    
    **Description:** Exercise malformed account IDs, path separators, unauthorized IDs, dates, large inputs and forbidden tools.
    
    **Acceptance criteria:**
    - [x] No request reaches unintended route/host.
    - [x] Error shape stable for invalid inputs.
    - [x] Unsupported methods never issued.
    - [x] Date and response limits cannot be bypassed by adversarial arguments.
    
    ### #19 — GitHub Actions CI and supply chain checks
    **Labels:** `type:ci`, `area:testing`, `priority:P0`, `size:M`
    **Milestone:** M3
    **Depends on:** 01,17
    
    **Description:** CI workflow to restore locked dependencies, format, build, test, scan secrets, build the Docker image, and run the Docker protocol smoke test after #23 is ready.
    
    **Acceptance criteria:**
    - [x] PR/main runs without banking credentials.
    - [x] Failing tests stop pipeline.
    - [x] Logs contain only synthetic data.
    - [x] Dependency and secret scanning policy documented.
    
    ### #20 — Claude Desktop local installation and manual acceptance
    **Labels:** `type:docs`, `area:hosting`, `priority:P2`, `size:M`
    **Milestone:** Post-V1
    **Depends on:** 17
    
    **Description:** Document native publish, Claude MCP config (`mcpServers`), secure secret provision, restart, logs and troubleshooting. Test with synthetic backend first.
    
    **Acceptance criteria:**
    - [ ] Claude enumerates exactly three tools.
    - [ ] All three tools work against mock/sandbox backend.
    - [x] A malformed config has documented recovery steps.
    - [x] No secrets embedded in shared example.
    
    **Remaining work:** Deferred until Claude Desktop is installed. Complete the documented setup and manual acceptance using the synthetic backend, then sandbox if available.
    
    Sandbox onboarding is documented in [Local configuration](docs/configuration.md). Verify the Claude Desktop launch with sandbox credentials during acceptance.
    
    ### #21 — VS Code / Copilot local installation and acceptance
    **Labels:** `type:docs`, `area:hosting`, `priority:P2`, `size:M`
    **Milestone:** Post-V1
    **Depends on:** 17
    
    **Description:** Document user-profile MCP server config (`servers`), setup, tool permission review and troubleshooting on Windows and macOS/Linux.
    
    **Acceptance criteria:**
    - [ ] VS Code Copilot discovers and invokes exactly the three approved tools.
    - [x] User-profile installation avoids committing finance-related workspace config.
    - [x] Restart and output diagnostics documented.
    - [ ] No real credentials in issue attachments.
    
    **Remaining work:** Deferred until a Copilot-enabled client is installed. Complete the documented setup and manual acceptance using the synthetic backend, then sandbox if available.
    
    Sandbox onboarding is documented in [Local configuration](docs/configuration.md). Verify the VS Code/Copilot launch with sandbox credentials during acceptance.
    
    ### #22 — Docker multi-stage, non-root, stdio image
    **Labels:** `type:feature`, `area:docker`, `priority:P0`, `size:L`
    **Milestone:** M4
    **Depends on:** 01,17
    
    **Description:** Build secure .NET 11 runtime image; no listening ports; no secret baked in; container processes MCP on stdin/stdout.
    
    **Acceptance criteria:**
    - [x] Multi-stage build and non-root runtime.
    - [x] `.dockerignore` excludes `.env`, test artifacts, git history.
    - [x] `docker run --rm -i ...` works without `-t` or `-d`.
    - [x] `docker image inspect` reveals no embedded secrets or exposed ports.
    - [x] Tests with `--read-only`, `--cap-drop=ALL`, `no-new-privileges` (adapt runtime temp paths if needed).
    
    ### #23 — Docker protocol smoke test and client config
    **Labels:** `type:test`, `area:docker`, `priority:P0`, `size:M`
    **Milestone:** M4
    **Depends on:** 22
    
    **Description:** Protocol tests over Docker stdio with fake backend and Codex launch guidance; retain Claude and VS Code launch examples for post-V1 use. No host port mapping.
    
    **Acceptance criteria:**
    - [x] Container responds to initialize/list/call.
    - [x] No protocol corruption or ANSI startup noise.
    - [x] No network port published.
    - [x] Docker stdout and stderr isolated.
    
    **Verification:** `protocol-test` target passes initialize, discovery, and tool calls against a synthetic gateway with network disabled and restricted runtime flags. The default production image remains separate.
    
    ### #24 — Read-only mock sandbox verification
    **Labels:** `type:test`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 03,17,23,27
    
    **Description:** Verify mock sandbox account, balance, and transaction calls with read scopes only. Production key and authoritative-view comparison are post-V1 validation, contingent on a restricted key.
    
    **Acceptance criteria:**
    - [x] Mock sandbox account, balance, and short-range transaction calls succeed.
    - [x] Sandbox response shapes match the V1 read models.
    - [x] No sandbox credentials or returned data persisted to repo, issues, or CI.
    - [x] Record only non-sensitive pass/fail and known contract divergences.
    - [x] Confirm configured account restrictions in the Codex acceptance run.
    
    **Remaining work:** Sandbox date limits and paging beyond the short smoke range remain unverified. Bank-side account restriction and production validation are post-V1; use a restricted personal key and record only sanitized results.
    
    ### #25 — V1 documentation, troubleshooting, threat model
    **Labels:** `type:docs`, `area:docs`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 22,27
    
    **Description:** Consolidate README, local setup, Docker instructions, security/privacy posture, commands and maintenance guidance for .NET developer.
    
    **Acceptance criteria:**
    - [x] One-command restore/test/publish instructions.
    - [x] Codex native and Docker configuration examples; future Claude/VS Code examples retained.
    - [x] Clear disclosure that models may send financial data to hosted AI providers.
    - [x] Supported environments, permission management and secret rotation documented.
    - [x] Upgrade path to remote HTTP kept as future ADR, not implemented.
    
    **Remaining work:** Claude Desktop and Copilot behavior remains post-V1 and unverified.
    
    Document the sandbox as the recommended exploration mode, including its mock-data and stateless behavior and the connector's read-only tools.
    
    ### #26 — V1 release gate and tagged build
    **Labels:** `type:chore`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 13,17,19,23,24,25,27
    
    **Description:** Run and document V1 DoD, review security exceptions, tag `v0.1.0` when criteria are met, publish no secrets.
    
    **Acceptance criteria:**
    - [x] All V1 P0 behavior complete; unresolved API contract and hosted CI items documented as limitations or post-V1 gates.
    - [x] Local quality checks, synthetic end-to-end and Docker tests green; CI workflow inspected locally.
    - [x] Codex registration, discovery, and read-tool acceptance passed.
    - [x] No payment permissions or tools in the connector; production key permission validation is post-V1.
    - [x] Read-only mock sandbox smoke report contains no private banking data.
    - [x] Release notes and known limitations published.
    
    **Result:** The local V1 gate passed on 2026-11-24; see [release status](docs/release-status.md) and [release notes](docs/release-notes-v0.1.0.md). Hosted CI requires a GitHub repository and remains post-V1.
    
    ### #27 — Codex and protocol acceptance
    **Labels:** `type:test`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M4
    **Depends on:** 17,23
    
    **Description:** Register the Docker-backed server in Codex and verify exact tool discovery and all three read calls against the read-only mock sandbox. Verify native and Docker stdio separately with controlled synthetic responses. Record only sanitized pass/fail evidence.
    
    **Acceptance criteria:**
    - [x] Codex discovers exactly `get_accounts`, `get_account_balance`, and `get_account_transactions`.
    - [x] Codex invokes all three read tools against the mock sandbox without stdout protocol contamination.
    - [x] Native and Docker stdio protocol tests work with controlled synthetic responses; Docker-backed Codex works with the documented private environment setup.
    - [x] Account restrictions and safe failure behavior are observed without recording returned banking data.
    
    ## Optional post-V1 issues (do not put in V1 release milestone)
    - Claude Desktop and VS Code/Copilot acceptance (#20–21).
    - Restricted production-key and authoritative-view comparison; date and paging contract validation beyond the mock sandbox smoke.
    - Hosted GitHub CI and branch protection after a destination repository exists.
    - Pending transaction endpoint, once verified.
    - Deterministic `get_spending_summary` / categorization and transfer exclusion rules.
    - Secure local persistence and retention lifecycle.
    - Streamable HTTP, remote MCP authorization and ChatGPT connectivity.
    - Desktop packaging / native installer / MCP desktop extension.
    
    ## GitHub project configuration
    
    **Issue templates** (after repository is created): feature, security, defect. **Suggested Project fields:** Status, Priority, Milestone, Size, Target Release. **Views:** Board grouped by Status; Table grouped by Milestone; Blocked issues filter. **Branch naming:** `feat/NN-short-description`, `security/NN-short-description`, `test/NN-short-description`. **PR checks:** CI pass, linked issue, tests for changed behavior, security checklist for banking/API changes.
    
    **Suggested epics (optional):** EPIC-A Secure banking foundation (#03–09), EPIC-B MCP tools (#10–14), EPIC-C Verification and CI (#15–19), EPIC-D Codex delivery and container (#22–27), EPIC-E Additional clients (#20–21). Issue numbers above are *planning identifiers*, not actual GitHub issue numbers. Actual numbers are assigned when created.
    
    ## GitHub CLI import guidance
    
    When a user-owned destination repository is selected, create labels/milestones and issues there. No issues have been created yet. To avoid guessing issue numbers or assuming dependency identifiers, import in order, then rewrite dependency links using the assigned GitHub issue numbers. `ISSUES.json` has not been generated in this checkout; this Markdown backlog is the current import source.
    ✓ • 0ms

## Activity

    $ sed -n '1,260p' README.md && sed -n '1,260p' docs/release-notes-v0.1.0.md
    # Investec MCP
    
    Investec MCP is a .NET 11 stdio server that provides three read-only Investec tools for listing accounts, reading balances, and retrieving transactions. You can try the connector with Investec's stateless mock-data sandbox before configuring a production key.
    
    ## Try sandbox mode
    
    Set the following environment variables for the MCP server process, using sandbox credentials supplied by Investec:
    
    ```text
    INVESTEC_API_ENVIRONMENT=sandbox
    INVESTEC_CLIENT_ID=<sandbox client ID>
    INVESTEC_CLIENT_SECRET=<sandbox client secret>
    INVESTEC_API_KEY=<sandbox API key>
    INVESTEC_SCOPES=accounts balances transactions
    ```
    
    Keep credentials in a private environment or OS secret store. Do not put them in this repository or directly in shared MCP configuration. Sandbox data is mock data and stateless. Calls can be repeated, and balances do not change after sandbox transfers. The connector remains read-only and does not expose transfer, payment, or document tools.
    
    See [Codex setup](docs/codex.md), [sandbox and production configuration](docs/configuration.md), [Docker stdio setup](docs/docker.md), and [security and operations](docs/security.md). Claude Desktop and Copilot setup is documented for a later phase in [native desktop setup](docs/native-clients.md). Banking tool results may be sent by your MCP client to a hosted AI provider; review its data handling before connecting real accounts.
    
    ## Build and run
    
    Install SDK 11.0.100 as pinned in [global.json](global.json). With the .NET Backports repository configured in Ubuntu 22.04 under WSL, run `sudo apt install dotnet-sdk-11.0`. The project also accepts an SDK installed in the repository’s `.dotnet/` directory.
    
    Run these commands from the repository root.
    
    ```sh
    dotnet restore --locked-mode
    dotnet build -c Release
    dotnet test -c Release
    dotnet publish src/InvestecMcp/InvestecMcp.csproj -c Release -o ./publish
    ```
    
    Configure your MCP client to launch the published DLL using an absolute path.
    
    ```sh
    dotnet /ABSOLUTE/PATH/publish/InvestecMcp.dll
    ```
    
    For a project-local SDK, use its absolute `dotnet` path to launch the DLL. The server uses no HTTP listener. Standard output carries MCP messages and standard error carries logs. Native and Docker protocol tests use synthetic responses without Investec credentials.
    
    ## Dependency updates
    
    Projects enable NuGet lock files. Commit each project's `packages.lock.json` generated by a successful restore. Run `dotnet restore --locked-mode` to verify committed locks. When changing a package reference, run `dotnet restore --force-evaluate` and review the resulting lock file changes alongside the reference change.
    
    See [the technical specification](TECHNICAL_SPEC.md) and [the implementation backlog](GITHUB_BACKLOG.md) for the V1 scope.
    # v0.1.0 release notes
    
    The local V1 acceptance record is in [release-status.md](release-status.md).
    
    ## Included
    
    - A local .NET 11 MCP server using stdio with three read-only tools: `get_accounts`, `get_account_balance`, and `get_account_transactions`.
    - Fixed-origin Investec token and GET-only banking gateway, account discovery and a restrictive local allowlist, bounded transaction dates and responses, sanitized error handling, and synthetic protocol tests.
    - Native and Docker launch guides, plus CI checks for locked dependencies, high and critical NuGet advisories, secret patterns, formatting, tests, and Docker protocol behavior.
    - Codex Docker-backed setup, observed three-tool read acceptance, and a read-only mock sandbox smoke run covering the three read paths.
    
    ## Known limitations
    
    - The local Private Bank OpenAPI file returns `meta.totalPages` but defines no request parameter for subsequent transaction pages. The connector reports an incomplete-response error when more pages are indicated; it does not claim full history in that case.
    - The default maximum transaction window is 90 calendar days. Live Investec lookback, boundary, and timezone behavior has not been verified.
    - Account discovery is cached for five minutes. Restart the server after urgent bank-side account or key revocation.
    - Codex acceptance used the published mock sandbox. Native and Docker synthetic protocol tests passed separately. Local account restrictions were observed in a separate Codex run; bank-side account restriction is unverified.
    - Claude Desktop and VS Code/Copilot acceptance, hosted CI, full sandbox date/paging verification, live API acceptance, and production permission verification are post-V1 checks. No GitHub repository or production key is currently configured for those checks.
    ✓ • 0ms

## Activity

    $ sed -n '1,260p' docs/release-status.md && sed -n '1,300p' docs/implementation-plan.md
    # V1 release gate status
    
    This is a sanitized acceptance record for `v0.1.0`. V1 targets Codex and native and Docker protocol checks.
    
    ## Locally verified
    
    - Locked restore and Release build passed with zero warnings. The .NET suite passed 65 tests, including process-level MCP discovery, read calls against synthetic data, account restrictions, and forbidden write-tool checks. Two Docker tests exercise containers when their image environment variables are set; both passed with those variables set.
    - The production Docker image builds as a non-root stdio process with no exposed ports. Both production discovery and synthetic three-tool container protocol checks pass under restricted runtime flags.
    - Formatting, the pinned Gitleaks history and working-tree scans, and production image isolation checks pass locally. CI includes high/critical NuGet audit failures, a redacted secret scan, native tests, and Docker checks.
    - Client setup, sandbox exploration, security posture, and troubleshooting are documented without real credentials or banking responses.
    - A read-only MCP smoke test passed against Investec's published mock sandbox environment for account discovery, balance, and a short transaction range. It recorded pass/fail only and emitted no response payloads.
    - Codex has an enabled local `investecSandbox` stdio server entry. An isolated Codex session called all three read tools against the mock sandbox and reported pass/fail only; its private run log contained no credential values.
    - A second isolated Codex session used a restrictive local account allowlist. Account discovery returned no allowed accounts, and a balance request for a blocked synthetic ID failed before a banking read. Its temporary server entry and private logs were removed.
    
    ## Known limitations and follow-up
    
    - This checkout has no GitHub remote, so hosted CI and repository protections are unverified. V1 is scoped to local Codex and protocol checks; hosted CI remains a delivery follow-up.
    - Claude Desktop and Copilot are not installed for acceptance on this machine. Their setup guides remain for a later phase and are outside the revised V1 gate.
    - Sandbox date boundaries, pagination behavior, and bank-side account restriction still need verification beyond the successful short-range smoke test. Local account restriction was verified in Codex.
    - The local OpenAPI file declares the three read scopes, but live key permission labels and enforcement, transaction date limits, and pagination request behavior remain unconfirmed. Additional or contradictory transaction page metadata returns an incomplete-response error. Full history is not claimed.
    - A restricted production key and live read-only smoke comparison have not been verified. Record only pass/fail and sanitized divergences when this is done.
    
    The local V1 gate passed on 2026-11-24. [Release notes](release-notes-v0.1.0.md) record the included behavior and limitations. Hosted CI, other clients, and production access have separate post-V1 acceptance gates.
    # Investec MCP V1 execution plan
    
    This document turns the tickets in [GITHUB_BACKLOG.md](../GITHUB_BACKLOG.md) into parallel workstreams with explicit handoffs. The backlog remains the source of ticket acceptance criteria. Issue identifiers below refer to its planning IDs.
    
    ## Current state
    
    - **Implemented and locally verified:** stdio server and child-process discovery (#01–02), configuration validation (#04), token provider and read-only gateway (#05–06), account authorization refresh (#07), DTO parsing (#08), typed upstream errors and retry coverage (#09), the three read tools (#10–12), tool allowlist and security checks (#13, #16, #18), token lifecycle tests (#15), and native protocol coverage (#17).
    - **Partially complete:** API research (#03), transaction bounds across future paging behavior (#14), and CI and supply-chain checks (#19). The dependency audit and secret scan run locally; a hosted CI run awaits a repository.
    - **V1 acceptance:** Codex registration and all three mock sandbox read calls passed. A separate Codex run confirmed local account restriction and safe failure. Native and Docker synthetic protocol tests passed. Claude Desktop, Copilot, production-key comparison, and hosted CI are post-V1 work.
    - **Verified locally:** The .NET tests and formatting passed, the production and synthetic Docker images built, and container protocol checks passed with restricted runtime flags. Production image inspection showed a non-root user and no exposed ports. The Docker tests exercise containers when image variables are set.
    
    ## Parallel workstreams and handoffs
    
    | Workstream | Tickets and start condition | Work and handoff |
    | --- | --- | --- |
    | API contract | #03, active now | The local `sa-pb-account-information.yaml` OpenAPI document declares the three read scopes and omitted-date defaults, but no transaction paging request parameter. A mock sandbox smoke test passed account, balance, and transaction reads. Verify date limits, paging, errors, and production key permissions separately. |
    | Transaction completion | #12, #14; proceed with reported incompleteness while #03 paging details are pending | Preserve current date validation and bounds. Once #03 verifies paging, implement page retrieval through the fixed gateway and carry item/byte limits across pages. Otherwise continue returning the existing incomplete-response error when more pages exist. Test limits at exact boundary values and one over. |
    | Authorization verification | #07; locally verified | Five-minute cache expiry, revoked account rejection after refresh, failed-refresh handling, and restrictive local allowlisting are tested. Restart the server after urgent bank-side revocation to clear cached authorization. |
    | CI and supply chain | #19; local checks complete | Locked restore, high/critical NuGet audit gate, redacted Git-history secret scan, build, tests, and Docker smoke checks are configured. Run equivalent local checks for V1; confirm a remote PR run and enable branch protections after a repository exists. |
    | Codex acceptance | #27; V1 release requirement | Docker-backed Codex registration, exact discovery, all three mock sandbox read calls, local account restriction, and safe failure passed. Native and Docker synthetic protocol checks passed separately. Evidence records pass/fail without banking data. |
    | Claude Desktop and VS Code/Copilot | #20–21; post-V1 | Verify the documented client configuration and all three read calls when these clients are installed. Record observed diagnostics without banking data. |
    | Docker delivery | #22–23; locally verified | Production image discovery and synthetic image discovery/calls pass over stdin/stdout without a TTY. The tests use no network, a read-only filesystem, dropped capabilities, and no-new-privileges. CI runs the container checks after building both images. |
    | Operational documentation | #25; complete for V1 | README and setup docs cover native and Docker launch, sandbox exploration, troubleshooting, environments, credential rotation, hosted-model financial-data disclosure, and observed Codex acceptance. |
    | Release | #26; only after all V1 dependencies pass | Review all revised V1 acceptance criteria, record unresolved release blockers and known limitations, verify local checks, Codex, container, and sandbox results, and tag `v0.1.0` only after the release gate passes. |
    
    ## Integration sequence
    
    1. Continue API research, CI scanning, and Codex/Docker acceptance in parallel.
    2. Use verified #03 results to finish paging and limit behavior in #12/#14. Keep DTO, gateway, and MCP tool contracts aligned.
    3. Merge Docker protocol smoke coverage into CI after #23 is ready. Re-run the full native and container checks.
    4. Consolidate documentation from verified Codex results, then complete #24 and the #26 release review.
    
    ## Safety and evidence rules
    
    - Use sandbox credentials only against `https://openapisandbox.investec.com`. Request only `accounts balances transactions` and call only the three read tools. Never exercise sandbox write scopes or endpoints.
    - Do not commit credentials, access tokens, or returned banking data. Record only synthetic fixtures and sanitized pass/fail results.
    - Treat sandbox observations as sandbox evidence. Production key permissions and behavior remain unconfirmed until separately verified.
    - Each workstream handoff includes changed files, checks run, evidence, and unresolved items. Update the matching ticket checkboxes in the backlog only when its acceptance criteria are verified.
    ✓ • 0ms

## Activity

    $ rg -n "TODO|FIXME|TBD|not implemented|not yet|remaining|blocked|follow-up|future|pending|manual|opt-in|acceptance|Definition of Done|\[ \]" . -g '!bin/**' -g '!obj/**' -g '!*.lock.json'
    ./AGENTS.md:5:This checkout contains the V1 design and backlog. Use `TECHNICAL_SPEC.md` for architecture and acceptance criteria, `GITHUB_BACKLOG.md` for ticket dependencies, and `ISSUES.json` for issue import data.
    ./AGENTS.md:24:Use xUnit with a fake `HttpMessageHandler` for Investec responses. Group tests by behavior and use descriptive names such as `GetBalance_RejectsUnauthorizedAccount`. Cover token refresh, account restrictions, redaction, response limits, and MCP discovery and calls through a spawned process. The spec defines behavioral checks without a numeric coverage target. Keep routine tests synthetic and reserve real API smoke tests for explicit opt-in.
    ./GITHUB_BACKLOG.md:8:**V1 scope decision (2026-11-24):** Codex acceptance, native and Docker synthetic protocol checks, read-only mock sandbox smoke, and local quality checks form the release gate. Claude Desktop, VS Code/Copilot, production-key comparison, and a hosted GitHub CI run are deferred until the required clients, key, or repository exist. Existing ticket IDs remain stable for history.
    ./GITHUB_BACKLOG.md:20:| Post-V1 — Additional clients | Client acceptance when installed | 20–21 | Claude Desktop and Copilot pass separately |
    ./GITHUB_BACKLOG.md:42:- [ ] `dotnet restore`, `dotnet build -c Release`, `dotnet test` run on clean checkout.
    ./GITHUB_BACKLOG.md:72:- [ ] Confirm exact permitted scopes and key-level privileges for personal read-only access.
    ./GITHUB_BACKLOG.md:73:- [ ] Confirm account ID handling and transaction history/date limits.
    ./GITHUB_BACKLOG.md:217:- [x] Test guards against accidental future auto-discovery/registration.
    ./GITHUB_BACKLOG.md:299:### #20 — Claude Desktop local installation and manual acceptance
    ./GITHUB_BACKLOG.md:307:- [ ] Claude enumerates exactly three tools.
    ./GITHUB_BACKLOG.md:308:- [ ] All three tools work against mock/sandbox backend.
    ./GITHUB_BACKLOG.md:312:**Remaining work:** Deferred until Claude Desktop is installed. Complete the documented setup and manual acceptance using the synthetic backend, then sandbox if available.
    ./GITHUB_BACKLOG.md:314:Sandbox onboarding is documented in [Local configuration](docs/configuration.md). Verify the Claude Desktop launch with sandbox credentials during acceptance.
    ./GITHUB_BACKLOG.md:316:### #21 — VS Code / Copilot local installation and acceptance
    ./GITHUB_BACKLOG.md:324:- [ ] VS Code Copilot discovers and invokes exactly the three approved tools.
    ./GITHUB_BACKLOG.md:327:- [ ] No real credentials in issue attachments.
    ./GITHUB_BACKLOG.md:329:**Remaining work:** Deferred until a Copilot-enabled client is installed. Complete the documented setup and manual acceptance using the synthetic backend, then sandbox if available.
    ./GITHUB_BACKLOG.md:331:Sandbox onboarding is documented in [Local configuration](docs/configuration.md). Verify the VS Code/Copilot launch with sandbox credentials during acceptance.
    ./GITHUB_BACKLOG.md:374:- [x] Confirm configured account restrictions in the Codex acceptance run.
    ./GITHUB_BACKLOG.md:387:- [x] Codex native and Docker configuration examples; future Claude/VS Code examples retained.
    ./GITHUB_BACKLOG.md:390:- [x] Upgrade path to remote HTTP kept as future ADR, not implemented.
    ./GITHUB_BACKLOG.md:406:- [x] Codex registration, discovery, and read-tool acceptance passed.
    ./GITHUB_BACKLOG.md:413:### #27 — Codex and protocol acceptance
    ./GITHUB_BACKLOG.md:427:- Claude Desktop and VS Code/Copilot acceptance (#20–21).
    ./GITHUB_BACKLOG.md:431:- Deterministic `get_spending_summary` / categorization and transfer exclusion rules.
    ./docs/implementation-plan.md:3:This document turns the tickets in [GITHUB_BACKLOG.md](../GITHUB_BACKLOG.md) into parallel workstreams with explicit handoffs. The backlog remains the source of ticket acceptance criteria. Issue identifiers below refer to its planning IDs.
    ./docs/implementation-plan.md:8:- **Partially complete:** API research (#03), transaction bounds across future paging behavior (#14), and CI and supply-chain checks (#19). The dependency audit and secret scan run locally; a hosted CI run awaits a repository.
    ./docs/implementation-plan.md:9:- **V1 acceptance:** Codex registration and all three mock sandbox read calls passed. A separate Codex run confirmed local account restriction and safe failure. Native and Docker synthetic protocol tests passed. Claude Desktop, Copilot, production-key comparison, and hosted CI are post-V1 work.
    ./docs/implementation-plan.md:17:| Transaction completion | #12, #14; proceed with reported incompleteness while #03 paging details are pending | Preserve current date validation and bounds. Once #03 verifies paging, implement page retrieval through the fixed gateway and carry item/byte limits across pages. Otherwise continue returning the existing incomplete-response error when more pages exist. Test limits at exact boundary values and one over. |
    ./docs/implementation-plan.md:20:| Codex acceptance | #27; V1 release requirement | Docker-backed Codex registration, exact discovery, all three mock sandbox read calls, local account restriction, and safe failure passed. Native and Docker synthetic protocol checks passed separately. Evidence records pass/fail without banking data. |
    ./docs/implementation-plan.md:23:| Operational documentation | #25; complete for V1 | README and setup docs cover native and Docker launch, sandbox exploration, troubleshooting, environments, credential rotation, hosted-model financial-data disclosure, and observed Codex acceptance. |
    ./docs/implementation-plan.md:24:| Release | #26; only after all V1 dependencies pass | Review all revised V1 acceptance criteria, record unresolved release blockers and known limitations, verify local checks, Codex, container, and sandbox results, and tag `v0.1.0` only after the release gate passes. |
    ./docs/implementation-plan.md:28:1. Continue API research, CI scanning, and Codex/Docker acceptance in parallel.
    ./docs/implementation-plan.md:38:- Each workstream handoff includes changed files, checks run, evidence, and unresolved items. Update the matching ticket checkboxes in the backlog only when its acceptance criteria are verified.
    ./docs/security.md:23:## Scope and future transport
    ./docs/release-status.md:3:This is a sanitized acceptance record for `v0.1.0`. V1 targets Codex and native and Docker protocol checks.
    ./docs/release-status.md:13:- A second isolated Codex session used a restrictive local account allowlist. Account discovery returned no allowed accounts, and a balance request for a blocked synthetic ID failed before a banking read. Its temporary server entry and private logs were removed.
    ./docs/release-status.md:15:## Known limitations and follow-up
    ./docs/release-status.md:17:- This checkout has no GitHub remote, so hosted CI and repository protections are unverified. V1 is scoped to local Codex and protocol checks; hosted CI remains a delivery follow-up.
    ./docs/release-status.md:18:- Claude Desktop and Copilot are not installed for acceptance on this machine. Their setup guides remain for a later phase and are outside the revised V1 gate.
    ./docs/release-status.md:23:The local V1 gate passed on 2026-11-24. [Release notes](release-notes-v0.1.0.md) record the included behavior and limitations. Hosted CI, other clients, and production access have separate post-V1 acceptance gates.
    ./docs/native-clients.md:13:The server targets any host with a compatible .NET 11 runtime; this checkout has been exercised under Ubuntu in WSL. The Windows and macOS desktop configurations below are setup targets, pending manual acceptance on those hosts.
    ./docs/native-clients.md:30:Fully quit and reopen Claude Desktop after changing the file or the process environment. In the chat composer, open **+ → Connectors** to find the local server and its tools. Depending on the desktop version, connection status and logs are under **Settings → Desktop app → Extensions** or **Settings → Developer**. These steps follow [Anthropic's local MCP guidance](https://support.claude.com/en/articles/10949351-getting-started-with-local-mcp-servers-on-claude-desktop) and the [MCP host setup reference](https://py.sdk.modelcontextprotocol.io/get-started/real-host/).
    ./docs/native-clients.md:53:### Synthetic desktop acceptance
    ./docs/native-clients.md:89:This test executable needs no Investec credentials and returns only invented account and transaction data. It is for acceptance testing only; do not deploy it as the production connector. Fully restart the client, then confirm exactly the three read tools appear. Call `get_accounts` and use its `synthetic-account` ID for `get_account_balance`. Call `get_account_transactions` for that ID with both dates set to today's `YYYY-MM-DD` date. Confirm all three succeed, while an unknown account ID and a write-tool name such as `transfer_money` fail. Remove the temporary `investecSynthetic` entry after acceptance.
    ./docs/native-clients.md:91:Then use the production server with restricted Investec sandbox credentials. In each desktop client, repeat discovery and all three read calls against one authorized sandbox account and a short date range. Record pass/fail only; do not save responses or screenshots with banking data. Production account acceptance requires a separately restricted production key.
    ./docs/release-notes-v0.1.0.md:3:The local V1 acceptance record is in [release-status.md](release-status.md).
    ./docs/release-notes-v0.1.0.md:10:- Codex Docker-backed setup, observed three-tool read acceptance, and a read-only mock sandbox smoke run covering the three read paths.
    ./docs/release-notes-v0.1.0.md:17:- Codex acceptance used the published mock sandbox. Native and Docker synthetic protocol tests passed separately. Local account restrictions were observed in a separate Codex run; bank-side account restriction is unverified.
    ./docs/release-notes-v0.1.0.md:18:- Claude Desktop and VS Code/Copilot acceptance, hosted CI, full sandbox date/paging verification, live API acceptance, and production permission verification are post-V1 checks. No GitHub repository or production key is currently configured for those checks.
    ./docs/codex.md:1:# Codex setup and acceptance
    ./docs/codex.md:26:Local acceptance on 2026-11-24: the registered Codex sandbox server completed account, balance, and short-range transaction tool calls and returned a pass/fail-only result. The private run log contained all three tool events and no sandbox credential values. This verifies Codex with mock sandbox data; it does not establish production-key permissions or complete transaction history.
    ./TECHNICAL_SPEC.md:3:**Status:** Implemented V1 baseline; local release acceptance passed
    ./TECHNICAL_SPEC.md:12:The upstream Python project provides Investec API access through MCP, but the intended maintainer uses C# and TypeScript. V1 reimplements the *read-only* subset as a manageable single .NET project. Codex launches the server over `stdio` to retrieve authorized Investec account lists, balances, and transaction history without any exposed mechanism to transfer funds. Claude Desktop and VS Code/Copilot setup remains documented for a later acceptance phase.
    ./TECHNICAL_SPEC.md:20:6. Unit, protocol, and security tests pass locally without live credentials. The CI workflow is ready for a future hosted repository.
    ./TECHNICAL_SPEC.md:23:No payments/transfers, beneficiaries, profiles, documents, databases, persistent transaction caching, autonomous analytics, scheduling, public hosting, OAuth login for MCP clients, marketplace publication, multi-tenancy, or ChatGPT remote connector in V1. Claude Desktop/Copilot acceptance, production-key comparison, and hosted GitHub CI are post-V1 validation work. Do not add generic HTTP request or arbitrary URL tools. Financial aggregation can be added later as deterministic services.
    ./TECHNICAL_SPEC.md:38:| Account transactions accept optional dates, type, pending flag | Unbounded queries and inconsistent pending behavior | Required date range with server-side upper bound; pending a separate later tool |
    ./TECHNICAL_SPEC.md:41:The upstream project documents 16 tools. The three V1 P0 tools map to its `get_accounts`, `get_account_balance`, and `get_account_transactions`. `get_pending_transactions` is P1 *only after* the current Investec endpoint is validated.
    ./TECHNICAL_SPEC.md:149:**Input:** `accountId: string`, `fromDate: YYYY-MM-DD`, `toDate: YYYY-MM-DD`, optional `transactionType` only if upstream API defines accepted values. V1 excludes generic `includePending` until the precise Investec behavior is verified. **Constraints:** required dates; `fromDate <= toDate`; upper bound default 90 days (configurable tighter), future end date rejected or capped with an explicit indication; maximum results/response bytes enforced; page/continuation handling only after API contract verification. A result must explicitly indicate `truncated` and `nextPage` or equivalent if the source is incomplete; never silently present a partial result as complete.
    ./TECHNICAL_SPEC.md:153:### Optional P1: `get_pending_transactions`
    ./TECHNICAL_SPEC.md:154:Include only after endpoint, semantics, posting behavior, and de-duplication rules are confirmed. Do not conflate posted and pending in financial summaries.
    ./TECHNICAL_SPEC.md:175:| Hosted model sees sensitive data | Return minimum required fields, document that locally hosted MCP does **not** imply local AI processing; obtain user acceptance of provider data handling |
    ./TECHNICAL_SPEC.md:184:- Provide opt-in verbose debug logging with identical redaction rules.
    ./TECHNICAL_SPEC.md:214:Use the Docker registration in [Codex setup](docs/codex.md). V1 acceptance records actual Codex tool discovery and read calls against the read-only mock sandbox, plus native and Docker protocol calls against the synthetic backend.
    ./TECHNICAL_SPEC.md:262:Send crafted path/account IDs, far-future/unbounded date ranges, script-like and model-instruction transaction descriptions, sentinel `CLIENT_SECRET` in upstream exception bodies, 401/403/429/500, massive payload, attempted payment tool invocation. Assert no banking write requests and no leak in output/logs.
    ./TECHNICAL_SPEC.md:264:### Production API manual smoke tests (post-V1, explicit opt-in)
    ./TECHNICAL_SPEC.md:270:For V1 without a hosted repository, run the equivalent local checks and inspect the workflow. A hosted green run becomes an acceptance gate when a repository is created.
    ./TECHNICAL_SPEC.md:272:## 11. Definition of Done for V1
    ./TECHNICAL_SPEC.md:285:Claude Desktop/Copilot manual acceptance and production-key validation are post-V1 checks. Production access requires fresh confirmation of key scopes, account restrictions, date and paging behavior, and sanitized pass/fail evidence.
    ./TECHNICAL_SPEC.md:312:- Whether pending-transactions endpoint is available for the personal banking API product.
    ./TECHNICAL_SPEC.md:314:- Claude Desktop and VS Code versions/enabled MCP features on a future target machine (post-V1).
    ./docs/investec-api-contract.md:25:The OpenAPI transaction operation filters by `postingDate` and accepts `fromDate` and `toDate` query strings. If omitted, it documents defaults of today minus 180 days and today, respectively. This connector requires both dates and limits the window to 90 calendar days by default, so it never relies on those broader upstream defaults. The OpenAPI file does not specify a maximum lookback or span, boundary inclusivity, timezone, or future-date handling; these still need sandbox and production verification. Posting date is when the transaction affects the account balance, while transaction date is when the underlying activity occurred. [Private Bank OpenAPI transaction operation](sa-pb-account-information.yaml) · [Investec transaction quickstart](https://investec.gitbook.io/programmable-banking-community-wiki/get-started/api-quick-start-guide/how-to-get-your-transaction-history)
    ./docs/investec-api-contract.md:27:The OpenAPI response schema includes `meta.totalPages`, but the transaction operation declares no page, size, offset, or continuation query parameter. It also declares optional `transactionType` and `includePending`; the latter is described as including pending transactions when `true`. A separate pending-transactions endpoint exists. The public quickstart mentions pagination without defining the request contract. Automatic paging remains deferred until Investec confirms its request parameters, numbering, size limits, and ordering. A response with more than one total page, or contradictory `currentPage` metadata if that extension appears, is rejected before any balance lookup or MCP output. Route any future page request through the fixed gateway. [Private Bank OpenAPI transaction operation](sa-pb-account-information.yaml) · [Transaction quickstart](https://investec.gitbook.io/programmable-banking-community-wiki/get-started/api-quick-start-guide/how-to-get-your-transaction-history)
    ./docs/investec-api-contract.md:35:Investec offers a mock-data sandbox at `https://openapisandbox.investec.com`. Its portal points users to the sandbox credential guide, and the local OpenAPI file includes published mock credentials. The opt-in `SandboxSmokeTests` test passed MCP initialize, discovery, account listing, balance, and transaction calls using only the three read scopes and endpoints. It did not validate transaction date boundaries, paging, or bank-side account restrictions. Production key-level restrictions require separate confirmation with a personal connection restricted to approved accounts and read permissions. [Investec sandbox guide](https://developer.investec.com/individuals)
    ./docs/investec-api-contract.md:40:| #08, #09, #15 | Confirm optional and nullable fields, exact error envelopes, and throttle headers. The published success examples support DTO work while these checks are pending. |
    ./docs/investec-api-contract.md:41:| #12, #14, #24 | The Python tooling exposes transaction filters and pending transactions. Verify accepted filter names and values, date defaults and retention, and the paging contract before adopting any of those upstream behaviors. |
    ./docs/sa-pb-account-information.yaml:275:    - **Enhancement**: Added an additional pending transactions endpoint `/za/pb/v1/accounts/{accountId}/pending-transactions`
    ./docs/sa-pb-account-information.yaml:326:      history, pending transactions, and associated beneficiaries.
    ./docs/sa-pb-account-information.yaml:467:        - If you want to include pending transactions, use the
    ./docs/sa-pb-account-information.yaml:589:  /za/pb/v1/accounts/{accountId}/pending-transactions:
    ./docs/sa-pb-account-information.yaml:592:      description: Get the pending transactions for a specified account.
    ./docs/sa-pb-account-information.yaml:626:                  self: https://openapi.investec.com/za/pb/v1/accounts/{accountId}/pending-transactions
    ./docs/sa-pb-account-information.yaml:1971:                      \ Usage: If transaction entry status is pending and value
    ./docs/sa-pb-account-information.yaml:1986:                      Usage: If transaction entry status is pending and value
    ./docs/sa-pb-account-information.yaml:2001:                      Usage: If transaction entry status is pending and value
    ./docs/sa-pb-account-information.yaml:2108:                  Usage: If transaction entry status is pending and value date
    ./docs/sa-pb-account-information.yaml:2123:                  Usage: If transaction entry status is pending and value date
    ./docs/sa-pb-account-information.yaml:2138:                  Usage: If transaction entry status is pending and value date
    ./docs/sa-pb-account-information.yaml:2219:            Usage: If transaction entry status is pending and value date is
    ./docs/sa-pb-account-information.yaml:2234:            Usage: If transaction entry status is pending and value date is
    ./docs/sa-pb-account-information.yaml:2249:            Usage: If transaction entry status is pending and value date is
    ./docs/sa-pb-account-information.yaml:2322:                      Usage: If transaction entry status is pending and value
    ./docs/sa-pb-account-information.yaml:2394:                  Usage: If transaction entry status is pending and value date
    ./docs/sa-pb-account-information.yaml:2442:            Usage: If transaction entry status is pending and value date is
    ./tests/InvestecMcp.Tests/InvestecResponseParserTests.cs:73:            {"data":{"accountId":"opaque-id","currentBalance":123.456789,"futureField":"value"},"newEnvelopeField":true}
    ✓ • 0ms

## Activity

    $ sed -n '1,180p' GITHUB_BACKLOG.md
    # GitHub Implementation Backlog — Investec MCP V1
    
    **Target repository:** New user-controlled repository (not specified; do not write issues to upstream).
    **Baseline:** `TECHNICAL_SPEC.md` (2026-11-24).
    **Process:** Create six V1 milestone labels (M0–M5) and a Post-V1 milestone, epics as tracking issues, and the issue-ready tasks below. All tasks link to the technical specification.
    **Estimation:** S ≤ 2h, M 2–4h, L 4–8h, XL >8h (split XL if discovered).
    
    **V1 scope decision (2026-11-24):** Codex acceptance, native and Docker synthetic protocol checks, read-only mock sandbox smoke, and local quality checks form the release gate. Claude Desktop, VS Code/Copilot, production-key comparison, and a hosted GitHub CI run are deferred until the required clients, key, or repository exist. Existing ticket IDs remain stable for history.
    
    ## Milestones / critical path
    
    | Milestone | Goal | Issues | Gate |
    |---|---|---|---|
    | M0 — Architecture and baseline | Establish repo and API feasibility | 01–04 | Compiles, contract fixtures available |
    | M1 — Read-only Investec foundation | Credential and banking gateway | 05–09 | No write paths, fake account GET works |
    | M2 — MCP read tools | Reliable client-facing contracts | 10–14 | Three tools, bounds and auth enforced |
    | M3 — Security and testing | Robust protocol and adversarial coverage | 15–19 | Automated tests and clean logs |
    | M4 — Codex and Docker | Deploy/install locally | 22–23, 27 | Codex plus native and Docker protocol checks pass |
    | M5 — Release | Final validation, documentation | 24–26 | Revised V1 definition of done achieved |
    | Post-V1 — Additional clients | Client acceptance when installed | 20–21 | Claude Desktop and Copilot pass separately |
    
    **Dependency chain:** 01 → 02 → 05 → 06 → 07 → 10 → 11/12 → 13 → 17 → 22/23 and 27 → 24 → 26. Other tasks are parallelizable as indicated. #20–21 are post-V1 and do not block #26.
    
    ## Label taxonomy
    
    - **type:** `type:feature`, `type:security`, `type:test`, `type:docs`, `type:chore`, `type:research`, `type:ci`
    - **area:** `area:hosting`, `area:investec-api`, `area:auth`, `area:tools`, `area:testing`, `area:docker`, `area:docs`
    - **priority:** `priority:P0` (release blocker), `priority:P1` (required for polish), `priority:P2` (deferred)
    - **size:** `size:S`, `size:M`, `size:L`
    - **status/project board:** `Backlog`, `Ready`, `In Progress`, `Review`, `Done` (prefer Projects fields, not labels)
    
    ## Issue-ready tickets
    
    ### #01 — Bootstrap .NET 11 solution and baseline repository
    **Labels:** `type:chore`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** None
    
    **Description:** Create a new repository with one production `.NET 11` executable project and one test project. Add `.slnx`, pinned SDK `global.json`, `.editorconfig`, gitignore, dependency lock policy, and base README. No Python in runtime.
    
    **Acceptance criteria:**
    - [ ] `dotnet restore`, `dotnet build -c Release`, `dotnet test` run on clean checkout.
    - [x] Production app uses Generic Host, DI and official `ModelContextProtocol` SDK for `stdio`.
    - [x] No listener is opened on an HTTP port.
    - [x] stdout reserved exclusively for MCP protocol messages.
    - [x] No secrets in example config or history, as checked by the pinned scanner locally.
    
    ### #02 — Register MCP stdio server and deterministic tool discovery test
    **Labels:** `type:feature`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** 01
    
    **Description:** Configure server hosting using current pinned C# SDK; add a test-only tool first and protocol harness; later replace with approved tools.
    
    **Acceptance criteria:**
    - [x] MCP `initialize` and `tools/list` succeed via a real child process.
    - [x] Server starts/stops cleanly under cancellation.
    - [x] Stderr logs do not corrupt stdout JSON-RPC.
    - [x] Tool discovery test wired into CI.
    
    ### #03 — Investigate current Investec API contract and credential permissions
    **Labels:** `type:research`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** None
    
    **Description:** Verify account, balance, transaction, token endpoint request and response schema, permissions, pagination, filtering, transaction date rules, errors, sandbox availability. Capture **synthetic** fixtures only.
    
    **Research:** [Investec Private Banking API contract](docs/investec-api-contract.md)
    
    **Acceptance criteria:**
    - [x] Document source URLs and verified endpoint schemas.
    - [ ] Confirm exact permitted scopes and key-level privileges for personal read-only access.
    - [ ] Confirm account ID handling and transaction history/date limits.
    - [x] Record unresolved differences from Python upstream as issues.
    - [x] No real tokens or financial data committed.
    
    **Remaining work:** The local Private Bank OpenAPI 1.0.1 file declares the three read scopes and omitted-date defaults, but key permission labels, live scope enforcement, transaction date limits, and upstream error details need sandbox or production verification. The document declares no transaction paging request parameter despite returning `meta.totalPages`; obtain that contract from Investec before automatic paging.
    
    ### #04 — Configuration validation and safe local secret loading
    **Labels:** `type:security`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M0
    **Depends on:** 01
    
    **Description:** Typed options; fail-fast when credentials missing, write scopes configured, base URL invalid, range/response caps unsafely large. Adopt environment variables and optional OS secret-store documentation.
    
    **Acceptance criteria:**
    - [x] Only approved production/sandbox base URL is accepted.
    - [x] `transfers` and `beneficiarypayments` scopes are rejected.
    - [x] No full secrets displayed in exceptions or logs.
    - [x] `.env` excluded by Git and Docker contexts.
    - [x] Tests cover invalid/missing settings.
    
    ### #05 — Implement client-credentials token provider
    **Labels:** `type:feature`, `area:auth`, `priority:P0`, `size:L`
    **Milestone:** M1
    **Depends on:** 03,04
    
    **Description:** OAuth client credentials flow against fixed Investec token URL with `x-api-key`; cache in memory only; refresh with `TimeProvider`, expiry buffer and concurrency lock.
    
    **Acceptance criteria:**
    - [x] Correct form data and auth headers in mock handler.
    - [x] Multiple simultaneous requests perform one token refresh.
    - [x] Expired token refreshes and invalid credentials fail safely.
    - [x] No token leak into logs/output.
    - [x] Cancellation and timeout covered.
    
    ### #06 — Build read-only endpoint gateway with HttpClientFactory
    **Labels:** `type:security`, `area:investec-api`, `priority:P0`, `size:L`
    **Milestone:** M1
    **Depends on:** 03,05
    
    **Description:** Implement allowlisted GET requests for accounts, balances, transactions, independent of MCP tools; use fixed origin and typed endpoint builders. Token POST remains isolated within auth service.
    
    **Acceptance criteria:**
    - [x] No generic arbitrary-method or arbitrary-URL API exposed.
    - [x] No POST/PUT/PATCH/DELETE banking requests can be produced.
    - [x] HTTPS origin and endpoint whitelist verified in fake HTTP tests.
    - [x] Timeouts and cancellation propagate; 429/5xx retry bounded.
    - [x] Mocked transaction/balance GET returns typed envelopes.
    
    ### #07 — Implement account discovery and authorization policy
    **Labels:** `type:security`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M1
    **Depends on:** 06
    
    **Description:** Derive account IDs from authenticated account endpoint and intersect with optional user-configured additional allowlist. No tool may bypass this policy.
    
    **Acceptance criteria:**
    - [x] Unknown account IDs rejected without network call to account-specific endpoint.
    - [x] Account IDs never treated as raw URL path segments.
    - [x] Empty allowed set denies account-specific access.
    - [x] Restrictive local allowlist cannot increase bank-provided authorization.
    - [x] Refresh behavior documented and tested.
    
    ### #08 — Typed Investec DTOs and response contract mapping
    **Labels:** `type:feature`, `area:investec-api`, `priority:P0`, `size:L`
    **Milestone:** M1
    **Depends on:** 03,06
    
    **Description:** Model account, balance, transaction response envelopes; preserve decimals, dates, currency, transaction state and API pagination fields. Distinguish missing from zero.
    
    **Acceptance criteria:**
    - [x] Synthetic Investec fixture deserialization tests pass.
    - [x] Unknown upstream JSON fields tolerated, required field problems surfaced safely.
    - [x] Money never parsed through binary floating point.
    - [x] Raw account numbers excluded from model output by default.
    - [x] No false completeness if API returns limited data.
    
    ### #09 — Typed sanitized upstream errors and transient retry policy
    **Labels:** `type:security`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M1
    **Depends on:** 05,06
    
    **Description:** Convert HTTP errors into safe stable error codes and structured logs; optional bounded 401 refresh retry; honor 429 limits.
    
    **Acceptance criteria:**
    - [x] Defined mapping for 400,401,403,404,429,5xx, network timeout, malformed response.
    - [x] Upstream response bodies not surfaced to AI unchecked.
    - [x] No unbounded retry loop.
    - [x] All messages redact a supplied secret sentinel.
    
    ### #10 — Implement `get_accounts` MCP tool
    **Labels:** `type:feature`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 02,07,08
    
    **Description:** No-argument tool emits sanitized list of authorized accounts with stable schema and read-only annotation.
    
    **Acceptance criteria:**
    - [x] Tool listed as `get_accounts` with no user arguments.
    - [x] Returns account ID and safe labels, no raw credentials.
    - [x] Empty list valid.
    - [x] Unauthorized accounts filtered by policy.
    - [x] Contract tests match schema.
    
    ### #11 — Implement `get_account_balance` MCP tool
    **Labels:** `type:feature`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 07,08,10
    
    ✓ • 0ms

## Activity

    $ sed -n '361,480p' GITHUB_BACKLOG.md
    
    ### #24 — Read-only mock sandbox verification
    **Labels:** `type:test`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 03,17,23,27
    
    **Description:** Verify mock sandbox account, balance, and transaction calls with read scopes only. Production key and authoritative-view comparison are post-V1 validation, contingent on a restricted key.
    
    **Acceptance criteria:**
    - [x] Mock sandbox account, balance, and short-range transaction calls succeed.
    - [x] Sandbox response shapes match the V1 read models.
    - [x] No sandbox credentials or returned data persisted to repo, issues, or CI.
    - [x] Record only non-sensitive pass/fail and known contract divergences.
    - [x] Confirm configured account restrictions in the Codex acceptance run.
    
    **Remaining work:** Sandbox date limits and paging beyond the short smoke range remain unverified. Bank-side account restriction and production validation are post-V1; use a restricted personal key and record only sanitized results.
    
    ### #25 — V1 documentation, troubleshooting, threat model
    **Labels:** `type:docs`, `area:docs`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 22,27
    
    **Description:** Consolidate README, local setup, Docker instructions, security/privacy posture, commands and maintenance guidance for .NET developer.
    
    **Acceptance criteria:**
    - [x] One-command restore/test/publish instructions.
    - [x] Codex native and Docker configuration examples; future Claude/VS Code examples retained.
    - [x] Clear disclosure that models may send financial data to hosted AI providers.
    - [x] Supported environments, permission management and secret rotation documented.
    - [x] Upgrade path to remote HTTP kept as future ADR, not implemented.
    
    **Remaining work:** Claude Desktop and Copilot behavior remains post-V1 and unverified.
    
    Document the sandbox as the recommended exploration mode, including its mock-data and stateless behavior and the connector's read-only tools.
    
    ### #26 — V1 release gate and tagged build
    **Labels:** `type:chore`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 13,17,19,23,24,25,27
    
    **Description:** Run and document V1 DoD, review security exceptions, tag `v0.1.0` when criteria are met, publish no secrets.
    
    **Acceptance criteria:**
    - [x] All V1 P0 behavior complete; unresolved API contract and hosted CI items documented as limitations or post-V1 gates.
    - [x] Local quality checks, synthetic end-to-end and Docker tests green; CI workflow inspected locally.
    - [x] Codex registration, discovery, and read-tool acceptance passed.
    - [x] No payment permissions or tools in the connector; production key permission validation is post-V1.
    - [x] Read-only mock sandbox smoke report contains no private banking data.
    - [x] Release notes and known limitations published.
    
    **Result:** The local V1 gate passed on 2026-11-24; see [release status](docs/release-status.md) and [release notes](docs/release-notes-v0.1.0.md). Hosted CI requires a GitHub repository and remains post-V1.
    
    ### #27 — Codex and protocol acceptance
    **Labels:** `type:test`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M4
    **Depends on:** 17,23
    
    **Description:** Register the Docker-backed server in Codex and verify exact tool discovery and all three read calls against the read-only mock sandbox. Verify native and Docker stdio separately with controlled synthetic responses. Record only sanitized pass/fail evidence.
    
    **Acceptance criteria:**
    - [x] Codex discovers exactly `get_accounts`, `get_account_balance`, and `get_account_transactions`.
    - [x] Codex invokes all three read tools against the mock sandbox without stdout protocol contamination.
    - [x] Native and Docker stdio protocol tests work with controlled synthetic responses; Docker-backed Codex works with the documented private environment setup.
    - [x] Account restrictions and safe failure behavior are observed without recording returned banking data.
    
    ## Optional post-V1 issues (do not put in V1 release milestone)
    - Claude Desktop and VS Code/Copilot acceptance (#20–21).
    - Restricted production-key and authoritative-view comparison; date and paging contract validation beyond the mock sandbox smoke.
    - Hosted GitHub CI and branch protection after a destination repository exists.
    - Pending transaction endpoint, once verified.
    - Deterministic `get_spending_summary` / categorization and transfer exclusion rules.
    - Secure local persistence and retention lifecycle.
    - Streamable HTTP, remote MCP authorization and ChatGPT connectivity.
    - Desktop packaging / native installer / MCP desktop extension.
    
    ## GitHub project configuration
    
    **Issue templates** (after repository is created): feature, security, defect. **Suggested Project fields:** Status, Priority, Milestone, Size, Target Release. **Views:** Board grouped by Status; Table grouped by Milestone; Blocked issues filter. **Branch naming:** `feat/NN-short-description`, `security/NN-short-description`, `test/NN-short-description`. **PR checks:** CI pass, linked issue, tests for changed behavior, security checklist for banking/API changes.
    
    **Suggested epics (optional):** EPIC-A Secure banking foundation (#03–09), EPIC-B MCP tools (#10–14), EPIC-C Verification and CI (#15–19), EPIC-D Codex delivery and container (#22–27), EPIC-E Additional clients (#20–21). Issue numbers above are *planning identifiers*, not actual GitHub issue numbers. Actual numbers are assigned when created.
    
    ## GitHub CLI import guidance
    
    When a user-owned destination repository is selected, create labels/milestones and issues there. No issues have been created yet. To avoid guessing issue numbers or assuming dependency identifiers, import in order, then rewrite dependency links using the assigned GitHub issue numbers. `ISSUES.json` has not been generated in this checkout; this Markdown backlog is the current import source.
    ✓ • 0ms

## Activity

    $ sed -n '240,340p' TECHNICAL_SPEC.md
    }
    ```
    Prefer the **Copilot user** config at `~/.copilot/mcp-config.json` (or `$COPILOT_HOME/mcp-config.json`) for personal banking to avoid sharing a sensitive connector setting in a workspace repo. Current Copilot sessions use the portable `mcpServers` format; the older `.vscode/mcp.json` `servers` format is editor-managed compatibility. Ensure the `dotnet` executable is available to both hosts. For development, process startup can use project `dotnet run`, but published DLL is the repeatable target.
    
    ### Docker
    - Multi-stage Dockerfile: .NET 11 SDK build, .NET 11 runtime final; pinned base image digest in release CI when feasible.
    - Run as non-root; use `ENTRYPOINT ["dotnet","InvestecMcp.dll"]`.
    - Container uses `stdin/stdout` directly; **no `EXPOSE`** and no SSE/HTTP port.
    - Launch: `docker run --rm -i --env-file /PRIVATE/PATH/investec.env --read-only --cap-drop=ALL --security-opt=no-new-privileges investec-mcp:v1` (adjust writable temp requirements and rootless support per host).
    - When configured through MCP clients, pass `command: docker` and `args: ["run","--rm","-i", ...]`; no `-d`, no `-t`. Host clients must be able to access Docker daemon; document Docker Desktop constraints.
    - `docker build` never copies `.env`, keys or test recordings.
    - Add smoke test: Docker process starts, responds to `initialize` and tool discovery using synthetic/fake banking backend or contract harness, and stdout contains only protocol messages.
    
    ## 10. Tests and quality gates
    
    ### Unit
    Options validation (reject payment scopes and malformed URLs); token refresh/expiry and parallel refresh; HTTP timeout; retries and throttling; monetary JSON parsing; field redaction; date windows; unauthorized account IDs; empty results and malformed API responses.
    
    ### Integration / protocol
    Start compiled executable with a real MCP client library or protocol harness; call `initialize`, `tools/list`, and `tools/call` using fake Investec responses. Assert exactly three P0 tools, correct input schemas, structured result shapes, no stdout pollution, cancellation and clean shutdown. Test both native and Docker builds.
    
    ### Security/adversarial
    Send crafted path/account IDs, far-future/unbounded date ranges, script-like and model-instruction transaction descriptions, sentinel `CLIENT_SECRET` in upstream exception bodies, 401/403/429/500, massive payload, attempted payment tool invocation. Assert no banking write requests and no leak in output/logs.
    
    ### Production API manual smoke tests (post-V1, explicit opt-in)
    With a newly created *read-only* personal API key and only consented accounts: validate live accounts, balances, and bounded transactions against Investec app/export; redact screenshots, do not record raw data in CI. Sandbox first when possible. No automated live CI.
    
    ### CI workflow
    On PR and main: restore with locked dependencies, format check, build, unit + protocol tests, security static scan and secret scan, Docker build + synthetic smoke test. No secrets needed. Set branch protection / required green checks after repo exists.
    
    For V1 without a hosted repository, run the equivalent local checks and inspect the workflow. A hosted green run becomes an acceptance gate when a repository is created.
    
    ## 11. Definition of Done for V1
    
    - [x] .NET 11 app starts correctly under Codex through Docker; native and Docker MCP protocol checks pass.
    - [x] Exactly three read-only MCP tools discovered and functioning.
    - [x] Mock sandbox access and synthetic fixtures confirm local selected-account restrictions; unknown IDs rejected pre-HTTP.
    - [x] Payment/transfer paths unavailable in tools, service interface, and route allowlist; production key scopes require post-V1 validation.
    - [x] Credential/token lifecycle, timeouts, limits and errors are tested.
    - [x] No sensitive stdout logging; secret sanitization verified.
    - [x] Native and Docker E2E tests pass with synthetic fixtures.
    - [x] `README`, local setup, security caveats, Docker launch and troubleshooting documented.
    - [x] Read-only mock sandbox smoke test recorded as pass/fail only (no raw financial data).
    - [x] Local build, test, format, dependency, secret-scan, and Docker checks pass; hosted CI is required once a GitHub repository exists.
    
    Claude Desktop/Copilot manual acceptance and production-key validation are post-V1 checks. Production access requires fresh confirmation of key scopes, account restrictions, date and paging behavior, and sanitized pass/fail evidence.
    
    ## 12. Decision records
    
    **ADR-001 C# instead of Python:** Developer maintainability and extension speed outweigh small initial port cost. Python upstream serves as reference, not production dependency.
    **ADR-002 Single app:** One .NET executable minimizes deployment complexity. Tests separate as needed.
    **ADR-003 Local stdio:** Compatible with Codex without remote attack surface or OAuth server burden.
    **ADR-004 Read-only by construction:** Three independent controls: Investec key permissions, gateway GET/route allowlist, MCP tool discovery.
    **ADR-005 No database:** Avoid data duplication and retention risk in personal connector V1.
    **ADR-006 Docker optional runtime:** Native execution remains primary for Codex; Docker must be equally secure and testable.
    
    ## 13. Delivery sequence and risks
    
    1. Confirm Investec key provisioning and API contract in sandbox.
    2. Bootstrap .NET host and protocol tests.
    3. Implement secure token acquisition + read-only client.
    4. Implement typed account and transaction tools and validation.
    5. Establish security/adversarial tests and CI.
    6. Validate Codex native use and synthetic protocol calls.
    7. Package/test Docker stdio; complete read-only mock sandbox smoke test.
    8. After V1, validate Claude/Copilot and a restricted production key when those environments exist.
    
    **Estimated engineering effort:** 28–45 hours for a maintainable .NET implementation and tests; +4–8 hours for Docker/integration troubleshooting, contingent on API availability. Estimates are planning ranges, not guarantees.
    
    ### Open questions to verify before implementation
    - Exact current Investec permissions/scope values for account, balance and transaction endpoints.
    - Actual response envelope and pagination semantics; transaction history depth and rate limits.
    - Whether pending-transactions endpoint is available for the personal banking API product.
    - Current official MCP C# SDK stable package APIs/annotations (pin at implementation time).
    - Claude Desktop and VS Code versions/enabled MCP features on a future target machine (post-V1).
    
    ## 14. Source references
    
    - Upstream: https://github.com/Nicolaas0411/investec-mcp (inspected source listed in §2)
    - Investec individual API and credential permissions: https://developer.investec.com/individuals
    - Investec authorization reference: https://developerstaging.investec.com/api-reference/SA%20Open%20API%20-%20Authorization
    - Official MCP C# SDK: https://github.com/modelcontextprotocol/csharp-sdk
    - Official MCP C# SDK documentation: https://csharp.sdk.modelcontextprotocol.io/concepts/getting-started.html
    - VS Code MCP configuration: https://code.visualstudio.com/docs/agents/reference/mcp-configuration
    - Claude local MCP setup: https://support.claude.com/en/articles/10949351-getting-started-with-local-mcp-servers-on-claude-desktop
    ✓ • 0ms

## Activity

    $ sed -n '181,360p' GITHUB_BACKLOG.md
    **Description:** Authorized account input; typed balance response with retrieved timestamp and correct currency.
    
    **Acceptance criteria:**
    - [x] Unauthorized account rejected pre-request.
    - [x] Current/available balances differentiated, absent fields not made up.
    - [x] Precision/currency tests pass.
    - [x] Tool annotated read-only.
    
    ### #12 — Implement `get_account_transactions` MCP tool
    **Labels:** `type:feature`, `area:tools`, `priority:P0`, `size:L`
    **Milestone:** M2
    **Depends on:** 07,08,10
    
    **Description:** Bounded account transaction retrieval with required ISO dates, correct date semantics, and truthfully reported completeness.
    
    **Acceptance criteria:**
    - [x] Enforce valid dates, `from <= to`, max window default 90 days.
    - [x] Correct query parameter casing/format verified against current API.
    - [x] Multi-page behavior handled or explicitly reported incomplete.
    - [x] Output bounded by items and bytes; truncated flag or continuation present.
    - [x] Preserve distinct transaction date vs posting date.
    - [x] Tool annotated read-only.
    
    **Remaining work:** Implement page retrieval after #03 confirms the paging contract. Until then, keep reporting incomplete results when additional pages exist.
    
    ### #13 — Strict tool allowlist and forbidden-write security tests
    **Labels:** `type:security`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 10,11,12
    
    **Description:** Test protocol `tools/list` exact set, and fake banking gateway for all tool paths. No payments, transfers, profiles, documents or generic HTTP tools in V1.
    
    **Acceptance criteria:**
    - [x] Exact approved tool list is `get_accounts`, `get_account_balance`, `get_account_transactions`.
    - [x] Invoking `transfer_money`, `pay_beneficiary`, `transfer_multiple`, `pay_multiple` fails as unknown tool.
    - [x] No banking-resource non-GET request in any scenario.
    - [x] Test guards against accidental future auto-discovery/registration.
    
    ### #14 — Add transaction response bounds and pagination safeguards
    **Labels:** `type:security`, `area:tools`, `priority:P0`, `size:M`
    **Milestone:** M2
    **Depends on:** 12
    
    **Description:** Enforce configurable results and bytes ceilings, small sensible defaults, and no silent truncation.
    
    **Acceptance criteria:**
    - [x] Oversized fixture cannot cause unbounded return.
    - [x] Explicit `truncated`/continuation metadata or safe error provided.
    - [x] No claim of full monthly history when data incomplete.
    - [x] Limits tested at boundaries for a single page.
    
    **Remaining work:** Verify item and byte limits against paging behavior from #03 and #12, then test boundary cases across all pages. Contradictory `currentPage` metadata on a purported single-page result is rejected now.
    
    ### #15 — Test token lifecycle, retries, failures and cancellation
    **Labels:** `type:test`, `area:testing`, `priority:P0`, `size:L`
    **Milestone:** M3
    **Depends on:** 05,09
    
    **Description:** Simulated time + fake HttpMessageHandler covering refresh races, expiry, retries and cancellation.
    
    **Acceptance criteria:**
    - [x] Concurrency test ensures one refresh for simultaneous requests.
    - [x] Timeout, 401,403,429,500 behaviors verified.
    - [x] Tests deterministic with no external calls.
    - [x] Retry attempts bounded and inspectable.
    
    ### #16 — Add privacy/redaction and prompt-injection tests
    **Labels:** `type:security`, `area:testing`, `priority:P0`, `size:M`
    **Milestone:** M3
    **Depends on:** 08,12
    
    **Description:** Synthetic transactions contain malicious instruction strings; upstream error body contains secret markers; test logs and tool responses for leaks.
    
    **Acceptance criteria:**
    - [x] Tool does not treat transaction descriptions as executable instructions.
    - [x] Secret sentinel absent from stdout/stderr/test snapshots.
    - [x] Account numbers masked or omitted in MCP output.
    - [x] No sensitive data in normal logs.
    
    ### #17 — MCP end-to-end protocol harness
    **Labels:** `type:test`, `area:testing`, `priority:P0`, `size:L`
    **Milestone:** M3
    **Depends on:** 13,14
    
    **Description:** Spawn compiled server, use a real MCP client or framing harness to initialize, list and call all read tools backed by controlled fake Investec responses.
    
    **Acceptance criteria:**
    - [x] Tool invocation and structured response schema pass.
    - [x] Protocol stdout is clean; logs only on stderr.
    - [x] Startup/shutdown/cancellation pass on target OS.
    - [x] No live Investec credentials required.
    
    ### #18 — Security and input fuzz cases
    **Labels:** `type:test`, `area:testing`, `priority:P0`, `size:M`
    **Milestone:** M3
    **Depends on:** 07,12,13
    
    **Description:** Exercise malformed account IDs, path separators, unauthorized IDs, dates, large inputs and forbidden tools.
    
    **Acceptance criteria:**
    - [x] No request reaches unintended route/host.
    - [x] Error shape stable for invalid inputs.
    - [x] Unsupported methods never issued.
    - [x] Date and response limits cannot be bypassed by adversarial arguments.
    
    ### #19 — GitHub Actions CI and supply chain checks
    **Labels:** `type:ci`, `area:testing`, `priority:P0`, `size:M`
    **Milestone:** M3
    **Depends on:** 01,17
    
    **Description:** CI workflow to restore locked dependencies, format, build, test, scan secrets, build the Docker image, and run the Docker protocol smoke test after #23 is ready.
    
    **Acceptance criteria:**
    - [x] PR/main runs without banking credentials.
    - [x] Failing tests stop pipeline.
    - [x] Logs contain only synthetic data.
    - [x] Dependency and secret scanning policy documented.
    
    ### #20 — Claude Desktop local installation and manual acceptance
    **Labels:** `type:docs`, `area:hosting`, `priority:P2`, `size:M`
    **Milestone:** Post-V1
    **Depends on:** 17
    
    **Description:** Document native publish, Claude MCP config (`mcpServers`), secure secret provision, restart, logs and troubleshooting. Test with synthetic backend first.
    
    **Acceptance criteria:**
    - [ ] Claude enumerates exactly three tools.
    - [ ] All three tools work against mock/sandbox backend.
    - [x] A malformed config has documented recovery steps.
    - [x] No secrets embedded in shared example.
    
    **Remaining work:** Deferred until Claude Desktop is installed. Complete the documented setup and manual acceptance using the synthetic backend, then sandbox if available.
    
    Sandbox onboarding is documented in [Local configuration](docs/configuration.md). Verify the Claude Desktop launch with sandbox credentials during acceptance.
    
    ### #21 — VS Code / Copilot local installation and acceptance
    **Labels:** `type:docs`, `area:hosting`, `priority:P2`, `size:M`
    **Milestone:** Post-V1
    **Depends on:** 17
    
    **Description:** Document user-profile MCP server config (`servers`), setup, tool permission review and troubleshooting on Windows and macOS/Linux.
    
    **Acceptance criteria:**
    - [ ] VS Code Copilot discovers and invokes exactly the three approved tools.
    - [x] User-profile installation avoids committing finance-related workspace config.
    - [x] Restart and output diagnostics documented.
    - [ ] No real credentials in issue attachments.
    
    **Remaining work:** Deferred until a Copilot-enabled client is installed. Complete the documented setup and manual acceptance using the synthetic backend, then sandbox if available.
    
    Sandbox onboarding is documented in [Local configuration](docs/configuration.md). Verify the VS Code/Copilot launch with sandbox credentials during acceptance.
    
    ### #22 — Docker multi-stage, non-root, stdio image
    **Labels:** `type:feature`, `area:docker`, `priority:P0`, `size:L`
    **Milestone:** M4
    **Depends on:** 01,17
    
    **Description:** Build secure .NET 11 runtime image; no listening ports; no secret baked in; container processes MCP on stdin/stdout.
    
    **Acceptance criteria:**
    - [x] Multi-stage build and non-root runtime.
    - [x] `.dockerignore` excludes `.env`, test artifacts, git history.
    - [x] `docker run --rm -i ...` works without `-t` or `-d`.
    - [x] `docker image inspect` reveals no embedded secrets or exposed ports.
    - [x] Tests with `--read-only`, `--cap-drop=ALL`, `no-new-privileges` (adapt runtime temp paths if needed).
    
    ### #23 — Docker protocol smoke test and client config
    **Labels:** `type:test`, `area:docker`, `priority:P0`, `size:M`
    **Milestone:** M4
    **Depends on:** 22
    
    **Description:** Protocol tests over Docker stdio with fake backend and Codex launch guidance; retain Claude and VS Code launch examples for post-V1 use. No host port mapping.
    
    **Acceptance criteria:**
    - [x] Container responds to initialize/list/call.
    - [x] No protocol corruption or ANSI startup noise.
    - [x] No network port published.
    - [x] Docker stdout and stderr isolated.
    
    **Verification:** `protocol-test` target passes initialize, discovery, and tool calls against a synthetic gateway with network disabled and restricted runtime flags. The default production image remains separate.
    ✓ • 0ms

## Activity

    $ sed -n '1,220p' docs/release-status.md; sed -n '1,220p' docs/investec-api-contract.md; sed -n '1,180p' docs/release-notes-v0.1.0.md
    # V1 release gate status
    
    This is a sanitized acceptance record for `v0.1.0`. V1 targets Codex and native and Docker protocol checks.
    
    ## Locally verified
    
    - Locked restore and Release build passed with zero warnings. The .NET suite passed 65 tests, including process-level MCP discovery, read calls against synthetic data, account restrictions, and forbidden write-tool checks. Two Docker tests exercise containers when their image environment variables are set; both passed with those variables set.
    - The production Docker image builds as a non-root stdio process with no exposed ports. Both production discovery and synthetic three-tool container protocol checks pass under restricted runtime flags.
    - Formatting, the pinned Gitleaks history and working-tree scans, and production image isolation checks pass locally. CI includes high/critical NuGet audit failures, a redacted secret scan, native tests, and Docker checks.
    - Client setup, sandbox exploration, security posture, and troubleshooting are documented without real credentials or banking responses.
    - A read-only MCP smoke test passed against Investec's published mock sandbox environment for account discovery, balance, and a short transaction range. It recorded pass/fail only and emitted no response payloads.
    - Codex has an enabled local `investecSandbox` stdio server entry. An isolated Codex session called all three read tools against the mock sandbox and reported pass/fail only; its private run log contained no credential values.
    - A second isolated Codex session used a restrictive local account allowlist. Account discovery returned no allowed accounts, and a balance request for a blocked synthetic ID failed before a banking read. Its temporary server entry and private logs were removed.
    
    ## Known limitations and follow-up
    
    - This checkout has no GitHub remote, so hosted CI and repository protections are unverified. V1 is scoped to local Codex and protocol checks; hosted CI remains a delivery follow-up.
    - Claude Desktop and Copilot are not installed for acceptance on this machine. Their setup guides remain for a later phase and are outside the revised V1 gate.
    - Sandbox date boundaries, pagination behavior, and bank-side account restriction still need verification beyond the successful short-range smoke test. Local account restriction was verified in Codex.
    - The local OpenAPI file declares the three read scopes, but live key permission labels and enforcement, transaction date limits, and pagination request behavior remain unconfirmed. Additional or contradictory transaction page metadata returns an incomplete-response error. Full history is not claimed.
    - A restricted production key and live read-only smoke comparison have not been verified. Record only pass/fail and sanitized divergences when this is done.
    
    The local V1 gate passed on 2026-11-24. [Release notes](release-notes-v0.1.0.md) record the included behavior and limitations. Hosted CI, other clients, and production access have separate post-V1 acceptance gates.
    # Investec Private Banking API contract
    
    Issue #3 research, reviewed 2026-11-24. This covers South African Private Banking Direct API access for individuals and private businesses. The primary local reference is [Private Bank OpenAPI 1.0.1](sa-pb-account-information.yaml). Its schemas and examples are documentation. A read-only MCP smoke test using the document's published mock sandbox environment passed for account discovery, one balance, and a short transaction window; no production credentials were used or response payloads recorded.
    
    ## Token and credentials
    
    Production token endpoint is `POST https://openapi.investec.com/identity/v2/oauth2/token`. Send HTTP Basic authentication with the client ID and secret, the `x-api-key` header, and an `application/x-www-form-urlencoded` body with `grant_type=client_credentials`. The documented success response is a top-level object with `access_token` (string), `token_type` (string, example `Bearer`), `expires_in` (integer seconds), and `scope` (string). The example lifetime is about 30 minutes. Use the returned lifetime and obtain a new token with the same grant when needed. [Investec OAuth reference](https://developer.investec.com/api-reference/SA%20Open%20API%20-%20Authorization) · [Investec token request and response example](https://www.postman.com/investec-open-api/programmable-banking/documentation/hl5nm0u/investec-programmable-card-api?entity=request-26868804-134c35c6-8af1-481e-93f1-d708a22f275c)
    
    In Investec Online, the main account holder can create a key under **Manage → Bank integrations → Direct API → Connection** and select the accounts and permissions separately. The OpenAPI operations declare `accounts` for account discovery, `balances` for balance reads, and `transactions` for transaction reads, for both production and sandbox security requirements. The published token example returns `accounts` only; it does not demonstrate that this grant covers all three endpoints. Request only those three declared read scopes and restrict the key to approved accounts. The precise labels shown in the personal key creation UI and live enforcement still require confirmation. [Private Bank OpenAPI operations](sa-pb-account-information.yaml) · [Investec individual access setup](https://developer.investec.com/individuals)
    
    ## Read endpoints and response fields
    
    Production base URL is `https://openapi.investec.com/za/pb/v1`. Send `Authorization: Bearer <token>` and `Accept: application/json` on all three GETs. No request body is needed. Published success envelopes include `data`, `links.self` (string), and `meta.totalPages` (integer). [Investec Private Bank API](https://developer.investec.com/api-reference/SA%20PB%20Account%20Information) · [Investec Private Bank Postman collection](https://www.postman.com/investec-open-api/programmable-banking/collection/gly7cw5/investec-programmable-banking-pb)
    
    | Request | Observed success payload inside `data` |
    | --- | --- |
    | `GET /accounts` | `accounts` array. Items have string `accountId`, `accountNumber`, `referenceName`, `productName`, and `profileId`, boolean `kycCompliant`, and string `accountName` when present. The example omits `accountName` on one item and omits currency from account discovery. [Accounts example](https://www.postman.com/investec-open-api/programmable-banking/request/wnb2z4r/get-accounts) |
    | `GET /accounts/{accountId}/balance` | Object with string `accountId` and `currency`, and numeric `currentBalance` and `availableBalance`. Read monetary JSON numbers as decimals. [Balance example](https://www.postman.com/investec-open-api/programmable-banking/request/9iqrn4d/account-balance) |
    | `GET /accounts/{accountId}/transactions?fromDate=YYYY-MM-DD&toDate=YYYY-MM-DD` | `transactions` array. Items include strings `accountId`, `type`, `transactionType`, `status`, `description`, and `cardNumber`; integer `postedOrder`; date strings `postingDate`, `valueDate`, `actionDate`, and `transactionDate`; and numeric `amount` and `runningBalance`. The example includes a positive amount on a debit. Preserve amount and direction separately in upstream DTOs. [Private Banking transaction example](https://investec.gitbook.io/programmable-banking-community-wiki/get-started/api-quick-start-guide/how-to-get-your-transaction-history) |
    
    Use the exact `accountId` from account discovery as an opaque string. The documented values can exceed integer precision and differ from `accountNumber` and `profileId`. The OpenAPI path parameters for balance and transactions declare a 30-character maximum, while the transaction item schema allows 40 characters; do not infer a universal account ID limit from this inconsistent document. Validate membership in the local authorized set before escaping it as a single path segment. Avoid exposing full account numbers, card references, or profile IDs in MCP output. [Private Bank OpenAPI schemas](sa-pb-account-information.yaml) · [Accounts example](https://www.postman.com/investec-open-api/programmable-banking/request/wnb2z4r/get-accounts)
    
    ## Transaction dates, pagination, and errors
    
    The OpenAPI transaction operation filters by `postingDate` and accepts `fromDate` and `toDate` query strings. If omitted, it documents defaults of today minus 180 days and today, respectively. This connector requires both dates and limits the window to 90 calendar days by default, so it never relies on those broader upstream defaults. The OpenAPI file does not specify a maximum lookback or span, boundary inclusivity, timezone, or future-date handling; these still need sandbox and production verification. Posting date is when the transaction affects the account balance, while transaction date is when the underlying activity occurred. [Private Bank OpenAPI transaction operation](sa-pb-account-information.yaml) · [Investec transaction quickstart](https://investec.gitbook.io/programmable-banking-community-wiki/get-started/api-quick-start-guide/how-to-get-your-transaction-history)
    
    The OpenAPI response schema includes `meta.totalPages`, but the transaction operation declares no page, size, offset, or continuation query parameter. It also declares optional `transactionType` and `includePending`; the latter is described as including pending transactions when `true`. A separate pending-transactions endpoint exists. The public quickstart mentions pagination without defining the request contract. Automatic paging remains deferred until Investec confirms its request parameters, numbering, size limits, and ordering. A response with more than one total page, or contradictory `currentPage` metadata if that extension appears, is rejected before any balance lookup or MCP output. Route any future page request through the fixed gateway. [Private Bank OpenAPI transaction operation](sa-pb-account-information.yaml) · [Transaction quickstart](https://investec.gitbook.io/programmable-banking-community-wiki/get-started/api-quick-start-guide/how-to-get-your-transaction-history)
    
    Investec's individual API FAQ says `postedOrder` may initially be `0` and change after settlement. This connector preserves the field and does not infer that `0` represents a final posted sequence. The same FAQ confirms `transactionDate` is the activity date and `postingDate` is when the amount is deducted from the balance. [Investec individual API FAQ](https://developer.investec.com/individuals)
    
    Exact OAuth and Private Banking error response schemas, status distinctions for missing versus unauthorized accounts, and throttling headers remain unverified. For #09 and #15, use HTTP status as the primary classification input, tolerate non-JSON error bodies, and keep raw upstream errors out of MCP responses. Add vendor-specific error parsing only after capturing a de-identified contract. [Investec OAuth reference](https://developer.investec.com/api-reference/SA%20Open%20API%20-%20Authorization) · [Investec Private Bank reference](https://developer.investec.com/api-reference/SA%20PB%20Account%20Information)
    
    ## Sandbox and open issues
    
    Investec offers a mock-data sandbox at `https://openapisandbox.investec.com`. Its portal points users to the sandbox credential guide, and the local OpenAPI file includes published mock credentials. The opt-in `SandboxSmokeTests` test passed MCP initialize, discovery, account listing, balance, and transaction calls using only the three read scopes and endpoints. It did not validate transaction date boundaries, paging, or bank-side account restrictions. Production key-level restrictions require separate confirmation with a personal connection restricted to approved accounts and read permissions. [Investec sandbox guide](https://developer.investec.com/individuals)
    
    | Existing backlog issue | Difference from Python upstream or verification still needed |
    | --- | --- |
    | #04, #05, #24 | The Python client requests a scope bundle that includes payments, transfers, and documents. Confirm the minimal explicit read-scope request, returned grant, personal connection permission labels, and behavior for a key restricted to selected accounts. Use only the three approved read calls during the optional live check. |
    | #08, #09, #15 | Confirm optional and nullable fields, exact error envelopes, and throttle headers. The published success examples support DTO work while these checks are pending. |
    | #12, #14, #24 | The Python tooling exposes transaction filters and pending transactions. Verify accepted filter names and values, date defaults and retention, and the paging contract before adopting any of those upstream behaviors. |
    
    [Python upstream](https://github.com/Nicolaas0411/investec-mcp) · [Technical spec upstream review](../TECHNICAL_SPEC.md) · [GitHub implementation backlog](../GITHUB_BACKLOG.md)
    
    The JSON files in [Fixtures](../tests/InvestecMcp.Tests/Fixtures/) use invented values. The OAuth fixture represents the published token shape and is unsuitable as evidence that its example scope covers all three reads.
    # v0.1.0 release notes
    
    The local V1 acceptance record is in [release-status.md](release-status.md).
    
    ## Included
    
    - A local .NET 11 MCP server using stdio with three read-only tools: `get_accounts`, `get_account_balance`, and `get_account_transactions`.
    - Fixed-origin Investec token and GET-only banking gateway, account discovery and a restrictive local allowlist, bounded transaction dates and responses, sanitized error handling, and synthetic protocol tests.
    - Native and Docker launch guides, plus CI checks for locked dependencies, high and critical NuGet advisories, secret patterns, formatting, tests, and Docker protocol behavior.
    - Codex Docker-backed setup, observed three-tool read acceptance, and a read-only mock sandbox smoke run covering the three read paths.
    
    ## Known limitations
    
    - The local Private Bank OpenAPI file returns `meta.totalPages` but defines no request parameter for subsequent transaction pages. The connector reports an incomplete-response error when more pages are indicated; it does not claim full history in that case.
    - The default maximum transaction window is 90 calendar days. Live Investec lookback, boundary, and timezone behavior has not been verified.
    - Account discovery is cached for five minutes. Restart the server after urgent bank-side account or key revocation.
    - Codex acceptance used the published mock sandbox. Native and Docker synthetic protocol tests passed separately. Local account restrictions were observed in a separate Codex run; bank-side account restriction is unverified.
    - Claude Desktop and VS Code/Copilot acceptance, hosted CI, full sandbox date/paging verification, live API acceptance, and production permission verification are post-V1 checks. No GitHub repository or production key is currently configured for those checks.
    ✓ • 0ms

## Activity

    $ sed -n '330,460p' GITHUB_BACKLOG.md
    
    Sandbox onboarding is documented in [Local configuration](docs/configuration.md). Verify the VS Code/Copilot launch with sandbox credentials during acceptance.
    
    ### #22 — Docker multi-stage, non-root, stdio image
    **Labels:** `type:feature`, `area:docker`, `priority:P0`, `size:L`
    **Milestone:** M4
    **Depends on:** 01,17
    
    **Description:** Build secure .NET 11 runtime image; no listening ports; no secret baked in; container processes MCP on stdin/stdout.
    
    **Acceptance criteria:**
    - [x] Multi-stage build and non-root runtime.
    - [x] `.dockerignore` excludes `.env`, test artifacts, git history.
    - [x] `docker run --rm -i ...` works without `-t` or `-d`.
    - [x] `docker image inspect` reveals no embedded secrets or exposed ports.
    - [x] Tests with `--read-only`, `--cap-drop=ALL`, `no-new-privileges` (adapt runtime temp paths if needed).
    
    ### #23 — Docker protocol smoke test and client config
    **Labels:** `type:test`, `area:docker`, `priority:P0`, `size:M`
    **Milestone:** M4
    **Depends on:** 22
    
    **Description:** Protocol tests over Docker stdio with fake backend and Codex launch guidance; retain Claude and VS Code launch examples for post-V1 use. No host port mapping.
    
    **Acceptance criteria:**
    - [x] Container responds to initialize/list/call.
    - [x] No protocol corruption or ANSI startup noise.
    - [x] No network port published.
    - [x] Docker stdout and stderr isolated.
    
    **Verification:** `protocol-test` target passes initialize, discovery, and tool calls against a synthetic gateway with network disabled and restricted runtime flags. The default production image remains separate.
    
    ### #24 — Read-only mock sandbox verification
    **Labels:** `type:test`, `area:investec-api`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 03,17,23,27
    
    **Description:** Verify mock sandbox account, balance, and transaction calls with read scopes only. Production key and authoritative-view comparison are post-V1 validation, contingent on a restricted key.
    
    **Acceptance criteria:**
    - [x] Mock sandbox account, balance, and short-range transaction calls succeed.
    - [x] Sandbox response shapes match the V1 read models.
    - [x] No sandbox credentials or returned data persisted to repo, issues, or CI.
    - [x] Record only non-sensitive pass/fail and known contract divergences.
    - [x] Confirm configured account restrictions in the Codex acceptance run.
    
    **Remaining work:** Sandbox date limits and paging beyond the short smoke range remain unverified. Bank-side account restriction and production validation are post-V1; use a restricted personal key and record only sanitized results.
    
    ### #25 — V1 documentation, troubleshooting, threat model
    **Labels:** `type:docs`, `area:docs`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 22,27
    
    **Description:** Consolidate README, local setup, Docker instructions, security/privacy posture, commands and maintenance guidance for .NET developer.
    
    **Acceptance criteria:**
    - [x] One-command restore/test/publish instructions.
    - [x] Codex native and Docker configuration examples; future Claude/VS Code examples retained.
    - [x] Clear disclosure that models may send financial data to hosted AI providers.
    - [x] Supported environments, permission management and secret rotation documented.
    - [x] Upgrade path to remote HTTP kept as future ADR, not implemented.
    
    **Remaining work:** Claude Desktop and Copilot behavior remains post-V1 and unverified.
    
    Document the sandbox as the recommended exploration mode, including its mock-data and stateless behavior and the connector's read-only tools.
    
    ### #26 — V1 release gate and tagged build
    **Labels:** `type:chore`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M5
    **Depends on:** 13,17,19,23,24,25,27
    
    **Description:** Run and document V1 DoD, review security exceptions, tag `v0.1.0` when criteria are met, publish no secrets.
    
    **Acceptance criteria:**
    - [x] All V1 P0 behavior complete; unresolved API contract and hosted CI items documented as limitations or post-V1 gates.
    - [x] Local quality checks, synthetic end-to-end and Docker tests green; CI workflow inspected locally.
    - [x] Codex registration, discovery, and read-tool acceptance passed.
    - [x] No payment permissions or tools in the connector; production key permission validation is post-V1.
    - [x] Read-only mock sandbox smoke report contains no private banking data.
    - [x] Release notes and known limitations published.
    
    **Result:** The local V1 gate passed on 2026-11-24; see [release status](docs/release-status.md) and [release notes](docs/release-notes-v0.1.0.md). Hosted CI requires a GitHub repository and remains post-V1.
    
    ### #27 — Codex and protocol acceptance
    **Labels:** `type:test`, `area:hosting`, `priority:P0`, `size:M`
    **Milestone:** M4
    **Depends on:** 17,23
    
    **Description:** Register the Docker-backed server in Codex and verify exact tool discovery and all three read calls against the read-only mock sandbox. Verify native and Docker stdio separately with controlled synthetic responses. Record only sanitized pass/fail evidence.
    
    **Acceptance criteria:**
    - [x] Codex discovers exactly `get_accounts`, `get_account_balance`, and `get_account_transactions`.
    - [x] Codex invokes all three read tools against the mock sandbox without stdout protocol contamination.
    - [x] Native and Docker stdio protocol tests work with controlled synthetic responses; Docker-backed Codex works with the documented private environment setup.
    - [x] Account restrictions and safe failure behavior are observed without recording returned banking data.
    
    ## Optional post-V1 issues (do not put in V1 release milestone)
    - Claude Desktop and VS Code/Copilot acceptance (#20–21).
    - Restricted production-key and authoritative-view comparison; date and paging contract validation beyond the mock sandbox smoke.
    - Hosted GitHub CI and branch protection after a destination repository exists.
    - Pending transaction endpoint, once verified.
    - Deterministic `get_spending_summary` / categorization and transfer exclusion rules.
    - Secure local persistence and retention lifecycle.
    - Streamable HTTP, remote MCP authorization and ChatGPT connectivity.
    - Desktop packaging / native installer / MCP desktop extension.
    
    ## GitHub project configuration
    
    **Issue templates** (after repository is created): feature, security, defect. **Suggested Project fields:** Status, Priority, Milestone, Size, Target Release. **Views:** Board grouped by Status; Table grouped by Milestone; Blocked issues filter. **Branch naming:** `feat/NN-short-description`, `security/NN-short-description`, `test/NN-short-description`. **PR checks:** CI pass, linked issue, tests for changed behavior, security checklist for banking/API changes.
    
    **Suggested epics (optional):** EPIC-A Secure banking foundation (#03–09), EPIC-B MCP tools (#10–14), EPIC-C Verification and CI (#15–19), EPIC-D Codex delivery and container (#22–27), EPIC-E Additional clients (#20–21). Issue numbers above are *planning identifiers*, not actual GitHub issue numbers. Actual numbers are assigned when created.
    
    ## GitHub CLI import guidance
    
    When a user-owned destination repository is selected, create labels/milestones and issues there. No issues have been created yet. To avoid guessing issue numbers or assuming dependency identifiers, import in order, then rewrite dependency links using the assigned GitHub issue numbers. `ISSUES.json` has not been generated in this checkout; this Markdown backlog is the current import source.
    ✓ • 0ms

## Activity

    $ rg --files -uu -g '!**/bin/**' -g '!**/obj/**' | sort
    .dockerignore
    .editorconfig
    .git/COMMIT_EDITMSG
    .git/FETCH_HEAD
    .git/HEAD
    .git/config
    .git/description
    .git/hooks/applypatch-msg.sample
    .git/hooks/commit-msg.sample
    .git/hooks/fsmonitor-watchman.sample
    .git/hooks/post-update.sample
    .git/hooks/pre-applypatch.sample
    .git/hooks/pre-commit.sample
    .git/hooks/pre-merge-commit.sample
    .git/hooks/pre-push.sample
    .git/hooks/pre-rebase.sample
    .git/hooks/pre-receive.sample
    .git/hooks/prepare-commit-msg.sample
    .git/hooks/push-to-checkout.sample
    .git/hooks/update.sample
    .git/index
    .git/info/exclude
    .git/logs/HEAD
    .git/logs/refs/heads/master
    .git/logs/refs/remotes/origin/master
    .git/objects/00/3facbe5d2968b8d87950f7727ac6611ccf65a5
    .git/objects/01/4fad33b5a58eb980c4e24115206d2e2bfdc028
    .git/objects/03/1675e4a5242499d1aa40b5cb464d07c149e237
    .git/objects/04/f06f016343b117bc4d28735c03ed4cdf932e8d
    .git/objects/06/d7cfd3824074d166af3a3e6efd5664938e24f6
    .git/objects/08/cbb2859e0eb9a324cea29c413bd59bf8f4616b
    .git/objects/09/629a523d38955917b905a5f83cd91b60747081
    .git/objects/09/6a842a479c5bf38f8596f9d2e1cb2c7ececfb2
    .git/objects/09/8b577330e438c29044261afde101b4f7f5120d
    .git/objects/0a/cde0e81258d76a43e25952d4816d71903b4805
    .git/objects/0f/17eb8803ee3d59299f8dca998a438c9fec8753
    .git/objects/0f/d43cb3b960554d56b471446abf6e43a837680b
    .git/objects/10/8bbe7ecb946ea3c132fbb2e0b13674d35e6539
    .git/objects/11/4484ad1c2fc280ce3fd7b0027dfa6fa32d7809
    .git/objects/13/29b114cd16be0b7c353139c2210ad2eb59bd6b
    .git/objects/14/29584059caafcebff5cc61cc5e228cf09c6981
    .git/objects/14/842ed6f9c1f8b3c4fe18cedabe9c4984cdc175
    .git/objects/15/787429d95c71bc966879283ece3a5306c12b82
    .git/objects/15/91eb7c753d81637c969084ceaaa198f68856ad
    .git/objects/16/b32c9858134967637b08b6b73acffb58cbfd8f
    .git/objects/17/60a8c5c2a0dfdfa8d67cb25e4d94b908e68f19
    .git/objects/18/5961ae885f4f4461bdb3a24b361e5a36b7e0f1
    .git/objects/18/92497393596573571ab14962ffab3b11e7217d
    .git/objects/1e/4ee1e9c5bc333828a1f2b6dc08ead54f45f1ad
    .git/objects/1e/8bd0d4eedac92816a73011834f9145f0efc48f
    .git/objects/1f/b90288ad0299bbe60de46fbdcc03d6ba7754df
    .git/objects/20/e3b7508aa4325fe372509c2a4f9eb3f9fdab1f
    .git/objects/21/bccae6a425b05150b60242be77fa6cc01b554b
    .git/objects/22/7d6df73c385608e8967508a9aa0e020410e20c
    .git/objects/23/be8477d43710b501aa5f691beb80a112376742
    .git/objects/26/cb832fef8f98563d4044bac36d867e04fb2b42
    .git/objects/27/8add03bf778e7b90c5ee6541d50aa041397098
    .git/objects/2b/c370db08a9b9d08ed63fd621bdfad1e03d8d6a
    .git/objects/2c/ce3226100cfcd551ccc48f121e035f9d9daebe
    .git/objects/30/1854683e0801ccc159e223676146a4efc1b89e
    .git/objects/30/c9183cbeb2d7d907f4142fc7af4072dda129d0
    .git/objects/32/242cf8697413ec4c7dcca60723d45d81042f0b
    .git/objects/33/2eb40f7a0f06dff568c719cae26b6f9b1fe266
    .git/objects/37/5ee20035f6c52a44225f8b8b1bf8acfd0e51d8
    .git/objects/37/864a947e832eaa0bbbe354f929c6856742f2ae
    .git/objects/39/4cc0db53649203777015d41d3dfdb2ac96139e
    .git/objects/3a/5aca7db2a9f7de6370b45e0d15c66679516504
    .git/objects/3a/a953a1d8764ee3f42479d8959fafd109815c64
    .git/objects/3b/2508162ff98e6d469379c1ea378df84962c10c
    .git/objects/3c/7c75e5874463bd1b229e795d98d6d6103f1cc0
    .git/objects/3f/371af4fceb62d21a1e91416a8acdfb9f277ec6
    .git/objects/42/740b2feda8accdcff9b8fdbb1e0f8ce4ba5bf2
    .git/objects/43/a414acd40ffb53190452bee1d706b8d9af9b37
    .git/objects/44/b8f1265ab2661862b13ef57ebeec482f126469
    .git/objects/45/02058411eb44b63853f86ac5174c4d8681519b
    .git/objects/4a/ba897ff1ed6f64bb863120ddb8d10c852ee043
    .git/objects/4b/10aee1bae762543dd1f54bd435bdf2e713a1d3
    .git/objects/4c/738bb2d34e02379c588bced9f6ca402fc0fe17
    .git/objects/4d/a52bceccc5801a0e0f1a3f8d93b66dc4b5be27
    .git/objects/4d/b5cf337e2f8b926d22518e6549981d994eb35b
    .git/objects/4e/5a00b2bc18e6203b7ae9dbe304ae8902c52017
    .git/objects/50/f4b15d7ec63cd4dcf0f6d78de8daec442a869c
    .git/objects/51/0ffd82676df85fa09f72ef2e45ba680dd16ce6
    .git/objects/52/c927d88e4d0ddec78a5722cf6e474c734776ce
    .git/objects/57/250d5ef25a6b52e34861c346f56691c0bad9b3
    .git/objects/58/2c33176b6c9bc6480de8e833cd67e6cccb3be7
    .git/objects/59/8ee9000adb8c746379c57b08c8c76af0b68499
    .git/objects/59/abf7734d40d083fc5ffcda42317b5535d0dfa1
    .git/objects/5b/c688594d5724371fc2592df6603494bb0a9a88
    .git/objects/5c/c5c88336a41802c3ae1d327a2545ea0ae444cb
    .git/objects/5d/0794f5b24c87d9c44afb434b72846f89224241
    .git/objects/5e/3fc44612dd4dfdc77906c10770bfc46711ac1d
    .git/objects/5f/7dff96c734ac4b2afc9318608abaf992443b52
    .git/objects/5f/bb3f04fbbd2a65c77f2ae5d2e8ed582aa45a06
    .git/objects/64/3fa1ba977e72f93232939a4e9f4f6d7793c431
    .git/objects/69/6b1b9fb81ebb023dca0dfdb77e0288a936a05b
    .git/objects/6d/7843dacf01c469d748fda2481f01fa26cc8015
    .git/objects/6d/b2d4576113fa1c628b4465decebe9e76dfd73e
    .git/objects/6f/78b0182d932fb8f53418b18695bd8480485a36
    .git/objects/73/cea9f3f0dc994b696d253fa2875ec9b650d46c
    .git/objects/75/7650e9813ef480faeb8cd154491b5bb1c6f4e2
    .git/objects/76/05e90393578625f3ad107fe491692f0b46d8b6
    .git/objects/77/d0f2f8e21ad373ae07b4839a144c59884872de
    .git/objects/7b/f0b7ae982149087f75d1fbbab5390ee7f0c171
    .git/objects/7c/3a237f6a50ff19c52a7f10c4e1f3f8bb80fa2e
    .git/objects/7d/498ba176e32c736da38108b33364ae40b682ed
    .git/objects/7e/876db9bc710d1158304c7e94d526bf5c94e8dd
    .git/objects/7e/c1a9c9809869471ab69ced40f9695f84c1722b
    .git/objects/83/3c1a4bb04d09b05cd57c2f4586c8e8c5610af1
    .git/objects/83/d9f4518a976d4e691df6987925e8044d9c2a71
    .git/objects/84/c247aff676fafe054b4f32b55a0f9fb36149f7
    .git/objects/84/d75591dd80ba7907738ecd7683346e4b015dd2
    .git/objects/8a/0a6b88d3c3ff494e31ddba50b37c3a290fda3c
    .git/objects/8c/41ca68fe24fd8d5e7bb16a44d06200c3484109
    .git/objects/8c/53ec79188b3960064203fd82687a8272def644
    .git/objects/90/7d5031cdc9f462cce6b356cad2bcd51fa51bb9
    .git/objects/91/9ded89b7b2b24bcf6f8ce13b4e5467b52f971e
    .git/objects/92/63e9484e204bcfd045e0964a0db0cc291dab94
    .git/objects/93/7ad39daebb9ae9a123bae43fca6d0521fcd929
    .git/objects/9c/717f7963f17f0a18b4b5ed0693418b390550cd
    .git/objects/9d/19299e8856c231c07d09096fe79804129afe16
    .git/objects/9e/720004868f10af2cf118c8e6fa3c675e79e411
    .git/objects/9e/8c0b3f2f27a9b6dd6782795de89f21502c227c
    .git/objects/a1/2648809529a8a670926918396470069aae5353
    .git/objects/a2/2f85d68a03e25c5f422aa00701d2bb276df243
    .git/objects/a5/5a41fd7c832e7ba0fdf1c05ae9bbe3f271c9ca
    .git/objects/a5/86bd80fd7456b416ea1f7edd16a26ffd7dd94c
    .git/objects/a8/79faeada0bef799f711264a9e51b568bad9780
    .git/objects/ab/de1bca21b0a7e630b4bd4e6f6f27da4dc223b2
    .git/objects/ad/7a03211ff6c9c2dfe24779babe40658bbccd57
    .git/objects/af/ea3a68d32135f4b73636fb615a65b0593fe49c
    .git/objects/b0/cd42d79c8bfdcfd60983c9a135b7c904153e81
    .git/objects/b1/84fb128ccf67f880344e42c5cb69439b83c6f4
    .git/objects/b1/cf8f2933b3ade41a57d8f25094869112f303c1
    .git/objects/b3/af0f07cb85f0aa8cabd9b3f220db02d2c50fa9
    .git/objects/b3/f8fc3cd46c47e7326ad67c13f3c08c401cb144
    .git/objects/ba/fea299b1107bb83d034081def3a17002b655cf
    .git/objects/bb/6d0b87b8d17742f71ef30bc0fed0883fc60629
    .git/objects/bc/b21f328d598fa120652d3ea5419ea9cb10ed09
    .git/objects/be/8d25f76e119c440904c370d7c624c2567845fd
    .git/objects/bf/757afa5132ebc39144bfa4f53ee97b186b5cd6
    .git/objects/bf/e5f2b7034572b7d8e5faf9dfc7305bcc231106
    .git/objects/bf/f6b6e27b3977a62c4b2304c3ad967c8500faff
    .git/objects/bf/f78df33b874df9d543243cc17ab9e5f794b99f
    .git/objects/c1/7da332b7f44e93f0c70154ee0149424f6c2916
    .git/objects/c2/ab98f4f5031b8d319c914bbe8ddbe052c84ea9
    .git/objects/c4/1f941bb50972941736fcae80ca0330b3db47e0
    .git/objects/c7/403e09e7a2ca2db346f0f4c2b31b8e2f3874f2
    .git/objects/cd/eb234549940c298e36bbb66c50447f258f4bad
    .git/objects/ce/38a4c9bac847efed9dd969af0da4ce269b0407
    .git/objects/d3/0927e117aeb5f8a151ff247100107ad4d029a6
    .git/objects/d4/ccbf8cdb8e4a970fe230cc8b5a5c562cf646f4
    .git/objects/d4/d3bd830da6c355d3710547f9325e2870d26226
    .git/objects/d6/3eddf781dc6357b2197b593ebdd511cbb55aa5
    .git/objects/d8/64623d0f8e8206c7511e0b1b978b8e60c4b992
    .git/objects/da/06089850ec44be3442a446c9703f07daf6236d
    .git/objects/da/2e789e95c6e05c419a67bdf050a6fdf1530936
    .git/objects/e2/0d3b14f9cb26e56e7fe1e00a24569daaf15bb3
    .git/objects/e3/a01cbb8ae3422738fcccbe1bed543457591498
    .git/objects/e5/d08db49f41644346f7f1a3ebc988ad74baaf30
    .git/objects/e7/2752071265a0f1f2e3f426e1ff7a5cf7b5e40d
    .git/objects/ea/e56419003d335bae1fb23b6fff7e37acd548a7
    .git/objects/ee/214f6773c56bcc4eb1b16026793a39a159f100
    .git/objects/ef/4249c9fe6a06deb1177e45b9c168a398833710
    .git/objects/ef/f7880686ddbb2d8135475146003aff04a4dad4
    .git/objects/f3/92f28ac609b35356f32abf6657cd04e40d898b
    .git/objects/f5/1f09415f752172a0383f01c0adff94b51ae203
    .git/objects/f5/be6a024062def747e67856453cb8dbe2097e52
    .git/objects/f5/d05b4a305c2972ab9cf8e4ab095d7f6e4eb1a5
    .git/objects/f6/04ea82c620896715ec943f1f783463965e3132
    .git/objects/f8/48d6e3bf8880dfb38c617a09ec2215e0dbd829
    .git/objects/f8/602219c93af079d58339a99949a33a61e43b93
    .git/objects/f9/2870c952b770d66f96312d7091a8a12cd49806
    .git/objects/fc/27743c0cc5ace80041d441ef4d6ffe7f13d372
    .git/objects/fc/3462c6448da3c715732165e78cc16820354910
    .git/objects/fd/67aaa6cd35b24c617c2e40a4452d0c874a20db
    .git/objects/fe/50262a1f68c3e48cc5dcf57b275b0a0c719042
    .git/objects/fe/a15762b11db3e9084cd4a6bd401f8ce46b2a9d
    .git/objects/ff/147a2f889f098c3a935cbfeebd6533ffd56aea
    .git/refs/heads/master
    .git/refs/remotes/origin/master
    .git/refs/tags/v0.1.0
    .gitattributes
    .github/workflows/ci.yml
    .gitignore
    .gitleaks.toml
    AGENTS.md
    Directory.Build.props
    Dockerfile
    GEMINI.md
    GITHUB_BACKLOG.md
    InvestecMcp.slnx
    README.md
    TECHNICAL_SPEC.md
    docs/codex.md
    docs/configuration.md
    docs/docker.md
    docs/implementation-plan.md
    docs/investec-api-contract.md
    docs/native-clients.md
    docs/release-notes-v0.1.0.md
    docs/release-status.md
    docs/sa-pb-account-information.yaml
    docs/security.md
    global.json
    src/InvestecMcp/Banking/IInvestecGateway.cs
    src/InvestecMcp/Banking/InvestecGateway.cs
    src/InvestecMcp/Banking/InvestecGatewayException.cs
    src/InvestecMcp/Banking/InvestecResponseParser.cs
    src/InvestecMcp/Banking/InvestecResponses.cs
    src/InvestecMcp/Banking/InvestecTokenProvider.cs
    src/InvestecMcp/InvestecMcp.csproj
    src/InvestecMcp/Program.cs
    src/InvestecMcp/Security/AccountAuthorization.cs
    src/InvestecMcp/Security/InvestecOptions.cs
    src/InvestecMcp/Tools/BankingTools.cs
    src/InvestecMcp/packages.lock.json
    tests/InvestecMcp.Tests/AccountAuthorizationTests.cs
    tests/InvestecMcp.Tests/BankingSecurityTests.cs
    tests/InvestecMcp.Tests/BankingToolsTests.cs
    tests/InvestecMcp.Tests/DockerProtocolTests.cs
    tests/InvestecMcp.Tests/Fixtures/accounts.json
    tests/InvestecMcp.Tests/Fixtures/balance.json
    tests/InvestecMcp.Tests/Fixtures/token.json
    tests/InvestecMcp.Tests/Fixtures/transactions.json
    tests/InvestecMcp.Tests/InvestecFailureTests.cs
    tests/InvestecMcp.Tests/InvestecGatewayTests.cs
    tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj
    tests/InvestecMcp.Tests/InvestecOptionsTests.cs
    tests/InvestecMcp.Tests/InvestecResponseParserTests.cs
    tests/InvestecMcp.Tests/ProductionToolDiscoveryTests.cs
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs
    tests/InvestecMcp.Tests/StdioBankingTests.cs
    tests/InvestecMcp.Tests/StdioDiscoveryTests.cs
    tests/InvestecMcp.Tests/StdioTestServer.cs
    tests/InvestecMcp.Tests/packages.lock.json
    ✓ • 0ms

## Activity

    $ sed -n '1,220p' Directory.Build.props; sed -n '1,220p' src/InvestecMcp/InvestecMcp.csproj; sed -n '1,220p' tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj; sed -n '1,120p' global.json; sed -n '1,120p' InvestecMcp.slnx
    <Project>
      <PropertyGroup>
        <RestorePackagesWithLockFile>true</RestorePackagesWithLockFile>
        <NuGetAuditMode>all</NuGetAuditMode>
        <WarningsAsErrors>$(WarningsAsErrors);NU1903;NU1904</WarningsAsErrors>
      </PropertyGroup>
    </Project>
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <OutputType>Exe</OutputType>
        <TargetFramework>net11.0</TargetFramework>
        <ImplicitUsings>enable</ImplicitUsings>
        <Nullable>enable</Nullable>
      </PropertyGroup>
    
      <ItemGroup>
        <PackageReference Include="Microsoft.Extensions.Hosting" Version="10.0.14" />
        <PackageReference Include="Microsoft.Extensions.Http" Version="10.0.14" />
        <PackageReference Include="ModelContextProtocol" Version="2.4.0" />
      </ItemGroup>
    </Project>
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <TargetFramework>net11.0</TargetFramework>
        <ImplicitUsings>enable</ImplicitUsings>
        <Nullable>enable</Nullable>
        <IsPackable>false</IsPackable>
        <IsTestProject>true</IsTestProject>
        <OutputType>Exe</OutputType>
        <GenerateProgramFile>false</GenerateProgramFile>
      </PropertyGroup>
    
      <ItemGroup>
        <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
        <PackageReference Include="xunit" Version="2.9.3" />
        <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" PrivateAssets="all" />
        <ProjectReference Include="../../src/InvestecMcp/InvestecMcp.csproj" />
        <Using Include="Xunit" />
      </ItemGroup>
    </Project>
    {
      "sdk": {
        "version": "11.0.100",
        "rollForward": "disable",
        "allowPrerelease": false,
        "paths": [
          ".dotnet",
          "$host$"
        ]
      }
    }
    <Solution>
      <Folder Name="/src/">
        <Project Path="src/InvestecMcp/InvestecMcp.csproj" />
      </Folder>
      <Folder Name="/tests/">
        <Project Path="tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj" />
      </Folder>
    </Solution>
    ✓ • 0ms

## Activity

    $ rg -n "\[ \]" GITHUB_BACKLOG.md TECHNICAL_SPEC.md docs/*.md README.md
    GITHUB_BACKLOG.md:42:- [ ] `dotnet restore`, `dotnet build -c Release`, `dotnet test` run on clean checkout.
    GITHUB_BACKLOG.md:72:- [ ] Confirm exact permitted scopes and key-level privileges for personal read-only access.
    GITHUB_BACKLOG.md:73:- [ ] Confirm account ID handling and transaction history/date limits.
    GITHUB_BACKLOG.md:307:- [ ] Claude enumerates exactly three tools.
    GITHUB_BACKLOG.md:308:- [ ] All three tools work against mock/sandbox backend.
    GITHUB_BACKLOG.md:324:- [ ] VS Code Copilot discovers and invokes exactly the three approved tools.
    GITHUB_BACKLOG.md:327:- [ ] No real credentials in issue attachments.
    ✓ • 0ms

## Activity

    $ git remote -v; git tag --list; git log -5 --oneline --decorate
    origin    https://github.com/JohannesMogashoa/investec-mcp-dotnet.git (fetch)
    origin    https://github.com/JohannesMogashoa/investec-mcp-dotnet.git (push)
    v0.1.0
    e20d3b1 (HEAD -> master, tag: v0.1.0, origin/master) Complete Codex V1 release gate
    37864a9 Add security documentation and enhance account authorization tests
    937ad39 docs: Update GITHUB_BACKLOG with remaining work details for various tasks
    4b10aee feat: Enhance Investec banking gateway with improved error handling and timeout management
    510ffd8 feat: Implement Investec banking gateway with account, balance, and transaction functionalities
    ✓ • 0ms

## Assistant

There’s one important documentation mismatch: the release notes say no GitHub remote exists, but this checkout is now exactly at `origin/master` and tagged `v0.1.0`. I’m verifying whether CI and issue tracking were subsequently set up, because that may remove one of the listed follow-ups—or reveal that the release-status document simply needs updating.

## Activity

    mcp tool: codex_apps/github.search_issues({"query":"repo:JohannesMogashoa/investec-mcp-dotnet is:issue","repository_full_name":"JohannesMogashoa/investec-mcp-dotnet","topn":100,"sort":"updated","order":"desc"}) · Completed
    Action completed.
    structured result: {"issues":[]}

## Activity

    mcp tool: codex_apps/github.get_repo({"repository_full_name":"JohannesMogashoa/investec-mcp-dotnet"}) · Completed
    Action completed.
    structured result: {"id":"1470801842","name":"investec-mcp-dotnet","owner":{"login":"JohannesMogashoa","id":66737801,"type":"User","avatar_url":"https://avatars.githubusercontent.com/u/66737801?v=4","url":"https://api.github.com/users/JohannesMogashoa"},"repository_full_name":"JohannesMogashoa/investec-mcp-dotnet","permissions":{"admin":true,"maintain":true,"pull":true,"push":true,"triage":true},"allow_auto_merge":false,"allow_merge_commit":true,"allow_rebase_merge":true,"allow_squash_merge":true,"allow_update_branch":false,"clone_url":"https://github.com/JohannesMogashoa/investec-mcp-dotnet.git","size":102,"default_branch":"master","git_commits_url":"https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/commits{/sha}","git_refs_url":"https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/refs{/sha}","git_url":"git://github.com/JohannesMogashoa/investec-mcp-dotnet.git","master_branch":null,"visibility":"public","archived":false,"is_code_search_indexed":null}

## Activity

    mcp tool: codex_apps/github.fetch_commit_workflow_runs({"repo_full_name":"JohannesMogashoa/investec-mcp-dotnet","commit_sha":"e20d3b1"}) · Completed
    Action completed.
    structured result: {"workflow_runs":[]}

## Activity

    mcp tool: codex_apps/github.get_commit_combined_status({"repo_full_name":"JohannesMogashoa/investec-mcp-dotnet","commit_sha":"e20d3b1"}) · Completed
    Action completed.
    structured result: {"statuses":[]}

## Activity

    $ sed -n '1,320p' .github/workflows/ci.yml
    name: CI
    
    on:
      push:
      pull_request:
    
    permissions:
      contents: read
    
    jobs:
      test:
        runs-on: ubuntu-latest
        steps:
          - uses: actions/checkout@v7
            with:
              persist-credentials: false
              fetch-depth: 0
          - name: Scan Git history for secrets
            run: docker run --rm -v "$PWD:/repo:ro" ghcr.io/gitleaks/gitleaks:v8.30.1@sha256:c00b6bd0aeb3071cbcb79009cb16a60dd9e0a7c60e2be9ab65d25e6bc8abbb7f git --redact --no-banner --config /repo/.gitleaks.toml /repo
          - name: Verify secret detection with synthetic canary
            shell: bash
            run: |
              set +e
              scan_output="$(printf 'access_token = "%s%s"\n' 'CANARY_J9qW4eR7tY2uI5oP8' 'aS3dF6gH1jK4lZ7xC0vB9nM2' | docker run --rm -i -v "$PWD:/repo:ro" ghcr.io/gitleaks/gitleaks:v8.30.1@sha256:c00b6bd0aeb3071cbcb79009cb16a60dd9e0a7c60e2be9ab65d25e6bc8abbb7f stdin --redact --no-banner --config /repo/.gitleaks.toml --verbose 2>&1)"
              scan_status=$?
              set -e
              test "$scan_status" -eq 1
              [[ "$scan_output" == *"RuleID:"*"generic-api-key"* ]]
          - uses: actions/setup-dotnet@v6
            with:
              global-json-file: global.json
          - run: dotnet restore --locked-mode
          - run: dotnet format --verify-no-changes --no-restore
          - run: dotnet build -c Release --no-restore
          - run: dotnet test -c Release --no-build
          - run: docker build -t investec-mcp:ci .
          - name: Check production image isolation
            run: |
              image_user="$(docker image inspect investec-mcp:ci --format '{{.Config.User}}')"
              test -n "$image_user"
              test "$image_user" != "0"
              test "$(docker image inspect investec-mcp:ci --format '{{json .Config.ExposedPorts}}')" = "null"
          - run: docker build --target protocol-test -t investec-mcp:protocol-test .
          - run: dotnet test -c Release --no-build --filter FullyQualifiedName~DockerProtocolTests
            env:
              INVESTEC_DOCKER_TEST_IMAGE: investec-mcp:protocol-test
              INVESTEC_DOCKER_PRODUCTION_IMAGE: investec-mcp:ci
    ✓ • 0ms

## Activity

    Opened https://github.com/JohannesMogashoa/investec-mcp-dotnet/actions

## Activity

    Searched the web for site:github.com/JohannesMogashoa/investec-mcp-dotnet/actions investec-mcp-dotnet CI

## Activity

    Opened https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs?per_page=5

## Activity

    $ gh run list --repo JohannesMogashoa/investec-mcp-dotnet --limit 5
    error connecting to api.github.com
    check your internet connection or https://githubstatus.com
    ✗ (1) • 111ms

## Activity

    $ gh run list --repo JohannesMogashoa/investec-mcp-dotnet --limit 5
    failed to get runs: HTTP 401: Bad credentials (https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs?per_page=5&exclude_pull_requests=true)
    ✗ (1) • 319ms

## Activity

    $ git log --all --oneline -- .github/workflows/ci.yml docs/release-status.md GITHUB_BACKLOG.md
    e20d3b1 Complete Codex V1 release gate
    37864a9 Add security documentation and enhance account authorization tests
    937ad39 docs: Update GITHUB_BACKLOG with remaining work details for various tasks
    510ffd8 feat: Implement Investec banking gateway with account, balance, and transaction functionalities
    9e8c0b3 Refactor Program class and add CI workflow with initial test setup
    4c738bb Add initial project structure for InvestecMcp application
    ✓ • 0ms

## Activity

    $ git ls-tree -r --name-only HEAD | sort; git status --porcelain=v1
    .dockerignore
    .editorconfig
    .gitattributes
    .github/workflows/ci.yml
    .gitignore
    .gitleaks.toml
    AGENTS.md
    Directory.Build.props
    Dockerfile
    GITHUB_BACKLOG.md
    InvestecMcp.slnx
    README.md
    TECHNICAL_SPEC.md
    docs/codex.md
    docs/configuration.md
    docs/docker.md
    docs/implementation-plan.md
    docs/investec-api-contract.md
    docs/native-clients.md
    docs/release-notes-v0.1.0.md
    docs/release-status.md
    docs/sa-pb-account-information.yaml
    docs/security.md
    global.json
    src/InvestecMcp/Banking/IInvestecGateway.cs
    src/InvestecMcp/Banking/InvestecGateway.cs
    src/InvestecMcp/Banking/InvestecGatewayException.cs
    src/InvestecMcp/Banking/InvestecResponseParser.cs
    src/InvestecMcp/Banking/InvestecResponses.cs
    src/InvestecMcp/Banking/InvestecTokenProvider.cs
    src/InvestecMcp/InvestecMcp.csproj
    src/InvestecMcp/Program.cs
    src/InvestecMcp/Security/AccountAuthorization.cs
    src/InvestecMcp/Security/InvestecOptions.cs
    src/InvestecMcp/Tools/BankingTools.cs
    src/InvestecMcp/packages.lock.json
    tests/InvestecMcp.Tests/AccountAuthorizationTests.cs
    tests/InvestecMcp.Tests/BankingSecurityTests.cs
    tests/InvestecMcp.Tests/BankingToolsTests.cs
    tests/InvestecMcp.Tests/DockerProtocolTests.cs
    tests/InvestecMcp.Tests/Fixtures/accounts.json
    tests/InvestecMcp.Tests/Fixtures/balance.json
    tests/InvestecMcp.Tests/Fixtures/token.json
    tests/InvestecMcp.Tests/Fixtures/transactions.json
    tests/InvestecMcp.Tests/InvestecFailureTests.cs
    tests/InvestecMcp.Tests/InvestecGatewayTests.cs
    tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj
    tests/InvestecMcp.Tests/InvestecOptionsTests.cs
    tests/InvestecMcp.Tests/InvestecResponseParserTests.cs
    tests/InvestecMcp.Tests/ProductionToolDiscoveryTests.cs
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs
    tests/InvestecMcp.Tests/StdioBankingTests.cs
    tests/InvestecMcp.Tests/StdioDiscoveryTests.cs
    tests/InvestecMcp.Tests/StdioTestServer.cs
    tests/InvestecMcp.Tests/packages.lock.json
    ?? GEMINI.md
    ✓ • 0ms

## Activity

    $ sed -n '1,80p' README.md; git show -s --format=fuller HEAD; git show HEAD:.github/workflows/ci.yml | sed -n '1,40p'
    # Investec MCP
    
    Investec MCP is a .NET 11 stdio server that provides three read-only Investec tools for listing accounts, reading balances, and retrieving transactions. You can try the connector with Investec's stateless mock-data sandbox before configuring a production key.
    
    ## Try sandbox mode
    
    Set the following environment variables for the MCP server process, using sandbox credentials supplied by Investec:
    
    ```text
    INVESTEC_API_ENVIRONMENT=sandbox
    INVESTEC_CLIENT_ID=<sandbox client ID>
    INVESTEC_CLIENT_SECRET=<sandbox client secret>
    INVESTEC_API_KEY=<sandbox API key>
    INVESTEC_SCOPES=accounts balances transactions
    ```
    
    Keep credentials in a private environment or OS secret store. Do not put them in this repository or directly in shared MCP configuration. Sandbox data is mock data and stateless. Calls can be repeated, and balances do not change after sandbox transfers. The connector remains read-only and does not expose transfer, payment, or document tools.
    
    See [Codex setup](docs/codex.md), [sandbox and production configuration](docs/configuration.md), [Docker stdio setup](docs/docker.md), and [security and operations](docs/security.md). Claude Desktop and Copilot setup is documented for a later phase in [native desktop setup](docs/native-clients.md). Banking tool results may be sent by your MCP client to a hosted AI provider; review its data handling before connecting real accounts.
    
    ## Build and run
    
    Install SDK 11.0.100 as pinned in [global.json](global.json). With the .NET Backports repository configured in Ubuntu 22.04 under WSL, run `sudo apt install dotnet-sdk-11.0`. The project also accepts an SDK installed in the repository’s `.dotnet/` directory.
    
    Run these commands from the repository root.
    
    ```sh
    dotnet restore --locked-mode
    dotnet build -c Release
    dotnet test -c Release
    dotnet publish src/InvestecMcp/InvestecMcp.csproj -c Release -o ./publish
    ```
    
    Configure your MCP client to launch the published DLL using an absolute path.
    
    ```sh
    dotnet /ABSOLUTE/PATH/publish/InvestecMcp.dll
    ```
    
    For a project-local SDK, use its absolute `dotnet` path to launch the DLL. The server uses no HTTP listener. Standard output carries MCP messages and standard error carries logs. Native and Docker protocol tests use synthetic responses without Investec credentials.
    
    ## Dependency updates
    
    Projects enable NuGet lock files. Commit each project's `packages.lock.json` generated by a successful restore. Run `dotnet restore --locked-mode` to verify committed locks. When changing a package reference, run `dotnet restore --force-evaluate` and review the resulting lock file changes alongside the reference change.
    
    See [the technical specification](TECHNICAL_SPEC.md) and [the implementation backlog](GITHUB_BACKLOG.md) for the V1 scope.
    commit e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3
    Author:     Johannes Mogashoa <yngstln.dev@gmail.com>
    AuthorDate: Tue Nov 24 22:40:54 2026 +0200
    Commit:     Johannes Mogashoa <yngstln.dev@gmail.com>
    CommitDate: Tue Nov 24 22:40:54 2026 +0200
    
        Complete Codex V1 release gate
    name: CI
    
    on:
      push:
      pull_request:
    
    permissions:
      contents: read
    
    jobs:
      test:
        runs-on: ubuntu-latest
        steps:
          - uses: actions/checkout@v7
            with:
              persist-credentials: false
              fetch-depth: 0
          - name: Scan Git history for secrets
            run: docker run --rm -v "$PWD:/repo:ro" ghcr.io/gitleaks/gitleaks:v8.30.1@sha256:c00b6bd0aeb3071cbcb79009cb16a60dd9e0a7c60e2be9ab65d25e6bc8abbb7f git --redact --no-banner --config /repo/.gitleaks.toml /repo
          - name: Verify secret detection with synthetic canary
            shell: bash
            run: |
              set +e
              scan_output="$(printf 'access_token = "%s%s"\n' 'CANARY_J9qW4eR7tY2uI5oP8' 'aS3dF6gH1jK4lZ7xC0vB9nM2' | docker run --rm -i -v "$PWD:/repo:ro" ghcr.io/gitleaks/gitleaks:v8.30.1@sha256:c00b6bd0aeb3071cbcb79009cb16a60dd9e0a7c60e2be9ab65d25e6bc8abbb7f stdin --redact --no-banner --config /repo/.gitleaks.toml --verbose 2>&1)"
              scan_status=$?
              set -e
              test "$scan_status" -eq 1
              [[ "$scan_output" == *"RuleID:"*"generic-api-key"* ]]
          - uses: actions/setup-dotnet@v6
            with:
              global-json-file: global.json
          - run: dotnet restore --locked-mode
          - run: dotnet format --verify-no-changes --no-restore
          - run: dotnet build -c Release --no-restore
          - run: dotnet test -c Release --no-build
          - run: docker build -t investec-mcp:ci .
          - name: Check production image isolation
            run: |
              image_user="$(docker image inspect investec-mcp:ci --format '{{.Config.User}}')"
              test -n "$image_user"
    ✓ • 0ms

## Activity

    $ find . -path './.git' -prune -o -path '*/bin' -prune -o -path '*/obj' -prune -o -type f -print0 | xargs -0 rg -n "TODO|FIXME|HACK|XXX|NotImplementedException|throw new NotSupportedException"
    ./tests/InvestecMcp.Tests/AccountAuthorizationTests.cs:108:            throw new NotSupportedException();
    ./tests/InvestecMcp.Tests/AccountAuthorizationTests.cs:112:            throw new NotSupportedException();
    ./docs/sa-pb-account-information.yaml:704:                - beneficiaryAccountId: XXXXXXXXXX
    ./docs/sa-pb-account-information.yaml:724:                      BeneficiaryAccountId: XXXXXXXXXX
    ./docs/sa-pb-account-information.yaml:849:                      BeneficiaryAccountId: XXXXXXXXXX
    ✓ • 0ms

## Activity

    $ curl -fsSL 'https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs?per_page=5'
    {
      "total_count": 1,
      "workflow_runs": [
        {
          "id": 45484140145,
          "name": "CI",
          "node_id": "WFR_kwLOV6qnss8AAAAKlxDmcQ",
          "head_branch": "master",
          "head_sha": "e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3",
          "path": ".github/workflows/ci.yml",
          "display_title": "Complete Codex V1 release gate",
          "run_number": 1,
          "event": "push",
          "status": "completed",
          "conclusion": "success",
          "workflow_id": 429540553,
          "check_suite_id": 123074596789,
          "check_suite_node_id": "CS_kwDOV6qnss8AAAAcp9FPtQ",
          "url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145",
          "html_url": "https://github.com/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145",
          "pull_requests": [
    
          ],
          "created_at": "2026-11-24T20:45:44Z",
          "updated_at": "2026-11-24T20:46:51Z",
          "actor": {
            "login": "JohannesMogashoa",
            "id": 66737801,
            "node_id": "MDQ6VXNlcjY2NzM3ODAx",
            "avatar_url": "https://avatars.githubusercontent.com/u/66737801?v=4",
            "gravatar_id": "",
            "url": "https://api.github.com/users/JohannesMogashoa",
            "html_url": "https://github.com/JohannesMogashoa",
            "followers_url": "https://api.github.com/users/JohannesMogashoa/followers",
            "following_url": "https://api.github.com/users/JohannesMogashoa/following{/other_user}",
            "gists_url": "https://api.github.com/users/JohannesMogashoa/gists{/gist_id}",
            "starred_url": "https://api.github.com/users/JohannesMogashoa/starred{/owner}{/repo}",
            "subscriptions_url": "https://api.github.com/users/JohannesMogashoa/subscriptions",
            "organizations_url": "https://api.github.com/users/JohannesMogashoa/orgs",
            "repos_url": "https://api.github.com/users/JohannesMogashoa/repos",
            "events_url": "https://api.github.com/users/JohannesMogashoa/events{/privacy}",
            "received_events_url": "https://api.github.com/users/JohannesMogashoa/received_events",
            "type": "User",
            "user_view_type": "public",
            "site_admin": false
          },
          "run_attempt": 1,
          "referenced_workflows": [
    
          ],
          "run_started_at": "2026-11-24T20:45:44Z",
          "triggering_actor": {
            "login": "JohannesMogashoa",
            "id": 66737801,
            "node_id": "MDQ6VXNlcjY2NzM3ODAx",
            "avatar_url": "https://avatars.githubusercontent.com/u/66737801?v=4",
            "gravatar_id": "",
            "url": "https://api.github.com/users/JohannesMogashoa",
            "html_url": "https://github.com/JohannesMogashoa",
            "followers_url": "https://api.github.com/users/JohannesMogashoa/followers",
            "following_url": "https://api.github.com/users/JohannesMogashoa/following{/other_user}",
            "gists_url": "https://api.github.com/users/JohannesMogashoa/gists{/gist_id}",
            "starred_url": "https://api.github.com/users/JohannesMogashoa/starred{/owner}{/repo}",
            "subscriptions_url": "https://api.github.com/users/JohannesMogashoa/subscriptions",
            "organizations_url": "https://api.github.com/users/JohannesMogashoa/orgs",
            "repos_url": "https://api.github.com/users/JohannesMogashoa/repos",
            "events_url": "https://api.github.com/users/JohannesMogashoa/events{/privacy}",
            "received_events_url": "https://api.github.com/users/JohannesMogashoa/received_events",
            "type": "User",
            "user_view_type": "public",
            "site_admin": false
          },
          "jobs_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145/jobs",
          "logs_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145/logs",
          "check_suite_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/check-suites/123074596789",
          "artifacts_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145/artifacts",
          "cancel_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145/cancel",
          "rerun_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145/rerun",
          "previous_attempt_url": null,
          "workflow_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/actions/workflows/429540553",
          "head_commit": {
            "id": "e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3",
            "tree_id": "0acde0e81258d76a43e25952d4816d71903b4805",
            "message": "Complete Codex V1 release gate",
            "timestamp": "2026-11-24T20:40:54Z",
            "author": {
              "name": "Johannes Mogashoa",
              "email": "yngstln.dev@gmail.com"
            },
            "committer": {
              "name": "Johannes Mogashoa",
              "email": "yngstln.dev@gmail.com"
            }
          },
          "repository": {
            "id": 1470801842,
            "node_id": "R_kgDOV6qnsg",
            "name": "investec-mcp-dotnet",
            "full_name": "JohannesMogashoa/investec-mcp-dotnet",
            "private": false,
            "owner": {
              "login": "JohannesMogashoa",
              "id": 66737801,
              "node_id": "MDQ6VXNlcjY2NzM3ODAx",
              "avatar_url": "https://avatars.githubusercontent.com/u/66737801?v=4",
              "gravatar_id": "",
              "url": "https://api.github.com/users/JohannesMogashoa",
              "html_url": "https://github.com/JohannesMogashoa",
              "followers_url": "https://api.github.com/users/JohannesMogashoa/followers",
              "following_url": "https://api.github.com/users/JohannesMogashoa/following{/other_user}",
              "gists_url": "https://api.github.com/users/JohannesMogashoa/gists{/gist_id}",
              "starred_url": "https://api.github.com/users/JohannesMogashoa/starred{/owner}{/repo}",
              "subscriptions_url": "https://api.github.com/users/JohannesMogashoa/subscriptions",
              "organizations_url": "https://api.github.com/users/JohannesMogashoa/orgs",
              "repos_url": "https://api.github.com/users/JohannesMogashoa/repos",
              "events_url": "https://api.github.com/users/JohannesMogashoa/events{/privacy}",
              "received_events_url": "https://api.github.com/users/JohannesMogashoa/received_events",
              "type": "User",
              "user_view_type": "public",
              "site_admin": false
            },
            "html_url": "https://github.com/JohannesMogashoa/investec-mcp-dotnet",
            "description": null,
            "fork": false,
            "url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet",
            "forks_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/forks",
            "keys_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/keys{/key_id}",
            "collaborators_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/collaborators{/collaborator}",
            "teams_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/teams",
            "hooks_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/hooks",
            "issue_events_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/issues/events{/number}",
            "events_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/events",
            "assignees_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/assignees{/user}",
            "branches_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/branches{/branch}",
            "tags_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/tags",
            "blobs_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/blobs{/sha}",
            "git_tags_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/tags{/sha}",
            "git_refs_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/refs{/sha}",
            "trees_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/trees{/sha}",
            "statuses_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/statuses/{sha}",
            "languages_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/languages",
            "stargazers_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/stargazers",
            "contributors_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/contributors",
            "subscribers_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/subscribers",
            "subscription_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/subscription",
            "commits_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/commits{/sha}",
            "git_commits_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/commits{/sha}",
            "comments_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/comments{/number}",
            "issue_comment_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/issues/comments{/number}",
            "contents_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/contents/{+path}",
            "compare_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/compare/{base}...{head}",
            "merges_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/merges",
            "archive_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/{archive_format}{/ref}",
            "downloads_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/downloads",
            "issues_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/issues{/number}",
            "pulls_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/pulls{/number}",
            "milestones_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/milestones{/number}",
            "notifications_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/notifications{?since,all,participating}",
            "labels_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/labels{/name}",
            "releases_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/releases{/id}",
            "deployments_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/deployments"
          },
          "head_repository": {
            "id": 1470801842,
            "node_id": "R_kgDOV6qnsg",
            "name": "investec-mcp-dotnet",
            "full_name": "JohannesMogashoa/investec-mcp-dotnet",
            "private": false,
            "owner": {
              "login": "JohannesMogashoa",
              "id": 66737801,
              "node_id": "MDQ6VXNlcjY2NzM3ODAx",
              "avatar_url": "https://avatars.githubusercontent.com/u/66737801?v=4",
              "gravatar_id": "",
              "url": "https://api.github.com/users/JohannesMogashoa",
              "html_url": "https://github.com/JohannesMogashoa",
              "followers_url": "https://api.github.com/users/JohannesMogashoa/followers",
              "following_url": "https://api.github.com/users/JohannesMogashoa/following{/other_user}",
              "gists_url": "https://api.github.com/users/JohannesMogashoa/gists{/gist_id}",
              "starred_url": "https://api.github.com/users/JohannesMogashoa/starred{/owner}{/repo}",
              "subscriptions_url": "https://api.github.com/users/JohannesMogashoa/subscriptions",
              "organizations_url": "https://api.github.com/users/JohannesMogashoa/orgs",
              "repos_url": "https://api.github.com/users/JohannesMogashoa/repos",
              "events_url": "https://api.github.com/users/JohannesMogashoa/events{/privacy}",
              "received_events_url": "https://api.github.com/users/JohannesMogashoa/received_events",
              "type": "User",
              "user_view_type": "public",
              "site_admin": false
            },
            "html_url": "https://github.com/JohannesMogashoa/investec-mcp-dotnet",
            "description": null,
            "fork": false,
            "url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet",
            "forks_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/forks",
            "keys_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/keys{/key_id}",
            "collaborators_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/collaborators{/collaborator}",
            "teams_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/teams",
            "hooks_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/hooks",
            "issue_events_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/issues/events{/number}",
            "events_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/events",
            "assignees_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/assignees{/user}",
            "branches_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/branches{/branch}",
            "tags_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/tags",
            "blobs_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/blobs{/sha}",
            "git_tags_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/tags{/sha}",
            "git_refs_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/refs{/sha}",
            "trees_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/trees{/sha}",
            "statuses_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/statuses/{sha}",
            "languages_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/languages",
            "stargazers_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/stargazers",
            "contributors_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/contributors",
            "subscribers_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/subscribers",
            "subscription_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/subscription",
            "commits_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/commits{/sha}",
            "git_commits_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/commits{/sha}",
            "comments_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/comments{/number}",
            "issue_comment_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/issues/comments{/number}",
            "contents_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/contents/{+path}",
            "compare_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/compare/{base}...{head}",
            "merges_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/merges",
            "archive_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/{archive_format}{/ref}",
            "downloads_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/downloads",
            "issues_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/issues{/number}",
            "pulls_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/pulls{/number}",
            "milestones_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/milestones{/number}",
            "notifications_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/notifications{?since,all,participating}",
            "labels_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/labels{/name}",
            "releases_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/releases{/id}",
            "deployments_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/deployments"
          }
        }
      ]
    }
    ✓ • 587ms

## Activity

    $ curl -fsSL 'https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/branches/master'
    {
      "name": "master",
      "commit": {
        "sha": "e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3",
        "node_id": "C_kwDOV6qnstoAKGUyMGQzYjE0ZjljYjI2ZTU2ZTdmZTFlMDBhMjQ1NjlkYWFmMTViYjM",
        "commit": {
          "author": {
            "name": "Johannes Mogashoa",
            "email": "yngstln.dev@gmail.com",
            "date": "2026-11-24T20:40:54Z"
          },
          "committer": {
            "name": "Johannes Mogashoa",
            "email": "yngstln.dev@gmail.com",
            "date": "2026-11-24T20:40:54Z"
          },
          "message": "Complete Codex V1 release gate",
          "tree": {
            "sha": "0acde0e81258d76a43e25952d4816d71903b4805",
            "url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/trees/0acde0e81258d76a43e25952d4816d71903b4805"
          },
          "url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/git/commits/e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3",
          "comment_count": 0,
          "verification": {
            "verified": false,
            "reason": "unsigned",
            "signature": null,
            "payload": null,
            "verified_at": null
          }
        },
        "url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/commits/e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3",
        "html_url": "https://github.com/JohannesMogashoa/investec-mcp-dotnet/commit/e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3",
        "comments_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/commits/e20d3b14f9cb26e56e7fe1e00a24569daaf15bb3/comments",
        "author": {
          "login": "JohannesMogashoa",
          "id": 66737801,
          "node_id": "MDQ6VXNlcjY2NzM3ODAx",
          "avatar_url": "https://avatars.githubusercontent.com/u/66737801?v=4",
          "gravatar_id": "",
          "url": "https://api.github.com/users/JohannesMogashoa",
          "html_url": "https://github.com/JohannesMogashoa",
          "followers_url": "https://api.github.com/users/JohannesMogashoa/followers",
          "following_url": "https://api.github.com/users/JohannesMogashoa/following{/other_user}",
          "gists_url": "https://api.github.com/users/JohannesMogashoa/gists{/gist_id}",
          "starred_url": "https://api.github.com/users/JohannesMogashoa/starred{/owner}{/repo}",
          "subscriptions_url": "https://api.github.com/users/JohannesMogashoa/subscriptions",
          "organizations_url": "https://api.github.com/users/JohannesMogashoa/orgs",
          "repos_url": "https://api.github.com/users/JohannesMogashoa/repos",
          "events_url": "https://api.github.com/users/JohannesMogashoa/events{/privacy}",
          "received_events_url": "https://api.github.com/users/JohannesMogashoa/received_events",
          "type": "User",
          "user_view_type": "public",
          "site_admin": false
        },
        "committer": {
          "login": "JohannesMogashoa",
          "id": 66737801,
          "node_id": "MDQ6VXNlcjY2NzM3ODAx",
          "avatar_url": "https://avatars.githubusercontent.com/u/66737801?v=4",
          "gravatar_id": "",
          "url": "https://api.github.com/users/JohannesMogashoa",
          "html_url": "https://github.com/JohannesMogashoa",
          "followers_url": "https://api.github.com/users/JohannesMogashoa/followers",
          "following_url": "https://api.github.com/users/JohannesMogashoa/following{/other_user}",
          "gists_url": "https://api.github.com/users/JohannesMogashoa/gists{/gist_id}",
          "starred_url": "https://api.github.com/users/JohannesMogashoa/starred{/owner}{/repo}",
          "subscriptions_url": "https://api.github.com/users/JohannesMogashoa/subscriptions",
          "organizations_url": "https://api.github.com/users/JohannesMogashoa/orgs",
          "repos_url": "https://api.github.com/users/JohannesMogashoa/repos",
          "events_url": "https://api.github.com/users/JohannesMogashoa/events{/privacy}",
          "received_events_url": "https://api.github.com/users/JohannesMogashoa/received_events",
          "type": "User",
          "user_view_type": "public",
          "site_admin": false
        },
        "parents": [
          {
            "sha": "37864a947e832eaa0bbbe354f929c6856742f2ae",
            "url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/commits/37864a947e832eaa0bbbe354f929c6856742f2ae",
            "html_url": "https://github.com/JohannesMogashoa/investec-mcp-dotnet/commit/37864a947e832eaa0bbbe354f929c6856742f2ae"
          }
        ]
      },
      "_links": {
        "self": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/branches/master",
        "html": "https://github.com/JohannesMogashoa/investec-mcp-dotnet/tree/master"
      },
      "protected": false,
      "protection": {
        "enabled": false,
        "required_status_checks": {
          "enforcement_level": "off",
          "contexts": [
    
          ],
          "checks": [
    
          ]
        }
      },
      "protection_url": "https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/branches/master/protection"
    }
    ✓ • 365ms

## Activity

    $ curl -fsSL 'https://api.github.com/repos/JohannesMogashoa/investec-mcp-dotnet/releases?per_page=5'
    [
    
    ]
    ✓ • 258ms

## Assistant

V1 is effectively complete. The tagged commit `v0.1.0` is at `origin/master`, and the [hosted CI run passed](https://github.com/JohannesMogashoa/investec-mcp-dotnet/actions/runs/45484140145). No core V1 implementation work remains.

What is still outstanding, in priority order:

1. Production API validation

   - Test with a restricted personal production key.
   - Confirm the exact three read scopes and bank-side account restrictions.
   - Verify transaction lookback, date boundaries, timezone behavior, pagination, rate-limit headers, and error envelopes.
   - Implement multi-page transaction retrieval once Investec documents the paging request contract. Currently the server safely rejects incomplete multi-page responses rather than claiming complete history.

   See [investec-api-contract.md](/home/stallion/projects/investec-mcp-dotnet/docs/investec-api-contract.md:25).

2. Repository hardening and documentation cleanup

   - Enable branch protection and make CI required; `master` is currently unprotected.
   - Update [release-status.md](/home/stallion/projects/investec-mcp-dotnet/docs/release-status.md:15) and [GITHUB_BACKLOG.md](/home/stallion/projects/investec-mcp-dotnet/GITHUB_BACKLOG.md:37), which still say no GitHub repository/hosted CI exists.
   - Mark the clean-checkout build criterion complete—the hosted CI has now demonstrated it.
   - Optionally publish a formal [GitHub Release](https://github.com/JohannesMogashoa/investec-mcp-dotnet/releases); currently there is only the `v0.1.0` tag.
   - Decide whether to commit or discard the untracked [GEMINI.md](/home/stallion/projects/investec-mcp-dotnet/GEMINI.md).

3. Project tracking

   - There are currently [no GitHub issues](https://github.com/JohannesMogashoa/investec-mcp-dotnet/issues).
   - `ISSUES.json` was never generated, despite the repository guidance mentioning it. The Markdown backlog remains the only tracker.

4. Additional client acceptance

   - Run the documented manual acceptance in Claude Desktop.
   - Run it in VS Code/Copilot.
   - Confirm exact three-tool discovery and all three calls using synthetic data, then the sandbox.

5. Optional post-V1 features

   - Pending transactions, after semantics are verified.
   - Spending summaries/categorization.
   - Secure local persistence.
   - Remote HTTP transport and ChatGPT connectivity.
   - Desktop/native packaging.

So the practical next move is repository hardening and documentation cleanup, followed by restricted production-key validation. The feature itself is already a completed V1 release.

## User

I want this to be an OSS project more than a major personal one. the idea is to let others use it, contribute to it, fork it, make it their own etc. furthermore, i would like to be able to test this MCP server using the "sandbox" credentials first as that is what many others will use.

## Assistant

That changes the priority quite a bit: production-key validation becomes optional maintainer testing, while a zero-friction sandbox onboarding path and standard OSS contribution infrastructure become the real release criteria. I’ll map the current repository against that goal and identify the smallest changes needed for a contributor-friendly, sandbox-first release.

## Activity

    $ for f in LICENSE LICENSE.md CONTRIBUTING.md CODE_OF_CONDUCT.md SECURITY.md CHANGELOG.md .env.example .github/dependabot.yml .github/pull_request_template.md; do if test -e "$f"; then printf '%s\n' "$f"; else printf 'MISSING %s\n' "$f"; fi; done; find .github -maxdepth 3 -type f -print | sort
    MISSING LICENSE
    MISSING LICENSE.md
    MISSING CONTRIBUTING.md
    MISSING CODE_OF_CONDUCT.md
    MISSING SECURITY.md
    MISSING CHANGELOG.md
    MISSING .env.example
    MISSING .github/dependabot.yml
    MISSING .github/pull_request_template.md
    .github/workflows/ci.yml
    ✓ • 0ms

## Activity

    $ sed -n '1,300p' src/InvestecMcp/Security/InvestecOptions.cs; sed -n '1,240p' src/InvestecMcp/Program.cs; sed -n '1,260p' Dockerfile
    using System.Globalization;
    using Microsoft.Extensions.Configuration;
    
    namespace InvestecMcp.Security;
    
    public sealed class InvestecOptions
    {
        private static readonly HashSet<string> ApprovedScopes =
            new(StringComparer.Ordinal) { "accounts", "balances", "transactions" };
    
        private InvestecOptions(
            string clientId,
            string clientSecret,
            string apiKey,
            string scopes,
            IReadOnlySet<string> allowedAccountIds,
            Uri apiBaseUri,
            Uri tokenUri,
            TimeSpan httpTimeout,
            int maxTransactionDays,
            int maxTransactionItems,
            int maxResponseBytes)
        {
            ClientId = clientId;
            ClientSecret = clientSecret;
            ApiKey = apiKey;
            Scopes = scopes;
            AllowedAccountIds = allowedAccountIds;
            ApiBaseUri = apiBaseUri;
            TokenUri = tokenUri;
            HttpTimeout = httpTimeout;
            MaxTransactionDays = maxTransactionDays;
            MaxTransactionItems = maxTransactionItems;
            MaxResponseBytes = maxResponseBytes;
        }
    
        public string ClientId { get; }
        public string ClientSecret { get; }
        public string ApiKey { get; }
        public string Scopes { get; }
        public IReadOnlySet<string> AllowedAccountIds { get; }
        public Uri ApiBaseUri { get; }
        public Uri TokenUri { get; }
        public TimeSpan HttpTimeout { get; }
        public int MaxTransactionDays { get; }
        public int MaxTransactionItems { get; }
        public int MaxResponseBytes { get; }
    
        public static InvestecOptions FromConfiguration(IConfiguration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);
    
            var clientId = Required(configuration, "INVESTEC_CLIENT_ID");
            var clientSecret = Required(configuration, "INVESTEC_CLIENT_SECRET");
            var apiKey = Required(configuration, "INVESTEC_API_KEY");
            var scopes = Required(configuration, "INVESTEC_SCOPES")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    
            if (scopes.Length == 0 || scopes.Distinct(StringComparer.Ordinal).Count() != scopes.Length ||
                scopes.Any(scope => !ApprovedScopes.Contains(scope)))
            {
                throw Invalid("INVESTEC_SCOPES");
            }
    
            var environment = configuration["INVESTEC_API_ENVIRONMENT"] ?? "production";
            var origin = environment switch
            {
                "production" => "https://openapi.investec.com",
                "sandbox" => "https://openapisandbox.investec.com",
                _ => throw Invalid("INVESTEC_API_ENVIRONMENT")
            };
    
            if (!string.IsNullOrWhiteSpace(configuration["INVESTEC_BASE_URL"]) ||
                !string.IsNullOrWhiteSpace(configuration["INVESTEC_TOKEN_URL"]))
            {
                throw Invalid("INVESTEC_BASE_URL or INVESTEC_TOKEN_URL");
            }
    
            var allowlist = new HashSet<string>(StringComparer.Ordinal);
            var accountList = configuration["INVESTEC_ALLOWED_ACCOUNT_IDS"];
            if (accountList is not null)
            {
                foreach (var accountId in accountList.Split(',', StringSplitOptions.TrimEntries))
                {
                    if (string.IsNullOrEmpty(accountId) || accountId.Any(char.IsControl))
                    {
                        throw Invalid("INVESTEC_ALLOWED_ACCOUNT_IDS");
                    }
    
                    allowlist.Add(accountId);
                }
            }
    
            return new InvestecOptions(
                clientId,
                clientSecret,
                apiKey,
                string.Join(' ', scopes),
                allowlist,
                new Uri($"{origin}/za/pb/v1/"),
                new Uri($"{origin}/identity/v2/oauth2/token"),
                TimeSpan.FromSeconds(BoundedInteger(configuration, "INVESTEC_HTTP_TIMEOUT_SECONDS", 15, 1, 60)),
                BoundedInteger(configuration, "INVESTEC_MAX_TRANSACTION_DAYS", 90, 1, 90),
                BoundedInteger(configuration, "INVESTEC_MAX_TRANSACTION_ITEMS", 200, 1, 1000),
                BoundedInteger(configuration, "INVESTEC_MAX_RESPONSE_BYTES", 65536, 1024, 1048576));
        }
    
        private static string Required(IConfiguration configuration, string key)
        {
            var value = configuration[key];
            return string.IsNullOrWhiteSpace(value) ? throw Invalid(key) : value.Trim();
        }
    
        private static int BoundedInteger(IConfiguration configuration, string key, int fallback, int minimum, int maximum)
        {
            var raw = configuration[key];
            if (raw is null)
            {
                return fallback;
            }
    
            if (!int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ||
                value < minimum || value > maximum)
            {
                throw Invalid(key);
            }
    
            return value;
        }
    
        private static InvalidOperationException Invalid(string key) =>
            new($"Invalid or missing configuration setting: {key}.");
    }
    using System.Runtime.CompilerServices;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Console;
    using InvestecMcp.Banking;
    using InvestecMcp.Security;
    using InvestecMcp.Tools;
    
    [assembly: InternalsVisibleTo("InvestecMcp.Tests")]
    
    namespace InvestecMcp;
    
    internal static class Program
    {
        private static Task Main(string[] args) => RunAsync(args);
    
        internal static Task RunAsync(string[] args, Action<IMcpServerBuilder>? configureTools = null)
        {
            var builder = Host.CreateApplicationBuilder(args);
    
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Services.PostConfigure<ConsoleLoggerOptions>(options =>
            {
                options.LogToStandardErrorThreshold = LogLevel.Trace;
            });
    
            var server = builder.Services.AddMcpServer()
                .WithStdioServerTransport();
    
            if (configureTools is null)
            {
                var options = InvestecOptions.FromConfiguration(builder.Configuration);
                builder.Services.AddSingleton(options);
                builder.Services.AddSingleton(TimeProvider.System);
                builder.Services.AddHttpClient<InvestecTokenProvider>();
                builder.Services.AddHttpClient<IInvestecGateway, InvestecGateway>();
                builder.Services.AddSingleton<AccountAuthorization>();
                server.WithTools<BankingTools>();
            }
            else
            {
                configureTools(server);
            }
    
            return builder.Build().RunAsync();
        }
    }
    FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
    WORKDIR /src
    COPY global.json Directory.Build.props InvestecMcp.slnx ./
    COPY src/InvestecMcp/InvestecMcp.csproj src/InvestecMcp/packages.lock.json src/InvestecMcp/
    RUN dotnet restore src/InvestecMcp/InvestecMcp.csproj --locked-mode
    COPY src/InvestecMcp/ src/InvestecMcp/
    RUN dotnet publish src/InvestecMcp/InvestecMcp.csproj -c Release --no-restore -o /app
    
    FROM build AS protocol-test-build
    COPY tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj tests/InvestecMcp.Tests/packages.lock.json tests/InvestecMcp.Tests/
    RUN dotnet restore tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj --locked-mode
    COPY tests/InvestecMcp.Tests/ tests/InvestecMcp.Tests/
    RUN dotnet publish tests/InvestecMcp.Tests/InvestecMcp.Tests.csproj -c Release --no-restore -o /test-app
    
    FROM mcr.microsoft.com/dotnet/runtime:11.0 AS protocol-test
    WORKDIR /app
    COPY --from=protocol-test-build /test-app/ ./
    USER $APP_UID
    ENTRYPOINT ["dotnet", "InvestecMcp.Tests.dll", "--banking-test"]
    
    FROM mcr.microsoft.com/dotnet/runtime:11.0 AS production
    WORKDIR /app
    COPY --from=build /app/ ./
    USER $APP_UID
    ENTRYPOINT ["dotnet", "InvestecMcp.dll"]
    ✓ • 0ms

## Activity

    $ sed -n '1,280p' tests/InvestecMcp.Tests/SandboxSmokeTests.cs; sed -n '1,300p' docs/configuration.md; sed -n '1,220p' docs/codex.md
    using System.Diagnostics;
    using System.Text.Json;
    using InvestecMcp.Tools;
    
    namespace InvestecMcp.Tests;
    
    public sealed class SandboxSmokeTests
    {
        [Fact]
        public async Task Sandbox_ReadOnlyToolsReturnExpectedShapes_WhenPrivateEnvironmentIsProvided()
        {
            var environmentFile = Environment.GetEnvironmentVariable("INVESTEC_SANDBOX_SMOKE_ENV_FILE");
            if (string.IsNullOrWhiteSpace(environmentFile))
            {
                return;
            }
    
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(90));
            var startInfo = new ProcessStartInfo(
                Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet",
                [typeof(BankingTools).Assembly.Location])
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            foreach (var line in File.ReadAllLines(environmentFile))
            {
                var separator = line.IndexOf('=');
                if (separator > 0)
                {
                    startInfo.Environment[line[..separator]] = line[(separator + 1)..];
                }
            }
    
            Assert.Equal("sandbox", startInfo.Environment["INVESTEC_API_ENVIRONMENT"]);
            Assert.Equal("accounts balances transactions", startInfo.Environment["INVESTEC_SCOPES"]);
            var clientSecret = startInfo.Environment["INVESTEC_CLIENT_SECRET"];
            var apiKey = startInfo.Environment["INVESTEC_API_KEY"];
            Assert.False(string.IsNullOrWhiteSpace(clientSecret));
            Assert.False(string.IsNullOrWhiteSpace(apiKey));
    
            using var server = Process.Start(startInfo)!;
            var diagnostics = server.StandardError.ReadToEndAsync(timeout.Token);
            try
            {
                await ProductionToolDiscoveryTests.SendAsync(server, new
                {
                    jsonrpc = "2.0",
                    id = 1,
                    method = "initialize",
                    @params = new
                    {
                        protocolVersion = "2025-11-25",
                        capabilities = new { },
                        clientInfo = new { name = "sandbox-smoke", version = "1.0" }
                    }
                }, timeout.Token);
                using (var initialized = await ProductionToolDiscoveryTests.ReadResponseAsync(server, timeout.Token))
                {
                    Assert.True(initialized.RootElement.TryGetProperty("result", out _));
                }
    
                await ProductionToolDiscoveryTests.SendAsync(server,
                    new { jsonrpc = "2.0", method = "notifications/initialized" }, timeout.Token);
                await ProductionToolDiscoveryTests.SendAsync(server,
                    new { jsonrpc = "2.0", id = 2, method = "tools/list" }, timeout.Token);
                using (var listed = await ProductionToolDiscoveryTests.ReadResponseAsync(server, timeout.Token))
                {
                    var names = listed.RootElement.GetProperty("result").GetProperty("tools")
                        .EnumerateArray().Select(tool => tool.GetProperty("name").GetString()!).Order().ToArray();
                    Assert.Equal(["get_account_balance", "get_account_transactions", "get_accounts"], names);
                }
    
                using var accounts = await CallAsync(server, 3, "get_accounts", new { }, timeout.Token);
                var accountResult = ToolResult(accounts);
                var discovered = accountResult.GetProperty("accounts");
                Assert.True(discovered.GetArrayLength() > 0);
                var accountId = discovered[0].GetProperty("accountId").GetString();
                Assert.False(string.IsNullOrWhiteSpace(accountId));
    
                using var balance = await CallAsync(server, 4, "get_account_balance",
                    new { accountId }, timeout.Token);
                var balanceResult = ToolResult(balance);
                if (!string.Equals(accountId, balanceResult.GetProperty("accountId").GetString(),
                        StringComparison.Ordinal))
                {
                    Assert.Fail("Sandbox balance account ID did not match the discovered account.");
                }
                Assert.False(string.IsNullOrWhiteSpace(balanceResult.GetProperty("currency").GetString()));
    
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                using var transactions = await CallAsync(server, 5, "get_account_transactions",
                    new
                    {
                        accountId,
                        fromDate = today.AddDays(-1).ToString("yyyy-MM-dd"),
                        toDate = today.ToString("yyyy-MM-dd")
                    }, timeout.Token);
                var transactionResult = ToolResult(transactions);
                if (!string.Equals(accountId, transactionResult.GetProperty("accountId").GetString(),
                        StringComparison.Ordinal))
                {
                    Assert.Fail("Sandbox transaction account ID did not match the discovered account.");
                }
                Assert.False(transactionResult.GetProperty("truncated").GetBoolean());
                Assert.True(transactionResult.GetProperty("transactions").ValueKind == JsonValueKind.Array);
    
                server.StandardInput.Close();
                await server.WaitForExitAsync(timeout.Token);
                Assert.Equal(0, server.ExitCode);
                Assert.Null(await server.StandardOutput.ReadLineAsync(timeout.Token));
                var stderr = await diagnostics;
                Assert.False(stderr.Contains(clientSecret, StringComparison.Ordinal));
                Assert.False(stderr.Contains(apiKey, StringComparison.Ordinal));
            }
            finally
            {
                if (!server.HasExited)
                {
                    server.Kill(entireProcessTree: true);
                    await server.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(5));
                }
            }
        }
    
        private static async Task<JsonDocument> CallAsync(
            Process server, int id, string name, object arguments, CancellationToken cancellationToken)
        {
            await ProductionToolDiscoveryTests.SendAsync(server, new
            {
                jsonrpc = "2.0",
                id,
                method = "tools/call",
                @params = new { name, arguments }
            }, cancellationToken);
            return await ProductionToolDiscoveryTests.ReadResponseAsync(server, cancellationToken);
        }
    
        private static JsonElement ToolResult(JsonDocument document)
        {
            var result = document.RootElement.GetProperty("result");
            if (result.TryGetProperty("isError", out var isError))
            {
                Assert.False(isError.GetBoolean());
            }
            return result.GetProperty("structuredContent").GetProperty("result");
        }
    }
    # Local configuration
    
    ## Account authorization refresh
    
    The server discovers account IDs from Investec and intersects them with `INVESTEC_ALLOWED_ACCOUNT_IDS` when that setting is present. The discovered list is cached for five minutes per server process. At expiry, the next account listing or account-specific call refreshes it before checking authorization. An account removed by Investec can therefore remain usable until the cached list expires; restart the server to force an immediate refresh after revoking an account. If refresh fails, the call fails and the expired list is not used. An empty intersection denies all account-specific calls.
    
    ## Try the connector with Investec's sandbox
    
    Sandbox mode points the same three read-only MCP tools at Investec's mock-data API. It is stateless, so repeated calls return mock data and balances do not change after sandbox transfers. The connector still exposes only account listing, balances, and transaction history.
    
    Set these environment variables in the MCP process environment using the sandbox credentials supplied by Investec:
    
    ```text
    INVESTEC_API_ENVIRONMENT=sandbox
    INVESTEC_CLIENT_ID=<sandbox client ID>
    INVESTEC_CLIENT_SECRET=<sandbox client secret>
    INVESTEC_API_KEY=<sandbox API key>
    INVESTEC_SCOPES=accounts balances transactions
    ```
    
    Keep the credentials in a private environment or OS secret store. Do not paste them into the client configuration file, source tree, or logs. The sandbox also offers transfer, beneficiary payment, and document scopes. This connector accepts only its three read scopes and does not expose those write or document operations.
    
    Launch the server through your MCP client's usual stdio configuration with these variables available to its process, then call `get_accounts`, `get_account_balance`, and `get_account_transactions`. Use this mode for exploration and mock-data testing. Change `INVESTEC_API_ENVIRONMENT` explicitly to `production` when using a production key.
    
    ## Production credentials
    
    Create a personal Direct API key in Investec Online with access to only the intended accounts and read permissions. Supply credentials to the MCP process through private environment variables or a per-user OS secret store that launches the process with those variables. Keep local credential files outside the repository and protect them with user-only permissions.
    
    Required environment variables are `INVESTEC_CLIENT_ID`, `INVESTEC_CLIENT_SECRET`, `INVESTEC_API_KEY`, and `INVESTEC_SCOPES`. The [Private Bank OpenAPI document](sa-pb-account-information.yaml) declares `accounts`, `balances`, and `transactions` for the three read operations; configuration accepts only these scopes. Set `INVESTEC_SCOPES` to the scopes granted to the restricted key. Their live enforcement and the personal key creation labels still need confirmation in [the API contract notes](investec-api-contract.md).
    
    Optional settings are `INVESTEC_API_ENVIRONMENT` (`production` by default or `sandbox`), `INVESTEC_ALLOWED_ACCOUNT_IDS` (comma-separated additional restrictions), `INVESTEC_HTTP_TIMEOUT_SECONDS` (1–60, default 15), `INVESTEC_MAX_TRANSACTION_DAYS` (1–90, default 90), `INVESTEC_MAX_TRANSACTION_ITEMS` (1–1000, default 200), and `INVESTEC_MAX_RESPONSE_BYTES` (1024–1048576, default 65536). The environment determines the fixed Investec origin. Arbitrary base and token URLs are rejected.
    
    Restart the MCP process after changing settings. Startup errors name the invalid setting and omit its value. Never copy a real token, account response, or credential into a test fixture or issue.
    # Codex setup and acceptance
    
    V1 targets Codex as its interactive MCP client. Build the production image from the repository root:
    
    ```sh
    docker build -t investec-mcp:local .
    ```
    
    Create a private environment file outside the repository containing the settings in [local configuration](configuration.md). For the published mock sandbox, set `INVESTEC_API_ENVIRONMENT=sandbox` and `INVESTEC_SCOPES=accounts balances transactions`, then use the sandbox client ID, secret, and API key from the [Private Bank OpenAPI document](sa-pb-account-information.yaml). Set file permissions to user read/write only. Never paste credentials into `codex mcp add` arguments or a shared config file.
    
    Register the stdio server with Codex, replacing the path with the absolute path to your private environment file:
    
    ```sh
    codex mcp add investecSandbox -- docker run --rm -i --env-file /PRIVATE/PATH/investec-sandbox.env --read-only --cap-drop=ALL --security-opt=no-new-privileges --tmpfs /tmp investec-mcp:local
    codex mcp get investecSandbox
    ```
    
    The registered command contains a file path but no credential values. The container uses stdin/stdout for MCP and opens no listening port. It needs outbound HTTPS to reach Investec's sandbox, so do not add `--network=none` for this live mock-data check. Restart an existing Codex session after registration so it discovers the new server.
    
    In Codex, confirm the three tools `get_accounts`, `get_account_balance`, and `get_account_transactions` are available. Use `get_accounts` to obtain a sandbox mock account ID, then call the balance tool and a one-day transaction range for that ID. Review tool results before allowing them into a conversation. The sandbox returns mock data, but conversations can still be retained by the client or model provider.
    
    For a credential-free protocol check, run `dotnet test -c Release --filter FullyQualifiedName~StdioBankingTests`. For a read-only sandbox check that records only test pass/fail, set `INVESTEC_SANDBOX_SMOKE_ENV_FILE` to the private file and run `dotnet test -c Release --filter FullyQualifiedName~SandboxSmokeTests`. The test does not save response payloads. Full native and Docker synthetic checks are described in [Docker setup](docker.md).
    
    If the server is unavailable, check `codex mcp get investecSandbox`, Docker daemon access, the image tag, the absolute environment-file path, and the file permissions. Startup configuration failures name a setting without printing its value. A new Codex session is needed after a config edit. Rebuild the image after code changes.
    
    Local acceptance on 2026-11-24: the registered Codex sandbox server completed account, balance, and short-range transaction tool calls and returned a pass/fail-only result. The private run log contained all three tool events and no sandbox credential values. This verifies Codex with mock sandbox data; it does not establish production-key permissions or complete transaction history.
    ✓ • 0ms

## Activity

    $ rg -n "sandbox|Sandbox|INVESTEC_.*SANDBOX|openapisandbox|dotnet test" README.md docs tests/InvestecMcp.Tests/SandboxSmokeTests.cs .github/workflows/ci.yml
    .github/workflows/ci.yml:35:      - run: dotnet test -c Release --no-build
    .github/workflows/ci.yml:44:      - run: dotnet test -c Release --no-build --filter FullyQualifiedName~DockerProtocolTests
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs:7:public sealed class SandboxSmokeTests
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs:10:    public async Task Sandbox_ReadOnlyToolsReturnExpectedShapes_WhenPrivateEnvironmentIsProvided()
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs:12:        var environmentFile = Environment.GetEnvironmentVariable("INVESTEC_SANDBOX_SMOKE_ENV_FILE");
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs:36:        Assert.Equal("sandbox", startInfo.Environment["INVESTEC_API_ENVIRONMENT"]);
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs:56:                    clientInfo = new { name = "sandbox-smoke", version = "1.0" }
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs:88:                Assert.Fail("Sandbox balance account ID did not match the discovered account.");
    tests/InvestecMcp.Tests/SandboxSmokeTests.cs:104:                Assert.Fail("Sandbox transaction account ID did not match the discovered account.");
    README.md:3:Investec MCP is a .NET 11 stdio server that provides three read-only Investec tools for listing accounts, reading balances, and retrieving transactions. You can try the connector with Investec's stateless mock-data sandbox before configuring a production key.
    README.md:5:## Try sandbox mode
    README.md:7:Set the following environment variables for the MCP server process, using sandbox credentials supplied by Investec:
    README.md:10:INVESTEC_API_ENVIRONMENT=sandbox
    README.md:11:INVESTEC_CLIENT_ID=<sandbox client ID>
    README.md:12:INVESTEC_CLIENT_SECRET=<sandbox client secret>
    README.md:13:INVESTEC_API_KEY=<sandbox API key>
    README.md:17:Keep credentials in a private environment or OS secret store. Do not put them in this repository or directly in shared MCP configuration. Sandbox data is mock data and stateless. Calls can be repeated, and balances do not change after sandbox transfers. The connector remains read-only and does not expose transfer, payment, or document tools.
    README.md:19:See [Codex setup](docs/codex.md), [sandbox and production configuration](docs/configuration.md), [Docker stdio setup](docs/docker.md), and [security and operations](docs/security.md). Claude Desktop and Copilot setup is documented for a later phase in [native desktop setup](docs/native-clients.md). Banking tool results may be sent by your MCP client to a hosted AI provider; review its data handling before connecting real accounts.
    README.md:30:dotnet test -c Release
    docs/release-status.md:10:- Client setup, sandbox exploration, security posture, and troubleshooting are documented without real credentials or banking responses.
    docs/release-status.md:11:- A read-only MCP smoke test passed against Investec's published mock sandbox environment for account discovery, balance, and a short transaction range. It recorded pass/fail only and emitted no response payloads.
    docs/release-status.md:12:- Codex has an enabled local `investecSandbox` stdio server entry. An isolated Codex session called all three read tools against the mock sandbox and reported pass/fail only; its private run log contained no credential values.
    docs/release-status.md:19:- Sandbox date boundaries, pagination behavior, and bank-side account restriction still need verification beyond the successful short-range smoke test. Local account restriction was verified in Codex.
    docs/codex.md:9:Create a private environment file outside the repository containing the settings in [local configuration](configuration.md). For the published mock sandbox, set `INVESTEC_API_ENVIRONMENT=sandbox` and `INVESTEC_SCOPES=accounts balances transactions`, then use the sandbox client ID, secret, and API key from the [Private Bank OpenAPI document](sa-pb-account-information.yaml). Set file permissions to user read/write only. Never paste credentials into `codex mcp add` arguments or a shared config file.
    docs/codex.md:14:codex mcp add investecSandbox -- docker run --rm -i --env-file /PRIVATE/PATH/investec-sandbox.env --read-only --cap-drop=ALL --security-opt=no-new-privileges --tmpfs /tmp investec-mcp:local
    docs/codex.md:15:codex mcp get investecSandbox
    docs/codex.md:18:The registered command contains a file path but no credential values. The container uses stdin/stdout for MCP and opens no listening port. It needs outbound HTTPS to reach Investec's sandbox, so do not add `--network=none` for this live mock-data check. Restart an existing Codex session after registration so it discovers the new server.
    docs/codex.md:20:In Codex, confirm the three tools `get_accounts`, `get_account_balance`, and `get_account_transactions` are available. Use `get_accounts` to obtain a sandbox mock account ID, then call the balance tool and a one-day transaction range for that ID. Review tool results before allowing them into a conversation. The sandbox returns mock data, but conversations can still be retained by the client or model provider.
    docs/codex.md:22:For a credential-free protocol check, run `dotnet test -c Release --filter FullyQualifiedName~StdioBankingTests`. For a read-only sandbox check that records only test pass/fail, set `INVESTEC_SANDBOX_SMOKE_ENV_FILE` to the private file and run `dotnet test -c Release --filter FullyQualifiedName~SandboxSmokeTests`. The test does not save response payloads. Full native and Docker synthetic checks are described in [Docker setup](docker.md).
    docs/codex.md:24:If the server is unavailable, check `codex mcp get investecSandbox`, Docker daemon access, the image tag, the absolute environment-file path, and the file permissions. Startup configuration failures name a setting without printing its value. A new Codex session is needed after a config edit. Rebuild the image after code changes.
    docs/codex.md:26:Local acceptance on 2026-11-24: the registered Codex sandbox server completed account, balance, and short-range transaction tool calls and returned a pass/fail-only result. The private run log contained all three tool events and no sandbox credential values. This verifies Codex with mock sandbox data; it does not establish production-key permissions or complete transaction history.
    docs/configuration.md:7:## Try the connector with Investec's sandbox
    docs/configuration.md:9:Sandbox mode points the same three read-only MCP tools at Investec's mock-data API. It is stateless, so repeated calls return mock data and balances do not change after sandbox transfers. The connector still exposes only account listing, balances, and transaction history.
    docs/configuration.md:11:Set these environment variables in the MCP process environment using the sandbox credentials supplied by Investec:
    docs/configuration.md:14:INVESTEC_API_ENVIRONMENT=sandbox
    docs/configuration.md:15:INVESTEC_CLIENT_ID=<sandbox client ID>
    docs/configuration.md:16:INVESTEC_CLIENT_SECRET=<sandbox client secret>
    docs/configuration.md:17:INVESTEC_API_KEY=<sandbox API key>
    docs/configuration.md:21:Keep the credentials in a private environment or OS secret store. Do not paste them into the client configuration file, source tree, or logs. The sandbox also offers transfer, beneficiary payment, and document scopes. This connector accepts only its three read scopes and does not expose those write or document operations.
    docs/configuration.md:31:Optional settings are `INVESTEC_API_ENVIRONMENT` (`production` by default or `sandbox`), `INVESTEC_ALLOWED_ACCOUNT_IDS` (comma-separated additional restrictions), `INVESTEC_HTTP_TIMEOUT_SECONDS` (1–60, default 15), `INVESTEC_MAX_TRANSACTION_DAYS` (1–90, default 90), `INVESTEC_MAX_TRANSACTION_ITEMS` (1–1000, default 200), and `INVESTEC_MAX_RESPONSE_BYTES` (1024–1048576, default 65536). The environment determines the fixed Investec origin. Arbitrary base and token URLs are rejected.
    docs/investec-api-contract.md:3:Issue #3 research, reviewed 2026-11-24. This covers South African Private Banking Direct API access for individuals and private businesses. The primary local reference is [Private Bank OpenAPI 1.0.1](sa-pb-account-information.yaml). Its schemas and examples are documentation. A read-only MCP smoke test using the document's published mock sandbox environment passed for account discovery, one balance, and a short transaction window; no production credentials were used or response payloads recorded.
    docs/investec-api-contract.md:9:In Investec Online, the main account holder can create a key under **Manage → Bank integrations → Direct API → Connection** and select the accounts and permissions separately. The OpenAPI operations declare `accounts` for account discovery, `balances` for balance reads, and `transactions` for transaction reads, for both production and sandbox security requirements. The published token example returns `accounts` only; it does not demonstrate that this grant covers all three endpoints. Request only those three declared read scopes and restrict the key to approved accounts. The precise labels shown in the personal key creation UI and live enforcement still require confirmation. [Private Bank OpenAPI operations](sa-pb-account-information.yaml) · [Investec individual access setup](https://developer.investec.com/individuals)
    docs/investec-api-contract.md:25:The OpenAPI transaction operation filters by `postingDate` and accepts `fromDate` and `toDate` query strings. If omitted, it documents defaults of today minus 180 days and today, respectively. This connector requires both dates and limits the window to 90 calendar days by default, so it never relies on those broader upstream defaults. The OpenAPI file does not specify a maximum lookback or span, boundary inclusivity, timezone, or future-date handling; these still need sandbox and production verification. Posting date is when the transaction affects the account balance, while transaction date is when the underlying activity occurred. [Private Bank OpenAPI transaction operation](sa-pb-account-information.yaml) · [Investec transaction quickstart](https://investec.gitbook.io/programmable-banking-community-wiki/get-started/api-quick-start-guide/how-to-get-your-transaction-history)
    docs/investec-api-contract.md:33:## Sandbox and open issues
    docs/investec-api-contract.md:35:Investec offers a mock-data sandbox at `https://openapisandbox.investec.com`. Its portal points users to the sandbox credential guide, and the local OpenAPI file includes published mock credentials. The opt-in `SandboxSmokeTests` test passed MCP initialize, discovery, account listing, balance, and transaction calls using only the three read scopes and endpoints. It did not validate transaction date boundaries, paging, or bank-side account restrictions. Production key-level restrictions require separate confirmation with a personal connection restricted to approved accounts and read permissions. [Investec sandbox guide](https://developer.investec.com/individuals)
    docs/docker.md:55:INVESTEC_DOCKER_TEST_IMAGE=investec-mcp:protocol-test INVESTEC_DOCKER_PRODUCTION_IMAGE=investec-mcp:local dotnet test -c Release --filter FullyQualifiedName~DockerProtocolTests
    docs/release-notes-v0.1.0.md:10:- Codex Docker-backed setup, observed three-tool read acceptance, and a read-only mock sandbox smoke run covering the three read paths.
    docs/release-notes-v0.1.0.md:17:- Codex acceptance used the published mock sandbox. Native and Docker synthetic protocol tests passed separately. Local account restrictions were observed in a separate Codex run; bank-side account restriction is unverified.
    docs/release-notes-v0.1.0.md:18:- Claude Desktop and VS Code/Copilot acceptance, hosted CI, full sandbox date/paging verification, live API acceptance, and production permission verification are post-V1 checks. No GitHub repository or production key is currently configured for those checks.
    docs/native-clients.md:7:dotnet test -c Release
    docs/native-clients.md:91:Then use the production server with restricted Investec sandbox credentials. In each desktop client, repeat discovery and all three read calls against one authorized sandbox account and a short date range. Record pass/fail only; do not save responses or screenshots with banking data. Production account acceptance requires a separately restricted production key.
    docs/implementation-plan.md:9:- **V1 acceptance:** Codex registration and all three mock sandbox read calls passed. A separate Codex run confirmed local account restriction and safe failure. Native and Docker synthetic protocol tests passed. Claude Desktop, Copilot, production-key comparison, and hosted CI are post-V1 work.
    docs/implementation-plan.md:16:| API contract | #03, active now | The local `sa-pb-account-information.yaml` OpenAPI document declares the three read scopes and omitted-date defaults, but no transaction paging request parameter. A mock sandbox smoke test passed account, balance, and transaction reads. Verify date limits, paging, errors, and production key permissions separately. |
    docs/implementation-plan.md:20:| Codex acceptance | #27; V1 release requirement | Docker-backed Codex registration, exact discovery, all three mock sandbox read calls, local account restriction, and safe failure passed. Native and Docker synthetic protocol checks passed separately. Evidence records pass/fail without banking data. |
    docs/implementation-plan.md:23:| Operational documentation | #25; complete for V1 | README and setup docs cover native and Docker launch, sandbox exploration, troubleshooting, environments, credential rotation, hosted-model financial-data disclosure, and observed Codex acceptance. |
    docs/implementation-plan.md:24:| Release | #26; only after all V1 dependencies pass | Review all revised V1 acceptance criteria, record unresolved release blockers and known limitations, verify local checks, Codex, container, and sandbox results, and tag `v0.1.0` only after the release gate passes. |
    docs/implementation-plan.md:35:- Use sandbox credentials only against `https://openapisandbox.investec.com`. Request only `accounts balances transactions` and call only the three read tools. Never exercise sandbox write scopes or endpoints.
    docs/implementation-plan.md:37:- Treat sandbox observations as sandbox evidence. Production key permissions and behavior remain unconfirmed until separately verified.
    docs/sa-pb-account-information.yaml:5:  - url: https://openapisandbox.investec.com
    docs/sa-pb-account-information.yaml:6:    description: Sandbox environment
    docs/sa-pb-account-information.yaml:36:    - An **Investec Private Individual** or **Private Business** account or optionally use the Sandbox
    docs/sa-pb-account-information.yaml:37:    - You have enrolled for Investec Developer on Investec Online (not required if using Sandbox)
    docs/sa-pb-account-information.yaml:38:    - You have your client_id and client_secret from Investec Online and have created an x-api-key (see [Sandbox](#Sandbox) section for sandbox keys)
    docs/sa-pb-account-information.yaml:39:    - x-api-key scopes include at least “accounts” (not required for Sandbox)
    docs/sa-pb-account-information.yaml:45:    - **Sandbox**: https://openapisandbox.investec.com [you don't have an Investec account]
    docs/sa-pb-account-information.yaml:158:        "self": "https://openapisandbox.investec.com/za/pb/v1/accounts"
    docs/sa-pb-account-information.yaml:236:     # Sandbox
    docs/sa-pb-account-information.yaml:239:    <summary><strong>Sandbox access</strong></summary>
    docs/sa-pb-account-information.yaml:241:     **Base API URL**: https://openapisandbox.investec.com
    docs/sa-pb-account-information.yaml:242:    - To authenticate in the Sandbox environment, you are provided with a **client_id**, **client_secret**, and **x-api-key**.
    docs/sa-pb-account-information.yaml:246:    - The Sandbox will return mock data, and all actions can be run multiple times. Keep in mind that the sandbox is stateless and therefore, for example, balances will no be updated when transfers are made in the Sandbox.
    docs/sa-pb-account-information.yaml:247:    - The sandbox has the following scopes:
    docs/sa-pb-account-information.yaml:254:    - Follow the [Quickstart](#Quickstart(cURL)) instructions to get going using the Sandbox
    docs/sa-pb-account-information.yaml:256:     **Sandbox credentials**
    docs/sa-pb-account-information.yaml:291:    - **Enhancement**: Added a sandbox environment
    docs/sa-pb-account-information.yaml:348:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:354:            'https://openapisandbox.investec.com/za/pb/v1/accounts'  --header
    docs/sa-pb-account-information.yaml:360:            Host: openapisandbox.investec.com
    docs/sa-pb-account-information.yaml:405:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:411:            'https://openapisandbox.investec.com/za/pb/v1/accounts/{accountId}/\
    docs/sa-pb-account-information.yaml:417:             Host: openapisandbox.investec.com
    docs/sa-pb-account-information.yaml:478:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:599:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:659:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:769:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:833:                  theirReference: Payment from Sandbox
    docs/sa-pb-account-information.yaml:891:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:898:            'https://openapisandbox.investec.com/za/pb/v1/accounts/beneficiarie\
    docs/sa-pb-account-information.yaml:904:            Host: openapisandbox.investec.com
    docs/sa-pb-account-information.yaml:955:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:996:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:1038:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:1094:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:1182:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:1248:        - OAuth2Sandbox:
    docs/sa-pb-account-information.yaml:1314:        - OAuth2Sandbox:
    ✓ • 0ms

## Assistant

That direction makes sense. Production banking validation should not be the project’s main milestone. The next release should focus on being a safe, sandbox-first OSS project.

The good news: sandbox support already works. [SandboxSmokeTests.cs](/home/stallion/projects/investec-mcp-dotnet/tests/InvestecMcp.Tests/SandboxSmokeTests.cs:7) exercises MCP initialization, discovery, accounts, balance, and transactions against Investec’s sandbox.

The important remaining work is:

1. Make it legally open source

   - Add a `LICENSE`—without one, others cannot safely reuse, modify, or redistribute the code.
   - Add `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, and a vulnerability-reporting `SECURITY.md`.
   - Add issue and pull-request templates.

2. Make sandbox testing obvious and reliable

   - Add `.env.sandbox.example` with placeholders.
   - Add a single command such as `./scripts/test-sandbox.sh`.
   - Validate the environment file and produce actionable errors.
   - Change the current smoke test behavior: it silently returns successfully when `INVESTEC_SANDBOX_SMOKE_ENV_FILE` is absent, which can look like a passing sandbox test even though nothing ran.
   - Keep sandbox smoke tests opt-in because they depend on an external service and should not make normal PR CI flaky.

   The intended contributor flow should be approximately:

   ```sh
   cp .env.sandbox.example .env.sandbox
   # Add Investec's published sandbox credentials
   ./scripts/test-sandbox.sh
   ```

3. Make sandbox the onboarding path

   - Rewrite the README around “Try it with mock banking data” before discussing production.
   - Require an explicit `INVESTEC_API_ENVIRONMENT`; currently omitting it silently selects production.
   - Provide copy-paste configurations for Codex, Claude Desktop, and VS Code.
   - Explain where the published sandbox credentials come from without hardcoding them into application code.

4. Reduce installation friction

   - Publish versioned Docker images to GHCR.
   - Let users run `ghcr.io/.../investec-mcp:v0.1.0` instead of cloning and building.
   - Publish a proper GitHub release containing release notes and checksums.

5. Make contribution boundaries clear

   - Document the architecture and how to add tools.
   - State the security invariants: read-only banking gateway, fixed origins, explicit tool registration, synthetic fixtures, and no financial data in issues or tests.
   - Create GitHub issues for roadmap items and label approachable work as `good first issue`.

I would treat production credentials as an optional maintainer compatibility check. The public project’s primary supported journey should be:

`clone or pull image → configure sandbox → discover three tools → call all three → start contributing`.

The first concrete milestone should be an “OSS and sandbox onboarding” release containing the license, contribution files, environment template, sandbox test command, README rewrite, and GHCR publishing.

## User

I want a plugin like behaviour where the user installs the plugin, authenticates using the investec sandbox credentials and they would be able to interact with their bank essentially. But for production it ought to work the same way they enter the credentials and the auth flow is followed etc.

## Assistant

Yes—what you’re describing is a local, installable MCP product with a configuration/authentication step, not merely a repository people clone and run. I’m checking the current MCP distribution conventions and Investec authentication contract so I can separate the simple local-plugin design from the much larger hosted-connector design.

## Activity

    Searched the web for site:modelcontextprotocol.io registry publish MCP server package installation official, site:developer.investec.com individual API authentication client credentials sandbox official, site:docs.anthropic.com desktop extensions MCP install official DXT

## Activity

    Searched the web for site:modelcontextprotocol.io/registry adding servers official registry package types Docker NuGet, site:github.com/modelcontextprotocol/registry server.json package docker official

## Activity

    Searched the web for site:github.com/modelcontextprotocol/registry server.json environmentVariables secrets inputWithVariables package env variables

## Assistant

Yes—that is the right product model: a locally installed MCP server that behaves like a plugin.

```text
MCP client
   │ stdio
   ▼
Installed Investec MCP
   │ obtains and refreshes bearer token
   ▼
Investec Sandbox or Production API
```

The user should never manage bearer tokens. Installation should prompt for:

- Environment: `sandbox` or `production`
- Client ID
- Client secret
- API key
- Optional account allowlist

The server then performs Investec’s OAuth 2.0 client-credentials exchange, caches the short-lived bearer token, and refreshes it automatically. Investec confirms that both sandbox and individual Direct API access use a client ID, client secret, and API key to obtain the bearer token. [Investec authentication documentation](https://developer.investec.com/individuals)

Sandbox and production should use the same flow; only the fixed endpoints and credentials differ:

| Setting | Sandbox | Production |
|---|---|---|
| Origin | `openapisandbox.investec.com` | `openapi.investec.com` |
| Credentials | Published sandbox credentials | User’s Direct API credentials |
| Data | Mock banking data | User’s selected accounts |
| Tools | Same three read tools | Same three read tools |

For distribution, I recommend:

1. Publish the versioned image to GHCR.
2. Add a `server.json` manifest.
3. Publish it to the official MCP Registry.
4. Declare the three credential fields as required secrets and environment as a sandbox/production choice.
5. Let compatible MCP clients prompt for and securely store those values.

The official registry supports stdio OCI packages and secret environment-variable declarations, which maps neatly to this project. [MCP package format](https://github.com/modelcontextprotocol/registry/blob/main/docs/modelcontextprotocol-io/package-types.mdx), [configuration inputs](https://github.com/modelcontextprotocol/registry/blob/main/docs/modelcontextprotocol-io/quickstart.mdx)

I would also change the current configuration:

- Require an explicit environment instead of silently defaulting to production.
- Stop asking users to enter scopes; hard-code the approved read scopes internally.
- Add a `test_connection`/`doctor` command that authenticates, lists tools, and verifies account discovery without exposing data.
- Provide `.env.sandbox.example` as a fallback for clients without registry-driven installation.
- Keep credentials local to the user’s machine.

A hosted remote connector would be a different project. Investec’s ordinary individual integration is two-legged client-credentials OAuth, not a browser “Sign in with Investec” flow. A hosted service acting for many customers would likely require Investec’s approved third-party/three-legged OAuth arrangement, plus encrypted credential storage, multi-tenancy, and significantly greater compliance work. [Investec OAuth options](https://developer.investec.com/api-reference/SA%20Card%20Code)

So the best next milestone is:

> Install from the MCP Registry → choose Sandbox → enter credentials → connection test passes → three banking tools become available.

Production then works identically by selecting Production and entering a restricted read-only Direct API key.
