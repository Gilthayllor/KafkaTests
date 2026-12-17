using System.Reflection;
using Microsoft.AspNetCore.Routing;

namespace KafkaTests.OrderApi.Common.Extensions;

public static class WebHostExtensions
{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        var endpointTypes = typeof(WebHostExtensions).Assembly
        .GetTypes()
        .Where(t => t.IsClass
            && t.IsSealed
            && t.Name.EndsWith("Endpoint", StringComparison.Ordinal))
        .ToList();

        foreach (var type in endpointTypes)
        {
            var methodInfo = type.GetMethod("Map", BindingFlags.Public | BindingFlags.Static);

            methodInfo?.Invoke(null, [app]);
        }
    }
}
