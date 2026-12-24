using Application.Constants;
using Application.Services.MemberSession;
using Application.Services.SpanEnricher;
using Application.Services.UserAgentParser;

namespace WebApi.Middlewares;

/// <summary>
/// Adds app and session data to the logs and the request span.
/// </summary>
internal sealed class TelemetryEnrichmentMiddleware
{
    private readonly ILogger<TelemetryEnrichmentMiddleware> _logger;
    private readonly RequestDelegate _next;
    private readonly ISpanEnricher _spanEnricher;
    private readonly IUserAgentParser _userAgentParser;

    public TelemetryEnrichmentMiddleware(
        ILogger<TelemetryEnrichmentMiddleware> logger,
        RequestDelegate next,
        ISpanEnricher spanEnricher,
        IUserAgentParser userAgentParser)
    {
        _logger = logger;
        _next = next;
        _spanEnricher = spanEnricher;
        _userAgentParser = userAgentParser;
    }

    /// <summary>
    /// Enriches telemetry and runs the rest of the pipeline.
    /// </summary>
    /// <param name="httpContext">Request context.</param>
    /// <param name="memberSessionService">Member session data.</param>
    /// <returns>The task for the rest of the pipeline.</returns>
    public async Task InvokeAsync(HttpContext httpContext, IMemberSessionService memberSessionService)
    {
        Dictionary<string, object?> state = [];

        var userAgentInfo = _userAgentParser.Parse(httpContext.Request.Headers.UserAgent.ToString());

        if (userAgentInfo is not null)
        {
            state[MetadataKeys.ClientAppVersion] = userAgentInfo.AppVersion.ToString();
            state[MetadataKeys.ClientOsType] = userAgentInfo.OsFamily.ToString().ToLowerInvariant();
            _spanEnricher.EnrichWithUserAgent(userAgentInfo);
        }

        if (memberSessionService.IsAuthenticated())
        {
            var memberId = memberSessionService.GetMemberId();
            var sessionId = memberSessionService.GetSessionId();

            state[MetadataKeys.UserId] = memberId;
            state[MetadataKeys.SessionId] = sessionId;
            _spanEnricher.EnrichWithMember(memberId, sessionId);
        }

        using (_logger.BeginScope(state))
            await _next(httpContext);
    }
}
