using Application.Constants;
using Application.Services.SpanEnricher;
using Application.Services.UserAgentParser;
using Microsoft.FeatureManagement;
using System.Diagnostics;

namespace Infrastructure.Services;

internal sealed class SpanEnricher : ISpanEnricher
{
    private readonly IFeatureManager _featureManager;

    public SpanEnricher(IFeatureManager featureManager) => _featureManager = featureManager;

    public void AddAuthenticationEvent(string? memberId, bool wasAuthenticated)
    {
        if (!IsEnabled())
            return;

        Activity.Current?.AddEvent(new ActivityEvent(
            wasAuthenticated ? "user.login.success" : "user.login.failure",
            tags: new ActivityTagsCollection { [MetadataKeys.UserId] = memberId }));
    }

    public void EnrichWithException(Exception exception)
    {
        if (IsEnabled())
            Activity.Current?.AddException(exception);
    }

    public void EnrichWithMember(string? memberId, string? sessionId)
    {
        SetTag(MetadataKeys.UserId, memberId);
        SetTag(MetadataKeys.SessionId, sessionId);
    }

    public void EnrichWithSsoToken(string tokenId, string keyId, string subject)
    {
        SetTag("sso.token.id", tokenId);
        SetTag("sso.token.key_id", keyId);
        SetTag("sso.token.subject", subject);
    }

    public void EnrichWithUserAgent(UserAgentInfo userAgentInfo)
    {
        SetTag(MetadataKeys.ClientAppBuild, userAgentInfo.Build);
        SetTag(MetadataKeys.ClientAppVersion, userAgentInfo.AppVersion.ToString());
        SetTag(MetadataKeys.ClientOsType, userAgentInfo.OsFamily.ToString().ToLowerInvariant());
        SetTag(MetadataKeys.ClientOsVersion, userAgentInfo.OsVersion.ToString());
    }

    public void SetErrorStatus(string description) =>
        Activity.Current?.SetStatus(ActivityStatusCode.Error, description);

    public void SetSuccessStatus() =>
        Activity.Current?.SetStatus(ActivityStatusCode.Ok);

    private void SetTag(string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value) && IsEnabled())
            Activity.Current?.SetTag(key, value);
    }

    // The flags come from in-memory configuration, so the evaluation completes synchronously.
    // A remote provider would require making this interface asynchronous.
    private bool IsEnabled() =>
        _featureManager.IsEnabledAsync(FeatureFlags.TelemetryEnrichment).GetAwaiter().GetResult();
}
