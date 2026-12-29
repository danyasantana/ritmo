using Ritmo.Api.Services;
using Ritmo.Domain.Models;

namespace Ritmo.Api.Tests;

public class UnitConverterTests
{
    [Fact]
    public void ConvertsBetweenCanonicalKgAndDisplayUnit()
    {
        Assert.Equal(45.36m, UnitConverter.ToCanonicalKg(100m, WeightUnit.Lb));
        Assert.Equal(100m, UnitConverter.FromCanonicalKg(45.36m, WeightUnit.Lb));
        Assert.Equal(80m, UnitConverter.ToCanonicalKg(80m, WeightUnit.Kg));
        Assert.Equal(80m, UnitConverter.FromCanonicalKg(80m, WeightUnit.Kg));
        Assert.Equal(100m, UnitConverter.Convert(45.36m, WeightUnit.Lb));
        Assert.Equal(100m, UnitConverter.Convert(100m, WeightUnit.Kg));
        Assert.Null(UnitConverter.ToCanonicalKg(null, WeightUnit.Lb));
        Assert.Equal("lb", UnitConverter.Label(UnitConverter.Parse("LB")));
    }
}
