using Ritmo.Api.Services;
using Ritmo.Domain.Models;

namespace Ritmo.Api.Tests;

public class UnitConverterTests
{
    [Fact]
    public void KeepsCanonicalKgWithFourDecimals()
    {
        Assert.Equal(45.3592m, UnitConverter.ToCanonicalKg(100m, WeightUnit.Lb));
        Assert.Equal(61.2350m, UnitConverter.ToCanonicalKg(135m, WeightUnit.Lb));
        Assert.Equal(61.2350m, UnitConverter.ToCanonicalKg(61.2350m, WeightUnit.Kg));
        Assert.Equal(61.2350m, UnitConverter.FromCanonicalKg(61.2350m, WeightUnit.Kg));
        Assert.Equal(100m, UnitConverter.FromCanonicalKg(45.3592m, WeightUnit.Lb));
        Assert.Null(UnitConverter.ToCanonicalKg(null, WeightUnit.Lb));
        Assert.Equal("lb", UnitConverter.Label(UnitConverter.Parse("LB")));
    }

    [Fact]
    public void LbRoundTrip_From5To400_Step5()
    {
        for (var lb = 5m; lb <= 400m; lb += 5m)
        {
            var canonicalKg = UnitConverter.ToCanonicalKg(lb, WeightUnit.Lb);
            Assert.NotNull(canonicalKg);
            Assert.Equal(lb, UnitConverter.FromCanonicalKg(canonicalKg, WeightUnit.Lb));
        }
    }

    [Fact]
    public void VolumeConvertsFromCanonicalKg_AndRoundsOnlyOnOutput()
    {
        var sets = new[]
        {
            new WorkoutSet { Reps = 10, Load = 61.2350m, Status = WorkoutSetStatus.Completed },
            new WorkoutSet { Reps = 10, Load = 61.2350m, Status = WorkoutSetStatus.Planned }
        };

        Assert.Equal(612.35m, WorkoutMetrics.TotalVolume(sets, WeightUnit.Kg));
        Assert.Equal(1350.00m, WorkoutMetrics.TotalVolume(sets, WeightUnit.Lb));
    }

    [Fact]
    public void ValidatesLoadAgainstCanonicalPrecision()
    {
        Assert.True(UnitConverter.IsValidLoad(135m, WeightUnit.Lb));
        Assert.True(UnitConverter.IsValidLoad(61.2350m, WeightUnit.Kg));
        Assert.False(UnitConverter.IsValidLoad(-1m, WeightUnit.Lb));
        Assert.False(UnitConverter.IsValidLoad(2204622.63m, WeightUnit.Lb));
        Assert.False(UnitConverter.IsValidLoad(999999.9999m + 0.0001m, WeightUnit.Kg));
    }
}
