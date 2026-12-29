using Ritmo.Domain.Models;

namespace Ritmo.Api.Services;

public static class UnitConverter
{
    private const decimal KgPerLb = 0.45359237m;
    private const decimal MaxCanonicalKg = 999999.9999m;

    public static bool IsValidLoad(decimal? load, WeightUnit unit) =>
        ToCanonicalKg(load, unit) is >= 0 and <= MaxCanonicalKg;

    public static decimal? ToCanonicalKg(decimal? value, WeightUnit unit)
    {
        if (value is null) return null;
        return unit == WeightUnit.Kg
            ? Round(value.Value, 4)
            : Round(value.Value * KgPerLb, 4);
    }

    public static decimal? FromCanonicalKg(decimal? value, WeightUnit unit)
    {
        if (value is null) return null;
        return unit == WeightUnit.Kg
            ? value.Value
            : Round(value.Value / KgPerLb, 2);
    }

    public static decimal FromCanonicalVolume(decimal canonicalKgVolume, WeightUnit unit)
    {
        return unit == WeightUnit.Kg
            ? Round(canonicalKgVolume, 2)
            : Round(canonicalKgVolume / KgPerLb, 2);
    }

    public static WeightUnit Parse(string? value)
    {
        return string.Equals(value, "lb", StringComparison.OrdinalIgnoreCase) ? WeightUnit.Lb : WeightUnit.Kg;
    }

    public static string Label(WeightUnit unit) => unit == WeightUnit.Lb ? "lb" : "kg";

    private static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);
}
