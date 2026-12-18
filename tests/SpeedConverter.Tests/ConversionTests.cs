using SpeedConverter;
using Xunit;

namespace SpeedConverter.Tests;

public class ConversionTests
{
    public static IEnumerable<object[]> SpeedPairs()
    {
        double[] factors = [1_000, 1_000_000, 1_000_000_000, 8_000, 8_000_000, 8_000_000_000];

        for (int source = 0; source < factors.Length; source++)
        {
            for (int target = 0; target < factors.Length; target++)
            {
                yield return new object[]
                {
                    (SpeedUnit)(source + 1), (SpeedUnit)(target + 1),
                    factors[target], factors[source]
                };
            }
        }
    }

    public static IEnumerable<object[]> SizePairs()
    {
        double[] factors = [1, 1_000, 1_000_000, 1_000_000_000, 1_000_000_000_000];

        for (int source = 0; source < factors.Length; source++)
        {
            for (int target = 0; target < factors.Length; target++)
            {
                yield return new object[]
                {
                    (DataSizeUnit)(source + 1), (DataSizeUnit)(target + 1),
                    factors[target], factors[source]
                };
            }
        }
    }

    [Theory]
    [MemberData(nameof(SpeedPairs))]
    public void ConvertsEverySpeedPair(SpeedUnit source, SpeedUnit target, double input, double expected)
    {
        double actual = SpeedConv.Convert(input, source, target);
        Assert.InRange(actual, expected * (1 - 1e-12), expected * (1 + 1e-12));
    }

    [Theory]
    [MemberData(nameof(SizePairs))]
    public void ConvertsEverySizePair(DataSizeUnit source, DataSizeUnit target, double input, double expected)
    {
        double actual = DataSizeConv.Convert(input, source, target);
        Assert.InRange(actual, expected * (1 - 1e-12), expected * (1 + 1e-12));
    }

    [Fact]
    public void ZeroSizeAndSpeedConvertToZero()
    {
        Assert.Equal(0d, DataSizeConv.Convert(0, DataSizeUnit.Terabytes, DataSizeUnit.Bytes));
        Assert.Equal(0d, SpeedConv.Convert(0, SpeedUnit.GigabytesPerSecond, SpeedUnit.KilobitsPerSecond));
    }

    [Fact]
    public void OverflowProducesNonFiniteResultForTheCallerToReject()
    {
        Assert.False(double.IsFinite(DataSizeConv.Convert(double.MaxValue, DataSizeUnit.Terabytes, DataSizeUnit.Bytes)));
        Assert.False(double.IsFinite(SpeedConv.Convert(double.MaxValue, SpeedUnit.GigabytesPerSecond, SpeedUnit.KilobitsPerSecond)));
    }

    [Fact]
    public void InvalidUnitsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SpeedConv.Convert(1, (SpeedUnit)0, SpeedUnit.MegabitsPerSecond));
        Assert.Throws<ArgumentOutOfRangeException>(() => DataSizeConv.Convert(1, DataSizeUnit.Bytes, (DataSizeUnit)0));
    }
}
