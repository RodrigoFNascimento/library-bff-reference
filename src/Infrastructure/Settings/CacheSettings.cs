namespace Infrastructure.Settings;

/// <summary>
/// Defines where cached data is stored.
/// </summary>
internal enum CacheProvider
{
    /// <summary>
    /// Process memory, suitable for local development.
    /// </summary>
    Memory,

    /// <summary>
    /// Redis server shared among the application instances.
    /// </summary>
    Redis
}

/// <summary>
/// Contains the distributed cache settings.
/// </summary>
internal sealed class CacheSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Cache";

    /// <summary>
    /// Prefix of the keys written to Redis.
    /// </summary>
    public const string InstanceName = "library-bff:";

    /// <summary>
    /// Storage location.
    /// </summary>
    public CacheProvider Provider { get; set; }

    /// <summary>
    /// Redis connection, in the StackExchange.Redis format.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;
}
