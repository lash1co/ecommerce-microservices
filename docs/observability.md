# Distributed Observability

Every ASP.NET Core host uses `Ecommerce.BuildingBlocks.Observability` to emit OpenTelemetry traces, metrics and structured logs. The shared configuration instruments:

- Incoming ASP.NET Core requests, excluding health-check noise.
- Outgoing `HttpClient` calls across the Gateway and services.
- RabbitMQ publish and consume operations with W3C trace-context propagation.
- ASP.NET Core, HTTP client and .NET runtime metrics.
- Application logs with scopes and formatted messages.

Telemetry is enabled when `OTEL_EXPORTER_OTLP_ENDPOINT` is configured. Without that setting, local processes still start normally and the SDK does not attempt an export.

## Local dashboard

Docker Compose starts the standalone Aspire Dashboard and configures every API to export OTLP over gRPC.

```powershell
docker compose up --build --detach --wait
```

Open `http://localhost:18888`. Local Docker uses anonymous access; do not reuse that setting in a shared or production environment because telemetry can contain operationally sensitive data.

Generate a purchase or run the real-stack Playwright flows to see a trace cross the API Gateway, HTTP services, Outbox workers, RabbitMQ and consumers. The dashboard also exposes live metrics and correlated logs for each service.

Repeated consumer failures are bounded by the retry/DLQ policy described in `docs/resilience.md`, preventing poison messages from exhausting the dashboard telemetry limits.

## Configuration

The standard OpenTelemetry environment variables remain available:

- `OTEL_EXPORTER_OTLP_ENDPOINT`: collector endpoint; omitted means no exporter.
- `OTEL_EXPORTER_OTLP_PROTOCOL`: `grpc` in Compose.
- `OTEL_METRIC_EXPORT_INTERVAL`: metric export interval in milliseconds.

Service names come from the host assembly, such as `Ecommerce.Ordering.Api`, and every resource includes `deployment.environment.name`.
