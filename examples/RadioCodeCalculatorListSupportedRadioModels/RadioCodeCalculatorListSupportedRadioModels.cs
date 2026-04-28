/******************************************************************************
 *
 * Radio Code Calculator API - WebApi interface usage example
 *
 * In this example we will list all the available calculators and, their
 * parameters like name, maximum length of the radio serial number and its
 * regex pattern.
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
    var (radioModels, _) = await myRadioCodeCalculator.ListAsync();

    Console.WriteLine("Supported radio models " + radioModels.Count + "<br>");

    foreach (var radio_model in radioModels)
    {
        Console.WriteLine("Radio model name - " + radio_model.Name + "<br>");

        Console.WriteLine("Max. length of the radio serial number - " + radio_model.SerialMaxLen + "<br>");
        Console.WriteLine("Regex pattern for the radio serial number - " + radio_model.SerialRegexPattern() + "<br>");

        if (radio_model.ExtraMaxLen > 0)
        {
            Console.WriteLine("Max. length of the radio extra data - " + radio_model.ExtraMaxLen + "<br>");
            Console.WriteLine("Regex pattern for the radio extra data - " + radio_model.ExtraRegexPattern() + "<br>");
            Console.WriteLine("<br>");
        }
    }
}
catch (RadioApiException ex)
{
    if (ex.ErrorCode == RadioErrors.InvalidLicense)
        Console.WriteLine("Invalid license key!");
    else
        Console.WriteLine($"Something unexpected happen while trying to login to the service (error code {ex.ErrorCode}).");
}
