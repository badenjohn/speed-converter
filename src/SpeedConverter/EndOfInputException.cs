namespace SpeedConverter;

public sealed class EndOfInputException : Exception
{
    public EndOfInputException()
        : base("End of input reached.")
    {
    }
}