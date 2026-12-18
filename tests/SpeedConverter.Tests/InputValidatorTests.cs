using SpeedConverter;
using Xunit;

namespace SpeedConverter.Tests;

public class InputValidatorTests
{
    [Theory]
    [InlineData("0", true)]
    [InlineData("42", true)]
    [InlineData("-1", false)]
    [InlineData("abc", false)]
    [InlineData("NaN", false)]
    [InlineData("Infinity", false)]
    [InlineData("1e309", false)]
    public void ValidatesNonNegativeSizeAndSpeed(string input, bool expected)
    {
        WithInput(input, () => Assert.Equal(expected, InputValidator.TryReadDataSize(out _)));
        WithInput(input, () => Assert.Equal(expected, InputValidator.TryReadSpeed(out _)));
    }

    [Theory]
    [InlineData("0", false)]
    [InlineData("-1", false)]
    [InlineData("42", true)]
    [InlineData("NaN", false)]
    public void ValidatesPositiveTransferRate(string input, bool expected)
    {
        WithInput(input, () => Assert.Equal(expected, InputValidator.TryReadPositiveSpeed(out _)));
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("5", true)]
    [InlineData("0", false)]
    [InlineData("6", false)]
    [InlineData("abc", false)]
    public void ValidatesDataSizeUnit(string input, bool expected)
    {
        WithInput(input, () => Assert.Equal(expected, InputValidator.TryReadDataSizeUnit(out _)));
    }

    [Fact]
    public void EndOfInputIsHandledAtEveryRead()
    {
        WithInput("", () => Assert.Throws<EndOfInputException>(() => { InputValidator.TryReadOption(out _); }));
        WithInput("", () => Assert.Throws<EndOfInputException>(() => { InputValidator.TryReadSpeedUnit(out _); }));
        WithInput("", () => Assert.Throws<EndOfInputException>(() => { InputValidator.TryReadSpeed(out _); }));
        WithInput("", () => Assert.Throws<EndOfInputException>(() => { InputValidator.TryReadDataSizeUnit(out _); }));
        WithInput("", () => Assert.Throws<EndOfInputException>(() => { InputValidator.TryReadDataSize(out _); }));
        WithInput("", () => Assert.Throws<EndOfInputException>(() => { InputValidator.TryReadPositiveSpeed(out _); }));
        WithInput("", () => Assert.Throws<EndOfInputException>(() => { InputValidator.ReadContinueResponse(); }));
    }

    private static void WithInput(string input, Action test)
    {
        TextReader original = Console.In;
        using var reader = new StringReader(input);

        try
        {
            Console.SetIn(reader);
            test();
        }
        finally
        {
            Console.SetIn(original);
        }
    }
}
