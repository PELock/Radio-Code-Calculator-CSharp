using System.Text.RegularExpressions;

namespace PELock;

internal static class RadioRegex
{
    /// <summary>
    /// Parse a <c>/pattern/flags</c> string (as used by the API) into a <see cref="Regex"/>.
    /// </summary>
    public static Regex? RegexFromSlashPattern(string? pattern)
    {
        if (string.IsNullOrEmpty(pattern))
            return null;

        var m = Regex.Match(pattern, "^/(.*)/([a-z]*)$", RegexOptions.Singleline);
        if (!m.Success)
            return new Regex(pattern);

        var body = m.Groups[1].Value;
        var flags = m.Groups[2].Value;
        var options = RegexOptions.None;
        if (flags.IndexOf('i') >= 0)
            options |= RegexOptions.IgnoreCase;

        return new Regex(body, options);
    }
}
