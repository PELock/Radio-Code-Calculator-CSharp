/******************************************************************************
 *
 * Radio Code Calculator API - WebApi interface usage example
 *
 * In this example, we will demonstrate how to generate a code for a specific
 * type of car radio.
 *
 * Version      : v.1.0.0
 * Language     : C#
 * Dependencies : RadioCodeCalculator (NuGet / project reference)
 * Author       : Bartosz Wójcik (support@pelock.com)
 * Project      : https://www.pelock.com/products/radio-code-calculator
 * Homepage     : https://www.pelock.com
 *
 * @link https://www.pelock.com/products/radio-code-calculator
 * @copyright Copyright (c) 2021-2024 PELock LLC
 * @license Apache-2.0
 *
 ******************************************************************************/

using PELock;

var myRadioCodeCalculator = new RadioCodeCalculator("ABCD-ABCD-ABCD-ABCD");

try
{
    var result = await myRadioCodeCalculator.CalcAsync(RadioModels.FordMSeries, "123456");
    Console.WriteLine("Radio code is " + result["code"]?.ToString());
}
catch (RadioApiException ex)
{
    switch (ex.ErrorCode)
    {
        case RadioErrors.InvalidRadioModel:
            Console.WriteLine("Invalid radio model (not supported)");
            break;
        case RadioErrors.InvalidSerialLength:
            Console.WriteLine("Invalid serial number length (expected " + ex.Response["serialMaxLen"] + " characters)");
            break;
        case RadioErrors.InvalidSerialPattern:
            Console.WriteLine("Invalid serial number regular expression pattern (expected " +
                              ex.Response["serialRegexPattern"]?["php"] + " regex pattern)");
            break;
        case RadioErrors.InvalidSerialNotSupported:
            Console.WriteLine("This serial number is not supported");
            break;
        case RadioErrors.InvalidExtraLength:
            Console.WriteLine("Invalid extra data length (expected " + ex.Response["extraMaxLen"] + " characters)");
            break;
        case RadioErrors.InvalidExtraPattern:
            Console.WriteLine("Invalid extra data regular expression pattern (expected " +
                              ex.Response["extraRegexPattern"]?["php"] + " regex pattern)");
            break;
        case RadioErrors.InvalidInput:
            Console.WriteLine("Invalid input data");
            break;
        case RadioErrors.InvalidCommand:
            Console.WriteLine("Invalid command sent to the Web API interface");
            break;
        case RadioErrors.InvalidLicense:
            Console.WriteLine("Invalid license key!");
            break;
        default:
            Console.WriteLine($"Something unexpected happen while trying to login to the service (error code {ex.ErrorCode}).");
            break;
    }
}
