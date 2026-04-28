/******************************************************************************
 *
 * Radio Code Calculator API - WebApi interface unit test
 *
 * Validate Radio Code Calculator Web API responses
 *
 * Run with dotnet test
 *
 * Integration tests require a valid license key in the RADIO_CODE_CALCULATOR_KEY
 * environment variable (see README). Without it, those tests that call the live API are skipped.
 *
 * Version      : v.1.0.0
 * Language     : C#
 * Dependencies : RadioCodeCalculator (NuGet package)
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
using Xunit;

namespace PELock.Tests;

public class TestRadioCodeCalculator
{
    private static string? IntegrationKey => Environment.GetEnvironmentVariable("RADIO_CODE_CALCULATOR_KEY");

    [SkippableFact]
    public async Task Test_login()
    {
        Skip.If(string.IsNullOrEmpty(IntegrationKey));

        using var client = new RadioCodeCalculator(IntegrationKey!);

        var result = await client.LoginAsync();
        Assert.NotNull(result);
        Assert.Equal(RadioErrors.Success, result["error"]?.GetValue<int>());
        Assert.NotNull(result["license"]);
        Assert.NotNull(result["license"]!["userName"]);
        Assert.NotNull(result["license"]!["type"]);
        Assert.NotNull(result["license"]!["expirationDate"]);
    }

    [Fact]
    public async Task Test_login_invalid()
    {
        using var radioCodeApi = new RadioCodeCalculator("AAAA-BBBB-CCCC-DDDD");

        var ex = await Assert.ThrowsAsync<RadioApiException>(() => radioCodeApi.LoginAsync());
        Assert.Equal(RadioErrors.InvalidLicense, ex.ErrorCode);
    }

    [SkippableFact]
    public async Task Test_invalid_radio_model()
    {
        Skip.If(string.IsNullOrEmpty(IntegrationKey));

        using var client = new RadioCodeCalculator(IntegrationKey!);

        var ex = await Assert.ThrowsAsync<RadioApiException>(() =>
            client.CalcAsync("INVALID RADIO MODEL", "1234"));

        Assert.Equal(RadioErrors.InvalidRadioModel, ex.ErrorCode);
    }

    [SkippableFact]
    public async Task Test_radio_command()
    {
        Skip.If(string.IsNullOrEmpty(IntegrationKey));

        using var client = new RadioCodeCalculator(IntegrationKey!);

        var parameters = new Dictionary<string, string> { ["command"] = "INVALID COMMAND" };

        var ex = await Assert.ThrowsAsync<RadioApiException>(() => client.PostRequestAsync(parameters));
        Assert.Equal(RadioErrors.InvalidCommand, ex.ErrorCode);
    }

    [SkippableFact]
    public async Task Test_radio_codes()
    {
        Skip.If(string.IsNullOrEmpty(IntegrationKey));

        using var client = new RadioCodeCalculator(IntegrationKey!);

        var codes = new (RadioModel Model, string Seed, string Key)[]
        {
            (RadioModels.RenaultDacia, "Z999", "0060"),
            (RadioModels.ChryslerPanasonicTm9, "1234", "8865"),
            (RadioModels.ChryslerDodgeVp, "E3NE", "5635"),
            (RadioModels.FordMSeries, "123456", "2487"),
            (RadioModels.FordVSeries, "123456", "3067"),
            (RadioModels.FordTravelpilot, "1234567", "3982"),
            (RadioModels.FiatStiloBravoVisteon, "999999", "4968"),
            (RadioModels.FiatDaiichi, "6461", "8354"),
            (RadioModels.FiatVp, "2063", "1341"),
            (RadioModels.ToyotaErc, "10211376ab8e0d25", "A6905892"),
            (RadioModels.JeepCherokee, "TQ1AA1500E2884", "1315"),
            (RadioModels.NissanGloveBox, "D4CDDC568498", "55B7AB0BAB6F"),
            (RadioModels.EclipseEsn, "7D4046", "15E0ED"),
            (RadioModels.JaguarAlpine, "99999", "6125"),
        };

        foreach (var item in codes)
        {
            Assert.Equal(RadioErrors.Success, item.Model.Validate(item.Seed));

            var result = await client.CalcAsync(item.Model, item.Seed);
            Assert.Equal(RadioErrors.Success, result["error"]?.GetValue<int>());
            Assert.Equal(item.Key, result["code"]?.GetValue<string>());
        }
    }

    [SkippableFact]
    public async Task Test_radio_code_len()
    {
        Skip.If(string.IsNullOrEmpty(IntegrationKey));

        using var client = new RadioCodeCalculator(IntegrationKey!);

        var ex = await Assert.ThrowsAsync<RadioApiException>(() =>
            client.CalcAsync(RadioModels.FordMSeries, "1"));
        Assert.Equal(RadioErrors.InvalidSerialLength, ex.ErrorCode);
    }

    [SkippableFact]
    public async Task Test_radio_code_pattern()
    {
        Skip.If(string.IsNullOrEmpty(IntegrationKey));

        using var client = new RadioCodeCalculator(IntegrationKey!);

        var ex = await Assert.ThrowsAsync<RadioApiException>(() =>
            client.CalcAsync(RadioModels.FordMSeries, "12345A"));
        Assert.Equal(RadioErrors.InvalidSerialPattern, ex.ErrorCode);
    }
}
