using SpeedConverter;
using Xunit;

namespace SpeedConverter.Tests;

public class DownloadTimeTests
{
    [Theory]
    [InlineData(10, DataSizeUnit.Gigabytes, 100, SpeedUnit.MegabitsPerSecond, 800)]
    [InlineData(1, DataSizeUnit.Gigabytes, 125, SpeedUnit.MegabytesPerSecond, 8)]
    [InlineData(500, DataSizeUnit.Megabytes, 1, SpeedUnit.GigabitsPerSecond, 4)]
    [InlineData(1, DataSizeUnit.Terabytes, 1, SpeedUnit.MegabitsPerSecond, 8_000_000)]
    [InlineData(0, DataSizeUnit.Bytes, 100, SpeedUnit.MegabitsPerSecond, 0)]
    [InlineData(1, DataSizeUnit.Bytes, 8, SpeedUnit.KilobitsPerSecond, 0.001)]
    public void EstimatesDurationUsingConsistentUnits(
        double size, DataSizeUnit sizeUnit, double speed, SpeedUnit speedUnit, double expectedSeconds)
    {
        Assert.True(DownloadTimeEstimator.TryEstimate(size, sizeUnit, speed, speedUnit, out TimeSpan duration));
        Assert.InRange(Math.Abs(duration.TotalSeconds - expectedSeconds), 0, 0.000001);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 0)]
    [InlineData(1, -1)]
    [InlineData(-1, 1)]
    [InlineData(double.NaN, 1)]
    [InlineData(1, double.PositiveInfinity)]
    [InlineData(double.PositiveInfinity, 1)]
    [InlineData(double.MaxValue, 1)]
    [InlineData(1, double.Epsilon)]
    [InlineData(1e15, 1)]
    public void RejectsInvalidOrOutOfRangeDurations(double size, double speed)
    {
        Assert.False(DownloadTimeEstimator.TryEstimate(
            size, DataSizeUnit.Terabytes, speed, SpeedUnit.KilobitsPerSecond, out _));
    }

    [Fact]
    public void RejectsInvalidUnits()
    {
        Assert.False(DownloadTimeEstimator.TryEstimate(1, (DataSizeUnit)0, 1, SpeedUnit.MegabitsPerSecond, out _));
        Assert.False(DownloadTimeEstimator.TryEstimate(1, DataSizeUnit.Bytes, 1, (SpeedUnit)0, out _));
    }
}
