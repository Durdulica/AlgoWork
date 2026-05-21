using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class StringToIntegerTests
{
    [Fact]
    public void Solve_NumarSimplu_Returneaza42()
    {
        // Arrange
        string s = "42";

        // Act
        int rezultat = StringToInteger.Solve(s);

        // Assert
        Assert.Equal(42, rezultat);
    }

    [Fact]
    public void Solve_CuSpatiiSiSemnMinus_ReturneazaMinus42()
    {
        // Arrange
        string s = "   -42";

        // Act
        int rezultat = StringToInteger.Solve(s);

        // Assert
        Assert.Equal(-42, rezultat);
    }

    [Fact]
    public void Solve_CifreUrmateDeText_Returneaza4193()
    {
        // Arrange
        string s = "4193 with words";

        // Act
        int rezultat = StringToInteger.Solve(s);

        // Assert
        Assert.Equal(4193, rezultat);
    }

    [Fact]
    public void Solve_OverflowNegativ_ReturneazaIntMinValue()
    {
        // Arrange
        string s = "-91283472332";

        // Act
        int rezultat = StringToInteger.Solve(s);

        // Assert
        Assert.Equal(int.MinValue, rezultat);
    }
}
