namespace SpeedConverter;

public static class SpeedConv
{
    // Convert megabits per second to megabytes per second.
    public static float ConvertToMegabytes(float mbpsSpeed)
    {
        return mbpsSpeed / 8;
    }

    // Convert megabytes per second to megabits per second.
    public static float ConvertToMegabits(float megabytesPerSecond)
    {
        return megabytesPerSecond * 8;
    }
}
