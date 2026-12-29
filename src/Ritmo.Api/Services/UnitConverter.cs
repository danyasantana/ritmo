using Ritmo.Domain.Models;

namespace Ritmo.Api.Services;

public static class UnitConverter
{
    private const decimal KgPerLb = 0.45359237m;

    public static decimal? ToCanonicalKg(decimal? value, WeightUnit unit)
    {
        if (value is null) return null;
        if (unit == WeightUnit.Kg) return Round(value.Value);
        return Round(value.Value * KgPerLb);
    }

    public static decimal? FromCanonicalKg(decimal? value, WeightUnit unit)
    {
        if (value is null) return null;
        if (unit == WeightUnit.Kg) return Round(value.Value);
        return Round(value.Value / KgPerLb);
    }

    public static decimal Convert(decimal value, WeightUnit unit)
    {
        if (unit == WeightUnit.Kg) return Round(value);
        return Round(value / KgPerLb);
    }

    public static WeightUnit Parse(string? value)
    {
        return string.Equals(value, "lb", StringComparison.OrdinalIgnoreCase) ? WeightUnit.Lb : WeightUnit.Kg;
    }

    public static string Label(WeightUnit unit) => unit == WeightUnit.Lb ? "lb" : "kg";

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
