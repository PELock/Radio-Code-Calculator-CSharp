using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace PELock;

/// <summary>
/// Describes a supported radio model and provides offline validation of serial/extra input.
/// </summary>
public sealed class RadioModel
{
    /// <summary>Radio model identifier used by the Web API (e.g. <c>ford-m-series</c>).</summary>
    public string Name { get; }

    /// <summary>Required length of the radio serial/seed number.</summary>
    public int SerialMaxLen { get; }

    /// <summary>When non-zero, an extra field of this length may be required for some flows.</summary>
    public int ExtraMaxLen { get; }

    /// <summary>
    /// Language key used first when choosing a regex pattern from API maps (default <c>js</c>).
    /// </summary>
    public string DefaultProgrammingLanguage { get; set; } = "js";

    private readonly Dictionary<string, string> _serialRegexPatterns;
    private readonly Dictionary<string, string>? _extraRegexPatterns;

    /// <summary>
    /// Creates a model with a single slash-style regex pattern for the serial (and optional extra) field.
    /// </summary>
    public RadioModel(string name, int serialMaxLen, string serialRegexPattern, int extraMaxLen = 0,
        string? extraRegexPattern = null)
    {
        Name = name;
        SerialMaxLen = serialMaxLen;
        ExtraMaxLen = extraMaxLen;
        _serialRegexPatterns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [DefaultProgrammingLanguage] = serialRegexPattern
        };
        if (extraMaxLen != 0 && extraRegexPattern != null)
        {
            _extraRegexPatterns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [DefaultProgrammingLanguage] = extraRegexPattern
            };
        }
    }

    internal RadioModel(
        string name,
        int serialMaxLen,
        Dictionary<string, string> serialRegexPatterns,
        int extraMaxLen = 0,
        Dictionary<string, string>? extraRegexPatterns = null,
        string? defaultProgrammingLanguage = null)
    {
        Name = name;
        SerialMaxLen = serialMaxLen;
        ExtraMaxLen = extraMaxLen;
        _serialRegexPatterns = serialRegexPatterns;
        _extraRegexPatterns = extraRegexPatterns;
        if (!string.IsNullOrEmpty(defaultProgrammingLanguage))
            DefaultProgrammingLanguage = defaultProgrammingLanguage!;
    }

    /// <summary>Returns the serial regex for the current default language selection.</summary>
    public Regex? SerialRegexPattern() => ResolveRegex(_serialRegexPatterns);

    /// <summary>Returns the extra regex for the current default language selection, if defined.</summary>
    public Regex? ExtraRegexPattern() => _extraRegexPatterns == null ? null : ResolveRegex(_extraRegexPatterns);

    private Regex? ResolveRegex(Dictionary<string, string> map)
    {
        string? raw = null;
        if (map.TryGetValue(DefaultProgrammingLanguage, out raw) ||
            map.TryGetValue("js", out raw) ||
            map.TryGetValue("dotnet", out raw))
        {
            return RadioRegex.RegexFromSlashPattern(raw);
        }

        foreach (var kv in map)
        {
            return RadioRegex.RegexFromSlashPattern(kv.Value);
        }

        return null;
    }

    /// <summary>
    /// Validate radio serial number and extra data (if non-empty extra is provided).
    /// </summary>
    /// <param name="serial">Radio serial number.</param>
    /// <param name="extra">Optional extra data.</param>
    /// <returns>One of the <see cref="RadioErrors"/> values.</returns>
    public int Validate(string serial, string? extra = null)
    {
        if (serial.Length != SerialMaxLen)
            return RadioErrors.InvalidSerialLength;

        var serialRx = SerialRegexPattern();
        if (serialRx == null || !serialRx.IsMatch(serial))
            return RadioErrors.InvalidSerialPattern;

        if (extra != null && extra.Length > 0)
        {
            if (extra.Length != ExtraMaxLen)
                return RadioErrors.InvalidExtraLength;

            var extraRx = ExtraRegexPattern();
            if (extraRx == null || !extraRx.IsMatch(extra))
                return RadioErrors.InvalidExtraPattern;
        }

        return RadioErrors.Success;
    }

    internal static Dictionary<string, string> RegexMapFromJson(JsonNode? node)
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (node is JsonObject jo)
        {
            foreach (var kv in jo)
            {
                if (kv.Value is JsonValue jv)
                {
                    var s = jv.ToString();
                    if (s != null)
                        dict[kv.Key] = s;
                }
            }
        }
        else if (node is JsonValue jv)
        {
            var s = jv.ToString();
            if (!string.IsNullOrEmpty(s))
                dict["js"] = s;
        }

        return dict;
    }

    internal static RadioModel FromInfoResponse(string radioModel, JsonNode root)
    {
        var serialLen = ReadInt(root, "serialMaxLen", "SerialMaxLen");
        var extraLen = ReadInt(root, "extraMaxLen", "ExtraMaxLen");
        var serialMap = RegexMapFromJson(root["serialRegexPattern"] ?? root["SerialRegexPattern"]);
        var extraMapNode = root["extraRegexPattern"] ?? root["ExtraRegexPattern"];
        Dictionary<string, string>? extraMap = null;
        if (extraLen != 0 && extraMapNode != null)
            extraMap = RegexMapFromJson(extraMapNode);

        return new RadioModel(radioModel, serialLen, serialMap, extraLen, extraMap);
    }

    private static int ReadInt(JsonNode root, string camel, string pascal)
    {
        var n = root[camel] ?? root[pascal];
        if (n is JsonValue jv && jv.TryGetValue(out int i))
            return i;
        if (n is JsonValue jv2 && jv2.TryGetValue(out long l))
            return (int)l;
        return 0;
    }
}
