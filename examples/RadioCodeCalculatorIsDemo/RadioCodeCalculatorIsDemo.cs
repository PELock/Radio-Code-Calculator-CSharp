/******************************************************************************
 *
 * Radio Code Calculator API - WebApi interface usage example
 *
 * In this example we will verify our activation key status.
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
    var result = await myRadioCodeCalculator.LoginAsync();

    //
    // result[] array holds the information about the license
    //
    // result["license"]["activationStatus"] - True if license is active, False on invalid/expired keys
    // result["license"]["userName"] - user name/company name of the license owner
    // result["license"]["type"] - license type (0 - Personal License, 1 - Company License)
    // result["license"]["expirationDate"] - license expiration date (in YYYY-MM-DD format)
    //
    var license = result["license"];
    var activation = license?["activationStatus"]?.GetValue<bool>() ?? false;
    var type = license?["type"]?.GetValue<int>() ?? 0;

    Console.WriteLine("License activation status - " + (activation ? "True" : "False") + "<br>");
    Console.WriteLine("License owner - " + license?["userName"]?.ToString());
    Console.WriteLine("License type - " + (type == 0 ? "Personal" : "Company") + "<br>");
    Console.WriteLine("Expiration date - " + license?["expirationDate"]?.ToString() + "<br>");
}
catch (RadioApiException ex)
{
    if (ex.ErrorCode == RadioErrors.InvalidLicense)
        Console.WriteLine("Invalid license key!");
    else
        Console.WriteLine($"Something unexpected happen while trying to login to the service (error code {ex.ErrorCode}).");
}
