namespace OmidBank.Acl.ObjectStore.Core.Domain;

public static class ObjectKey
{
    public const int PresignMinSeconds = 1;

    public const int PresignMaxSeconds = 86_400;

    public static bool IsPresent(string? key) => !string.IsNullOrWhiteSpace(key);

    public static bool IsAllowed(string key, string? allowedPrefix) =>
        string.IsNullOrWhiteSpace(allowedPrefix)
        || key.StartsWith(allowedPrefix, StringComparison.Ordinal);

    public static int ClampPresignSeconds(int expiresInSeconds) =>
        Math.Clamp(expiresInSeconds, PresignMinSeconds, PresignMaxSeconds);
}
