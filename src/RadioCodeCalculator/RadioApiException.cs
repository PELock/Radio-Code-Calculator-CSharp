using System.Text.Json.Nodes;

namespace PELock;

/// <summary>
/// Exception thrown when the Radio Code Calculator API returns a non-success error code or a transport error occurs.
/// </summary>
public sealed class RadioApiException : Exception
{
    public int ErrorCode { get; }
    public JsonNode Response { get; }

    public RadioApiException(int errorCode, JsonNode response, string? message = null)
        : base(message ?? $"Radio Code Calculator API error {errorCode}")
    {
        ErrorCode = errorCode;
        Response = response ?? new JsonObject();
    }
}
