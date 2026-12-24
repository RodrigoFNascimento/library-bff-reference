namespace Application.Services;

/// <summary>
/// Extends <see cref="TimeProvider"/> with date operations.
/// </summary>
internal static class TimeProviderExtensions
{
    /// <summary>
    /// Gets the current date in the configured time zone.
    /// </summary>
    /// <param name="timeProvider">Time provider.</param>
    /// <returns>The current date.</returns>
    public static DateOnly GetToday(this TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
}
