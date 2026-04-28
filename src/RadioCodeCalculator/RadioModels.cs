namespace PELock;

/// <summary>
/// Built-in radio models with offline validation metadata (lengths and regex patterns).
/// </summary>
public static class RadioModels
{
    public static readonly RadioModel RenaultDacia =
        new RadioModel("renault-dacia", 4, "/^([A-Z]{1}[0-9]{3})$/");

    public static readonly RadioModel ChryslerPanasonicTm9 =
        new RadioModel("chrysler-panasonic-tm9", 4, "/^([0-9]{4})$/");

    public static readonly RadioModel ChryslerDodgeVp =
        new RadioModel("chrysler-dodge-vp", 4, "/^([a-zA-Z0-9]{4})$/");

    public static readonly RadioModel FordMSeries =
        new RadioModel("ford-m-series", 6, "/^([0-9]{6})$/");

    public static readonly RadioModel FordVSeries =
        new RadioModel("ford-v-series", 6, "/^([0-9]{6})$/");

    public static readonly RadioModel FordTravelpilot =
        new RadioModel("ford-travelpilot", 7, "/^([0-9]{7})$/");

    public static readonly RadioModel FiatStiloBravoVisteon =
        new RadioModel("fiat-stilo-bravo-visteon", 6, "/^([a-zA-Z0-9]{6})$/");

    public static readonly RadioModel FiatDaiichi =
        new RadioModel("fiat-daiichi", 4, "/^([0-9]{4})$/");

    public static readonly RadioModel FiatVp =
        new RadioModel("fiat-vp", 4, "/^([0-9]{4})$/");

    public static readonly RadioModel ToyotaErc =
        new RadioModel("toyota-erc", 16, "/^([a-zA-Z0-9]{16})$/");

    public static readonly RadioModel JeepCherokee =
        new RadioModel("jeep-cherokee", 14, "/^([a-zA-Z0-9]{10}[0-9]{4})$/");

    public static readonly RadioModel NissanGloveBox =
        new RadioModel("nissan-glove-box", 12, "/^([a-zA-Z0-9]{12})$/");

    public static readonly RadioModel EclipseEsn =
        new RadioModel("eclipse-esn", 6, "/^([a-zA-Z0-9]{6})$/");

    public static readonly RadioModel JaguarAlpine =
        new RadioModel("jaguar-alpine", 5, "/^([0-9]{5})$/");
}
