using System.Net;
using System.Text;
using InvestecMcp.Security;
using Microsoft.Extensions.Configuration;

namespace InvestecMcp.Tests;

public sealed class ConnectionDiagnosticsTests
{
    [Fact]
    public async Task RunAsync_ReportsMissingConfigurationWithoutCreatingHttpHandlers()
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var handlerCreated = false;

        var result = await ConnectionDiagnostics.RunAsync(
            configuration: Configuration([]),
            handlerFactory: () =>
            {
                handlerCreated = true;
                return new FakeHandler(_ => Task.FromResult(Json(HttpStatusCode.OK, "{}")));
            },
            output: output,
            error: error);

        Assert.Equal(1, result);
        Assert.False(handlerCreated);
        Assert.Empty(output.ToString());
        Assert.Contains("INVESTEC_CLIENT_ID", error.ToString());
    }

    [Fact]
    public async Task RunAsync_RejectsUnknownEnvironmentWithoutLeakingConfiguredValues()
    {
        var settings = ValidSettings();
        settings["INVESTEC_API_ENVIRONMENT"] = "evil-origin-secret-sentinel";
        var output = new StringWriter();
        var error = new StringWriter();
        var handlerCreated = false;

        var result = await ConnectionDiagnostics.RunAsync(
            configuration: Configuration(settings),
            handlerFactory: () =>
            {
                handlerCreated = true;
                return new FakeHandler(_ => Task.FromResult(Json(HttpStatusCode.OK, "{}")));
            },
            output: output,
            error: error);

        Assert.Equal(1, result);
        Assert.False(handlerCreated);
        Assert.Contains("INVESTEC_API_ENVIRONMENT", error.ToString());
        Assert.DoesNotContain("evil-origin-secret-sentinel", error.ToString());
    }

    [Fact]
    public async Task RunAsync_ReportsSanitizedConfigurationAuthenticationAndAccountSteps()
    {
        var requests = new List<(HttpMethod Method, string Uri, string? Body)>();
        var output = new StringWriter();
        var error = new StringWriter();
        var settings = ValidSettings();

        var result = await ConnectionDiagnostics.RunAsync(
            configuration: Configuration(settings),
            handlerFactory: () => new FakeHandler(async request =>
            {
                var body = request.Content is null ? null : await request.Content.ReadAsStringAsync();
                requests.Add((request.Method, request.RequestUri!.AbsoluteUri, body));
                return request.RequestUri.AbsolutePath.EndsWith("/token", StringComparison.Ordinal)
                    ? Json(HttpStatusCode.OK, """{"access_token":"synthetic-token","token_type":"Bearer","expires_in":1800}""")
                    : Json(HttpStatusCode.OK, """{"data":{"accounts":[{"accountId":"synthetic-account","referenceName":"Test account"}]},"meta":{"totalPages":1}}""");
            }),
            output: output,
            error: error);

        Assert.Equal(0, result);
        Assert.Equal(2, requests.Count);
        Assert.Equal(HttpMethod.Post, requests[0].Method);
        Assert.Contains("scope=accounts+balances+transactions", requests[0].Body);
        Assert.Equal(HttpMethod.Get, requests[1].Method);
        Assert.Contains("/za/pb/v1/accounts", requests[1].Uri);
        Assert.Contains("Read-only tools: valid (3 expected tools)", output.ToString());
        Assert.Contains("Authentication: successful", output.ToString());
        Assert.Contains("Account discovery: successful (1 authorized accounts)", output.ToString());
        Assert.Contains("Connection check: passed", output.ToString());
        Assert.Empty(error.ToString());
        Assert.DoesNotContain(settings["INVESTEC_CLIENT_SECRET"]!, output.ToString());
        Assert.DoesNotContain("synthetic-token", output.ToString());
        Assert.DoesNotContain("synthetic-account", output.ToString());
    }

    [Fact]
    public async Task RunAsync_ReportsSanitizedAuthenticationFailureWithoutUpstreamBody()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var result = await ConnectionDiagnostics.RunAsync(
            configuration: Configuration(ValidSettings()),
            handlerFactory: () => new FakeHandler(_ => Task.FromResult(
                Json(HttpStatusCode.Unauthorized, "private-upstream-error-sentinel"))),
            output: output,
            error: error);

        Assert.Equal(1, result);
        Assert.Contains("Connection check: failed (authentication_failed)", error.ToString());
        Assert.DoesNotContain("private-upstream-error-sentinel", error.ToString());
    }

    [Fact]
    public async Task RunAsync_MapsUnexpectedHandlerFailureToStableSanitizedCode()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var result = await ConnectionDiagnostics.RunAsync(
            configuration: Configuration(ValidSettings()),
            handlerFactory: () => new FakeHandler(_ => throw new InvalidOperationException("private-sentinel")),
            output: output,
            error: error);

        Assert.Equal(1, result);
        Assert.Contains("Connection check: failed (unexpected_error)", error.ToString());
        Assert.DoesNotContain("private-sentinel", error.ToString());
    }

    [Fact]
    public async Task RunAsync_ReportsTimeoutWithoutSurfacingHandlerDetails()
    {
        var settings = ValidSettings();
        settings["INVESTEC_HTTP_TIMEOUT_SECONDS"] = "1";
        var output = new StringWriter();
        var error = new StringWriter();

        var result = await ConnectionDiagnostics.RunAsync(
            configuration: Configuration(settings),
            handlerFactory: static () => new TimeoutHandler(),
            output: output,
            error: error);

        Assert.Equal(1, result);
        Assert.Contains("Connection check: failed (timeout)", error.ToString());
        Assert.DoesNotContain("private-secret-sentinel", error.ToString());
    }

    private static Dictionary<string, string?> ValidSettings() => new()
    {
        ["INVESTEC_CLIENT_ID"] = "synthetic-client",
        ["INVESTEC_CLIENT_SECRET"] = "private-secret-sentinel",
        ["INVESTEC_API_KEY"] = "private-key-sentinel",
        ["INVESTEC_API_ENVIRONMENT"] = "sandbox"
    };

    private static IConfiguration Configuration(Dictionary<string, string?> settings) =>
        new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

    private static HttpResponseMessage Json(HttpStatusCode statusCode, string content) => new(statusCode)
    {
        Content = new StringContent(content, Encoding.UTF8, "application/json")
    };

    private sealed class FakeHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) => respond(request);
    }

    private sealed class TimeoutHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            throw new InvalidOperationException("private-timeout-sentinel");
        }
    }
}
