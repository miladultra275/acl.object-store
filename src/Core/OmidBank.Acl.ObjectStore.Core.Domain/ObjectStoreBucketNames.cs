using System.Text;
using System.Text.RegularExpressions;

namespace OmidBank.Acl.ObjectStore.Core.Domain;

public static partial class ObjectStoreBucketNames
{
    public static string FromService(string bucketPrefix, string serviceName)
    {
        var prefix = NormalizeSegment(bucketPrefix, fallback: "omidbank");
        var service = NormalizeSegment(serviceName, fallback: string.Empty);
        if (string.IsNullOrWhiteSpace(service))
            throw new ArgumentException("ServiceName is required for bucket naming.", nameof(serviceName));

        var bucket = $"{prefix}-{service}";
        if (bucket.Length > 63)
            bucket = bucket[..63].TrimEnd('-');

        return bucket;
    }

    public static bool HasServiceName(string? serviceName) =>
        !string.IsNullOrWhiteSpace(serviceName);

    private static string NormalizeSegment(string? value, string fallback)
    {
        if (string.IsNullOrWhiteSpace(value))
            return fallback;

        var builder = new StringBuilder(value.Length);
        foreach (var ch in value.Trim().ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(ch))
                builder.Append(ch);
            else if (ch is '-' or '_' or '.' or ' ')
                builder.Append('-');
        }

        var normalized = CollapseDashes().Replace(builder.ToString().Trim('-'), "-");
        return string.IsNullOrWhiteSpace(normalized) ? fallback : normalized;
    }

    [GeneratedRegex("-{2,}")]
    private static partial Regex CollapseDashes();
}
