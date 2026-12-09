using System.Globalization;

namespace Bruktborsen.Web.Client.Services;

public static class MarketPresentation
{
    private static readonly CultureInfo Norwegian = CultureInfo.GetCultureInfo("nb-NO");

    public static string Count(int value) => value.ToString("N0", Norwegian);

    public static string Money(decimal? value) => value.HasValue
        ? value.Value.ToString("N0", Norwegian) + " kr"
        : "Ikke beregnet";

    public static string Days(decimal? value)
    {
        if (!value.HasValue)
        {
            return "Ikke beregnet";
        }

        return value.Value < 1
            ? "Under 1 dag"
            : value.Value.ToString("N1", Norwegian) + " dager";
    }

    public static string Percentage(decimal? value) => value.HasValue
        ? value.Value.ToString("N1", Norwegian) + " %"
        : "Ikke beregnet";

    public static string BarWidth(int count, int maximum)
    {
        var percentage = Math.Clamp(100m * count / Math.Max(1, maximum), 0m, 100m);
        return percentage.ToString("0.##", CultureInfo.InvariantCulture) + "%";
    }
}
