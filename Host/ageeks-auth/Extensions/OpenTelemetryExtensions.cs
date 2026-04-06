using System.Reflection;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace auth.Extensions;

public static class OpenTelemetryExtensions
{
    public static IServiceCollection AddOpenTelemetryConfiguration(this IServiceCollection services, Assembly assembly, IConfiguration configuration)
    {
        services.AddOpenTelemetry()
            //.ConfigureResource(resource => resource.AddService("Oaken"))
            .WithMetrics(b => b
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            //.AddNpgsqlInstrumentation()
            //.AddOtlpExporter(otlpOptions =>
            //{
            //    otlpOptions.Endpoint = new Uri(Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT")!);
            //    otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
            //})
            )
            .WithTracing(tracing =>
            {
                tracing.AddSource("OakenAuth")
                .AddAspNetCoreInstrumentation(tracing =>
                        // Exclude health check requests from tracing
                        tracing.Filter = context =>
                            !context.Request.Path.StartsWithSegments("/health/live"))
                .AddHttpClientInstrumentation()
                .AddEntityFrameworkCoreInstrumentation()
                .AddRedisInstrumentation();
                //.AddSource(MassTransit.Logging.DiagnosticHeaders.DefaultListenerName)
                //.AddOtlpExporter(otlpOptions =>
                //{
                //    otlpOptions.Endpoint = new Uri(Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT")!);
                //    otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
                //});
            });
        return services;
    }
}