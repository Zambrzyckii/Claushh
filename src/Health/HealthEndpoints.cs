// The health check of the API (docs/ARCHITECTURE.md, "Backend" → "Endpoints"); anonymous and mapped outside the /api group.
namespace Claushh.Api.Health;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();
        return app;
    }
}
