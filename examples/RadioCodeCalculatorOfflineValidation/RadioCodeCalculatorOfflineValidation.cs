/******************************************************************************
 *
 * Radio Code Calculator API - WebApi interface usage example
 *
 * In this example, we will demonstrate how to generate a code for a specific
 * type of car radio. This example shows how to use an extended offline
 * validation.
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

var serial = "123456";
var extra = "";

var radioModel = RadioModels.FordMSeries;

Console.WriteLine(
    $"Radio model {radioModel.Name} expects a serial number of {radioModel.SerialMaxLen} length and {radioModel.SerialRegexPattern()} regex pattern<br>");

if (radioModel.ExtraMaxLen > 0)
{
    Console.WriteLine(
        $"Additionally an extra field is required with {radioModel.ExtraMaxLen} and {radioModel.ExtraRegexPattern()} regex pattern<br>");
}

var error = radioModel.Validate(serial, extra);

if (error != RadioErrors.Success)
{
    if (error == RadioErrors.InvalidSerialLength)
        Console.WriteLine($"Invalid serial number length (expected {radioModel.SerialMaxLen} characters<br>");
    else if (error == RadioErrors.InvalidSerialPattern)
        Console.WriteLine(
            $"Invalid serial number regular expression pattern (expected {radioModel.SerialRegexPattern()} regex pattern)<br>");
    else if (error == RadioErrors.InvalidSerialNotSupported)
        Console.WriteLine("This serial number is not supported");
    else if (error == RadioErrors.InvalidExtraLength)
        Console.WriteLine($"Invalid extra data length (expected {radioModel.ExtraMaxLen} characters)<br>");
    else if (error == RadioErrors.InvalidExtraPattern)
        Console.WriteLine(
            $"Invalid extra data regular expression pattern (expected {radioModel.ExtraRegexPattern()} regex pattern)<br>");

    Environment.Exit(1);
}

try
{
    var result = await myRadioCodeCalculator.CalcAsync(radioModel, serial);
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
