using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace PELock;

/// <summary>
/// Radio Code Calculator Web API client.
/// </summary>
public sealed class RadioCodeCalculator : IDisposable
{
    /// <summary>Default Radio Code Calculator API endpoint.</summary>
    public const string ApiUrl = "https://www.pelock.com/api/radio-code-calculator/v1";

    private readonly HttpClient _httpClient;
    private readonly bool _disposeClient;
    private readonly string? _apiKey;
    private readonly string _apiUrl;

    /// <summary>
    /// Creates a client with an optional shared <see cref="HttpClient"/> and activation key.
    /// </summary>
    /// <param name="apiKey">Activation key (required for successful API calls).</param>
    /// <param name="httpClient">Optional <see cref="HttpClient"/>; if null a new instance is owned and disposed with this client.</param>
    /// <param name="apiUrl">Optional API base URL (defaults to <see cref="ApiUrl"/>).</param>
    public RadioCodeCalculator(string? apiKey, HttpClient? httpClient = null, string? apiUrl = null)
    {
        _apiKey = apiKey;
        _disposeClient = httpClient == null;
        _httpClient = httpClient ?? new HttpClient();
        _apiUrl = string.IsNullOrWhiteSpace(apiUrl) ? ApiUrl : apiUrl!;
    }

    /// <inheritdoc cref="RadioCodeCalculator(string?, HttpClient?, string?)"/>
    public RadioCodeCalculator(HttpClient httpClient, string? apiKey, string? apiUrl = null)
        : this(apiKey, httpClient, apiUrl)
    {
    }

    /// <summary>Login and retrieve license metadata.</summary>
    public Task<JsonNode> LoginAsync(CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, string> { ["command"] = "login" };
        return PostRequestAsync(parameters, cancellationToken);
    }

    /// <summary>Calculate radio unlock code for the given model and serial.</summary>
    public Task<JsonNode> CalcAsync(
        RadioModel radioModel,
        string radioSerialNumber,
        string radioExtraData = "",
        CancellationToken cancellationToken = default)
    {
        return CalcAsync(radioModel.Name, radioSerialNumber, radioExtraData, cancellationToken);
    }

    /// <inheritdoc cref="CalcAsync(RadioModel, string, string, CancellationToken)"/>
    public async Task<JsonNode> CalcAsync(
        string radioModel,
        string radioSerialNumber,
        string radioExtraData = "",
        CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, string>
        {
            ["command"] = "calc",
            ["radio_model"] = radioModel,
            ["serial"] = radioSerialNumber,
            ["extra"] = radioExtraData ?? ""
        };
        return await PostRequestAsync(parameters, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get calculator parameters for a radio model.</summary>
    public Task<(RadioModel RadioModel, JsonNode Raw)> InfoAsync(
        RadioModel radioModel,
        CancellationToken cancellationToken = default)
    {
        return InfoAsync(radioModel.Name, cancellationToken);
    }

    /// <summary>Get calculator parameters for a radio model by API name.</summary>
    public async Task<(RadioModel RadioModel, JsonNode Raw)> InfoAsync(
        string radioModel,
        CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, string>
        {
            ["command"] = "info",
            ["radio_model"] = radioModel
        };
        var result = await PostRequestAsync(parameters, cancellationToken).ConfigureAwait(false);
        var model = RadioModel.FromInfoResponse(radioModel, result);
        return (model, result);
    }

    /// <summary>List supported calculators and their parameters.</summary>
    public async Task<(IReadOnlyList<RadioModel> RadioModels, JsonNode Raw)> ListAsync(
        CancellationToken cancellationToken = default)
    {
        var parameters = new Dictionary<string, string> { ["command"] = "list" };
        var result = await PostRequestAsync(parameters, cancellationToken).ConfigureAwait(false);
        var list = ParseSupportedRadioModels(result);
        return (list, result);
    }

    private static List<RadioModel> ParseSupportedRadioModels(JsonNode result)
    {
        var models = new List<RadioModel>();
        var supported = result["supportedRadioModels"] as JsonObject;
        if (supported == null)
            return models;

        foreach (var prop in supported)
        {
            var name = prop.Key;
            if (prop.Value is not JsonObject jo)
                continue;

            var serialLen = ReadIntFromObject(jo, "serialMaxLen", "SerialMaxLen");
            var extraLen = ReadIntFromObject(jo, "extraMaxLen", "ExtraMaxLen");
            var serialMap = RadioModel.RegexMapFromJson(jo["serialRegexPattern"] ?? jo["SerialRegexPattern"]);
            Dictionary<string, string>? extraMap = null;
            var extraNode = jo["extraRegexPattern"] ?? jo["ExtraRegexPattern"];
            if (extraLen != 0 && extraNode != null)
                extraMap = RadioModel.RegexMapFromJson(extraNode);

            models.Add(new RadioModel(name, serialLen, serialMap, extraLen, extraMap));
        }

        return models;
    }

    private static int ReadIntFromObject(JsonObject jo, string camel, string pascal)
    {
        var n = jo[camel] ?? jo[pascal];
        if (n is JsonValue jv)
        {
            if (jv.TryGetValue(out int i))
                return i;
            if (jv.TryGetValue(out long l))
                return (int)l;
        }

        return 0;
    }

    internal async Task<JsonNode> PostRequestAsync(
        IReadOnlyDictionary<string, string> parameters,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(_apiKey))
            throw new RadioApiException(RadioErrors.InvalidLicense, CreateErrorObject(RadioErrors.InvalidLicense));

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(_apiKey), "key");

        foreach (var kv in parameters)
            content.Add(new StringContent(kv.Value ?? ""), kv.Key);

        string body;
        try
        {
            using var response = await _httpClient
                .PostAsync(_apiUrl, content, cancellationToken)
                .ConfigureAwait(false);
            body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            var node = CreateErrorObject(RadioErrors.ErrorConnection);
            node["error_message"] = JsonValue.Create(ex.Message);
            throw new RadioApiException(RadioErrors.ErrorConnection, node, ex.Message);
        }

        JsonNode? root;
        try
        {
            root = JsonNode.Parse(body);
        }
        catch (JsonException)
        {
            throw new RadioApiException(RadioErrors.ErrorConnection, CreateErrorObject(RadioErrors.ErrorConnection));
        }

        if (root == null)
            throw new RadioApiException(RadioErrors.ErrorConnection, CreateErrorObject(RadioErrors.ErrorConnection));

        var err = ReadErrorCode(root);
        if (err != RadioErrors.Success)
            throw new RadioApiException(err, root);

        return root;
    }

    private static int ReadErrorCode(JsonNode root)
    {
        var e = root["error"];
        if (e is JsonValue jv)
        {
            if (jv.TryGetValue(out int i))
                return i;
            if (jv.TryGetValue(out long l))
                return (int)l;
        }

        return RadioErrors.ErrorConnection;
    }

    private static JsonObject CreateErrorObject(int error)
    {
        return new JsonObject { ["error"] = JsonValue.Create(error) };
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposeClient)
            _httpClient.Dispose();
    }
}
