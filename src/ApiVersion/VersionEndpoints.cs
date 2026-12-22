// The version of the API (docs/ARCHITECTURE.md, "Backend" → "Endpoints"); authorized, mapped in the /api group.
using System.Reflection;

namespace Claushh.Api.ApiVersion;

public static class VersionEndpoints
{
    // The assembly's informational version, which Claushh.Api.csproj defaults to "dev"; set by -p:InformationalVersion=.
    private static readonly string Current =
        typeof(VersionEndpoints).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
        ?? "dev";

    public static IEndpointRouteBuilder MapVersionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/version", () => Results.Ok(new { version = Current }));
        return app;
    }
}
