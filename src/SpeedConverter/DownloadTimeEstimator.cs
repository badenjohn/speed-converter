namespace SpeedConverter;

public static class DownloadTimeEstimator
{
    public static bool TryEstimate(
        double size, DataSizeUnit sizeUnit,
        double speed, SpeedUnit speedUnit,
        out TimeSpan duration)
    {
        duration = TimeSpan.Zero;

        if (!double.IsFinite(size) || size < 0
            || !double.IsFinite(speed) || speed <= 0
            || !Enum.IsDefined(sizeUnit) || !Enum.IsDefined(speedUnit))
        {
            return false;
        }

        // Convert the unit factors to bits and bits per second, respectively.
        // Divide the values first to avoid unnecessarily large intermediates.
        double factor = DataSizeConv.GetConversionFactor(sizeUnit) * 8
            / SpeedConv.GetConversionFactor(speedUnit);
        double seconds = (size / speed) * factor;

        if (!double.IsFinite(seconds))
        {
            return false;
        }

        try
        {
            duration = TimeSpan.FromSeconds(seconds);
            return true;
        }
        catch (OverflowException)
        {
            // Even finite durations may exceed the range of TimeSpan.
            return false;
        }
    }
}
