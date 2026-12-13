using System.Diagnostics;
using Back.API.Configurations;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.Logging;
using Back.API.Middleware;

namespace Back.API.IntegrationTests;

public class TelemetryPrivacyTests
{
    [Theory]
    [InlineData(false, 204)]
    [InlineData(true, 500)]
    public async Task Log_Usa_Template_Da_Rota_E_Status_De_Falha(bool fail, int expectedStatus)
    {
        var provider = new CapturingProvider();
        using var factory = LoggerFactory.Create(b => b.AddProvider(provider));
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/api/Aluno/pessoa@example.com";
        context.Request.QueryString = new QueryString("?token=segredo");
        context.SetEndpoint(new RouteEndpoint(_ => Task.CompletedTask,
            RoutePatternFactory.Parse("/api/Aluno/{id}"), 0, EndpointMetadataCollection.Empty, "aluno"));
        var middleware = new OperationalTelemetryMiddleware(_ =>
        {
            if (fail) throw new InvalidOperationException("falha controlada");
            context.Response.StatusCode = 204;
            return Task.CompletedTask;
        }, new OperationalRequestLogger(factory));
        if (fail) await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));
        else await middleware.InvokeAsync(context);
        provider.Message.Should().Contain("/api/Aluno/{id}").And.Contain($"returned {expectedStatus}")
            .And.NotContain("pessoa@example.com").And.NotContain("segredo");
    }

    private sealed class CapturingProvider : ILoggerProvider, ILogger
    {
        public string Message { get; private set; } = "";
        public ILogger CreateLogger(string categoryName) => this;
        public bool IsEnabled(LogLevel logLevel) => true;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error,
            Func<TState, Exception?, string> formatter) => Message = formatter(state, error);
        public void Dispose() { }
    }

    [Fact]
    public void Traces_Nao_Exportam_URL_Token_Email_Ou_Parametros()
    {
        using var activity = new Activity("GET /api/aluno/pessoa@example.com").Start();
        activity.SetTag("http.request.method", "GET");
        activity.SetTag("http.route", "/api/aluno/{id}");
        activity.SetTag("http.response.status_code", 200);
        activity.SetTag("url.full", "https://example.invalid/?access_token=fixture");
        activity.SetTag("enduser.id", "pessoa@example.com");
        activity.SetTag("http.request.header.authorization", "Bearer fixture");
        new SafeHttpTraceProcessor().OnEnd(activity);
        activity.DisplayName.Should().Be("GET /api/aluno/{id}");
        activity.TagObjects.Select(t => t.Key).Should().BeEquivalentTo(
            "http.request.method", "http.route", "http.response.status_code");
    }

    [Fact]
    public void Rota_Desconhecida_Nao_Exibe_O_Caminho_Recebido()
    {
        using var activity = new Activity("/entrada-nao-confiavel").Start();
        new SafeHttpTraceProcessor().OnEnd(activity);
        activity.DisplayName.Should().Be("HTTP request");
    }

    [Theory]
    [InlineData("arquivo-local")]
    [InlineData("file:///segredo")]
    public void Endpoint_Invalido_Eh_Recusado(string endpoint)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] = endpoint;
        var action = () => builder.AddOperationalTelemetry();
        action.Should().Throw<InvalidOperationException>();
    }
}
