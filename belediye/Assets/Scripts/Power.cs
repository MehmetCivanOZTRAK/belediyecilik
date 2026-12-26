// Yeni değerleri sona ekleyin; sıra değişirse kayıtlı evraklar bozulur.
public enum Power
{
    Ucan,
    Dev,
    Minik,
    Tas,
    Canli
}

public enum CityTarget
{
    Otobusler,
    Guvercinler,
    CopDagi,
    Cinar,
    MaketEv,
    Kopek
}

public static class PowerText
{
    public static string Label(this Power power) => power switch
    {
        Power.Ucan => "UÇAN",
        Power.Dev => "DEV",
        Power.Minik => "MİNİK",
        Power.Tas => "TAŞ",
        _ => "CANLI"
    };

    public static string Label(this Power? power) => power.HasValue ? power.Value.Label() : "BOŞ";

    public static string News(this Power power, string targetName) => power switch
    {
        Power.Ucan => $"{targetName} uçuyor!",
        Power.Dev => $"{targetName} devleşti!",
        Power.Minik => $"{targetName} minicik kaldı!",
        Power.Tas => $"{targetName} taş kesildi!",
        _ => $"{targetName} canlandı!"
    };
}
