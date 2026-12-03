using AwesomeAssertions;

namespace AwesomeCalculator.Tests;

public class CalculatorTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(-1, 1, 0)]
    [InlineData(40, 2, 42)]
    public void Add_should_calculate_the_sum_of_two_numbers(double a, double b, double expectedSum)
    {
        Calculator.Plus(a, b).Should().Be(expectedSum);
    }
}
