using FluentResults.HttpMapping.Execution;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace WebApi.Tests.Unit;

/// <summary>
/// Executes HTTP results with the real presentation layer services.
/// </summary>
internal static class HttpResults
{
    private static readonly ServiceProvider _services = new ServiceCollection()
        .AddLogging()
        .AddWebApi()
        .BuildServiceProvider();

    public static IHttpResultMapper Mapper => _services.GetRequiredService<IHttpResultMapper>();

    public static DefaultHttpContext CreateContext() =>
        new()
        {
            RequestServices = _services,
            Response = { Body = new MemoryStream() }
        };

    public static async Task<(HttpResponse Response, JsonElement Body)> ExecuteAsync(IResult result)
    {
        var context = CreateContext();
        await result.ExecuteAsync(context);

        return (context.Response, ReadBody(context));
    }

    public static JsonElement ReadBody(HttpContext context)
    {
        context.Response.Body.Position = 0;

        return JsonDocument.Parse(context.Response.Body).RootElement;
    }
}
