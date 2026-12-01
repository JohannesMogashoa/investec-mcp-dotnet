using System.Reflection;
using InvestecMcp.Banking;
using InvestecMcp.Security;
using InvestecMcp.Tools;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Server;

namespace InvestecMcp;

internal static class ConnectionDiagnostics
{
    private static readonly string[] ExpectedTools =
    [
        "get_accounts",
        "get_account_balance",
        "get_account_transactions"
    ];

    public static async Task<int> RunAsync(
        CancellationToken cancellationToken = default,
        IConfiguration? configuration = null,
        Func<HttpMessageHandler>? handlerFactory = null,
        TextWriter? output = null,
        TextWriter? error = null,
        TimeProvider? timeProvider = null)
    {
        output ??= Console.Out;
        error ??= Console.Error;
        InvestecOptions options;
        try
        {
            configuration ??= new ConfigurationBuilder()
                .AddEnvironmentVariables()
                .Build();
            options = InvestecOptions.FromConfiguration(configuration);
        }
        catch (InvalidOperationException exception)
        {
            error.WriteLine($"Configuration: failed ({exception.Message})");
            return 1;
        }

        output.WriteLine($"Configuration: valid ({ConfigurationEnvironment(options)})");

        var availableTools = typeof(BankingTools)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Select(method => method.GetCustomAttribute<McpServerToolAttribute>()?.Name)
            .Where(name => name is not null)
            .Order(StringComparer.Ordinal)
            .ToArray();
        if (!availableTools.SequenceEqual(ExpectedTools.Order(StringComparer.Ordinal), StringComparer.Ordinal))
        {
            error.WriteLine("Read-only tools: failed (unexpected tool set)");
            return 1;
        }

        output.WriteLine("Read-only tools: valid (3 expected tools)");

        handlerFactory ??= static () => new SocketsHttpHandler();
        timeProvider ??= TimeProvider.System;
        using var tokenHttp = new HttpClient(handlerFactory(), disposeHandler: true) { Timeout = options.HttpTimeout };
        using var gatewayHttp = new HttpClient(handlerFactory(), disposeHandler: true) { Timeout = options.HttpTimeout };
        var tokens = new InvestecTokenProvider(tokenHttp, options, timeProvider);
        var gateway = new InvestecGateway(gatewayHttp, tokens, options, timeProvider);

        try
        {
            _ = await tokens.GetTokenAsync(cancellationToken);
            output.WriteLine("Authentication: successful");

            var response = await gateway.GetAccountsAsync(cancellationToken);
            var accountCount = response.Data?.Accounts?.Count;
            if (accountCount is null)
            {
                error.WriteLine("Account discovery: failed (invalid response)");
                return 1;
            }

            output.WriteLine($"Account discovery: successful ({accountCount.Value} authorized accounts)");
            output.WriteLine("Connection check: passed");
            return 0;
        }
        catch (InvestecGatewayException exception)
        {
            error.WriteLine($"Connection check: failed ({exception.Code})");
            return 1;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            error.WriteLine("Connection check: failed (timeout)");
            return 1;
        }
        catch (Exception)
        {
            error.WriteLine("Connection check: failed (unexpected_error)");
            return 1;
        }
    }

    private static string ConfigurationEnvironment(InvestecOptions options) =>
        options.ApiBaseUri.Host == "openapisandbox.investec.com" ? "sandbox" : "production";
}
