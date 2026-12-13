using System.Diagnostics;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Back.API.Configurations;

public static class ObservabilityConfig
{
    public static void AddOperationalTelemetry(this WebApplicationBuilder builder)
    {
        var endpoint = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
        if (!string.IsNullOrWhiteSpace(endpoint) &&
            (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https")))
            throw new InvalidOperationException("Endpoint OTLP inválido.");

        var headers = builder.Configuration["OTEL_EXPORTER_OTLP_HEADERS"];
        var resource = ResourceBuilder.CreateDefault().AddService("horamais-backend",
            serviceVersion: Environment.GetEnvironmentVariable("APP_VERSION") ?? "dev");

        void ConfigureExporter(OtlpExporterOptions options, string signal)
        {
            options.Endpoint = new Uri(endpoint!.TrimEnd('/') + "/v1/" + signal);
            options.Protocol = OtlpExportProtocol.HttpProtobuf;
            options.Headers = headers;
        }

        // Uma factory isolada impede o Serilog de encaminhar logs gerais,
        // inclusive URLs/query strings, diretamente ao provider OTLP.
        builder.Services.AddSingleton(_ => new OperationalRequestLogger(
            LoggerFactory.Create(logging =>
            {
                logging.ClearProviders();
                if (!string.IsNullOrWhiteSpace(endpoint))
                    logging.SetMinimumLevel(LogLevel.Information).AddConsole()
                        .AddOpenTelemetry(options =>
                        {
                            options.IncludeFormattedMessage = true;
                            options.SetResourceBuilder(resource)
                                .AddOtlpExporter(o => ConfigureExporter(o, "logs"));
                        });
            })));

        if (string.IsNullOrWhiteSpace(endpoint)) return;

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService("horamais-backend",
                serviceVersion: Environment.GetEnvironmentVariable("APP_VERSION") ?? "dev"))
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddProcessor(new SafeHttpTraceProcessor())
                .AddOtlpExporter(o => ConfigureExporter(o, "traces")))
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddMeter("System.Runtime")
                .AddOtlpExporter((o, reader) =>
                {
                    ConfigureExporter(o, "metrics");
                    reader.PeriodicExportingMetricReaderOptions.ExportIntervalMilliseconds = 10000;
                }));

    }
}

public sealed class OperationalRequestLogger(ILoggerFactory factory) : IDisposable
{
    public ILogger Logger { get; } = factory.CreateLogger("Back.API.Observability");
    public void Dispose() => factory.Dispose();
}

/// <summary>Exporta somente metadados técnicos; nunca URL, query, identidade ou corpo.</summary>
public sealed class SafeHttpTraceProcessor : BaseProcessor<Activity>
{
    private static readonly HashSet<string> AllowedTags = new(StringComparer.Ordinal)
    {
        "http.request.method", "http.request.method_original", "http.response.status_code",
        "http.route", "network.protocol.version", "error.type"
    };

    public override void OnEnd(Activity activity)
    {
        foreach (var tag in activity.TagObjects.Where(tag => !AllowedTags.Contains(tag.Key)).ToArray())
            activity.SetTag(tag.Key, null);
        activity.DisplayName = activity.GetTagItem("http.route") is string route
            ? $"{activity.GetTagItem("http.request.method")} {route}"
            : "HTTP request";
    }
}
