namespace PELock;

/// <summary>
/// Errors returned by the Radio Code Calculator API interface.
/// </summary>
public static class RadioErrors
{
    /// <summary>Cannot connect to the Web API interface (network error).</summary>
    public const int ErrorConnection = -1;

    /// <summary>Successful request.</summary>
    public const int Success = 0;

    /// <summary>An error occurred while validating input data (invalid length, format etc.)</summary>
    public const int InvalidInput = 1;

    /// <summary>Invalid Web API command (not supported).</summary>
    public const int InvalidCommand = 2;

    /// <summary>Radio model is not supported by the calculator.</summary>
    public const int InvalidRadioModel = 3;

    /// <summary>Radio serial number length is invalid.</summary>
    public const int InvalidSerialLength = 4;

    /// <summary>Radio serial number doesn't match the expected regular expression pattern.</summary>
    public const int InvalidSerialPattern = 5;

    /// <summary>Radio serial number is not supported by the selected calculator.</summary>
    public const int InvalidSerialNotSupported = 6;

    /// <summary>Extra data length is invalid.</summary>
    public const int InvalidExtraLength = 7;

    /// <summary>Extra data doesn't match the expected regular expression pattern.</summary>
    public const int InvalidExtraPattern = 8;

    /// <summary>License key is invalid or expired.</summary>
    public const int InvalidLicense = 100;
}
