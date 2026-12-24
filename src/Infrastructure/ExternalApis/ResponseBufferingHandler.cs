namespace Infrastructure.ExternalApis;

/// <summary>
/// Reads the whole response body before returning to the resilience pipeline.
/// </summary>
/// <remarks>
/// The pipeline stops measuring time when the inner handler returns, which normally happens as soon as
/// the headers arrive. Without this handler, an API that stops in the middle of the body would hold the
/// request indefinitely, because <see cref="HttpClient.Timeout"/> is disabled.
/// </remarks>
internal sealed class ResponseBufferingHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        try
        {
            await response.Content.LoadIntoBufferAsync(cancellationToken);

            return response;
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }
}
