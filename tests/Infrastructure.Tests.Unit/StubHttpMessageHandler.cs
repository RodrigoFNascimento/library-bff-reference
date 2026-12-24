using Infrastructure.ExternalApis;
using System.Net;
using System.Text;

namespace Infrastructure.Tests.Unit;

/// <summary>
/// Responds with values set by the test and keeps the received requests.
/// </summary>
internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<int, HttpResponseMessage> _createResponse;

    public StubHttpMessageHandler(Func<int, HttpResponseMessage> createResponse) =>
        _createResponse = createResponse;

    public List<RecordedRequest> Requests { get; } = [];

    public static HttpResponseMessage Json(HttpStatusCode statusCode, string content) =>
        new(statusCode) { Content = new StringContent(content, Encoding.UTF8, "application/json") };

    public static (HttpClient Client, StubHttpMessageHandler Handler) CreateClient(
        HttpStatusCode statusCode,
        string content = "")
    {
        var handler = new StubHttpMessageHandler(_ => Json(statusCode, content));

        return (new HttpClient(handler) { BaseAddress = new Uri("https://api.example/base/") }, handler);
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var body = request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken);

        Requests.Add(new RecordedRequest(
            request.Method,
            request.RequestUri!.AbsoluteUri,
            request.Headers.Authorization?.Parameter,
            request.Headers.TryGetValues("Idempotency-Key", out var keys) ? Assert.Single(keys) : null,
            body,
            request.IsHealthCheck()));

        return _createResponse(Requests.Count);
    }
}

/// <summary>
/// Contains the data of a request at the time it was sent.
/// </summary>
internal sealed record RecordedRequest(
    HttpMethod Method,
    string Uri,
    string? Token,
    string? IdempotencyKey,
    string? Body,
    bool IsHealthCheck);
