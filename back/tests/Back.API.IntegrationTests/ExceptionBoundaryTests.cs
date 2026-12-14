using System.Net;
using System.Net.Sockets;
using Back.API.Middleware;
using Back.Application.Exceptions;
using Back.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace Back.API.IntegrationTests;

public class ExceptionBoundaryTests
{
    [Theory]
    [InlineData("cancelled")]
    [InlineData("out-of-memory")]
    [InlineData("response-started")]
    [InlineData("client-aborted")]
    public async Task Middleware_Propaga_Cancelamento_Falha_Fatal_Ou_Resposta_Iniciada(string scenario)
    {
        var context = new DefaultHttpContext();
        if (scenario is "cancelled" or "client-aborted") context.RequestAborted = new CancellationToken(true);
        Exception error = scenario switch
        {
            "cancelled" => new OperationCanceledException(),
            "out-of-memory" => new OutOfMemoryException("falha simulada"),
            _ => new IOException("conexão interrompida")
        };
        if (scenario == "response-started")
            context.Features.Set<IHttpResponseFeature>(new StartedResponseFeature());
        var middleware = new ExceptionHandlingMiddleware(_ => Task.FromException(error),
            NullLogger<ExceptionHandlingMiddleware>.Instance);
        var observed = await Record.ExceptionAsync(() => middleware.InvokeAsync(context));
        Assert.Same(error, observed);
    }

    [Theory]
    [InlineData("unexpected", 500)]
    [InlineData("smtp", 502)]
    [InlineData("unrelated-cancel", 500)]
    public async Task Middleware_Preserva_Resposta_Sanitizada_Para_Erro_Interno_E_SMTP(string scenario, int status)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        Exception error = scenario switch
        {
            "smtp" => new EmailDeliveryException(new IOException("detalhe-privado")),
            "unrelated-cancel" => new OperationCanceledException("detalhe-privado"),
            _ => new Exception("detalhe-privado")
        };
        var middleware = new ExceptionHandlingMiddleware(_ => Task.FromException(error),
            NullLogger<ExceptionHandlingMiddleware>.Instance);
        await middleware.InvokeAsync(context);
        Assert.Equal(status, context.Response.StatusCode);
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        Assert.DoesNotContain("detalhe-privado", await reader.ReadToEndAsync());
    }

    [Fact]
    public async Task SMTP_Que_Fecha_Conexao_Produz_Falha_De_Transporte_E_Preserva_Causa()
    {
        using var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        var port = ((IPEndPoint)server.LocalEndpoint).Port;
        var peer = Task.Run(async () => { using var connection = await server.AcceptTcpClientAsync(); });
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Email:Remetente"] = "origem@example.invalid", ["Email:Senha"] = "fixture",
            ["Email:Smtp"] = "127.0.0.1", ["Email:Porta"] = port.ToString()
        }).Build();
        var service = new EmailService(config, new TestEnvironment());
        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() => service
            .EnviarEmailAsync("destino@example.invalid", "Fixture", "Fixture").WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.NotNull(error.InnerException);
        await peer.WaitAsync(TimeSpan.FromSeconds(10));
    }

    private sealed class TestEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;
        public string ApplicationName { get; set; } = "Fixture";
        public string ContentRootPath { get; set; } = "/tmp";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private sealed class StartedResponseFeature : IHttpResponseFeature
    {
        public int StatusCode { get; set; } = 200;
        public string? ReasonPhrase { get; set; }
        public IHeaderDictionary Headers { get; set; } = new HeaderDictionary();
        public Stream Body { get; set; } = new MemoryStream();
        public bool HasStarted => true;
        public void OnStarting(Func<object, Task> callback, object state) { }
        public void OnCompleted(Func<object, Task> callback, object state) { }
    }
}
