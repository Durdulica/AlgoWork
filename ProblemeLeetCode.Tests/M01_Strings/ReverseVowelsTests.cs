using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class ReverseVowelsTests
{
    [Fact]
    public void Solve_IceCreAm_ReturneazaAceCreIm()
    {
        // Arrange
        string s = "IceCreAm";

        // Act
        string rezultat = ReverseVowels.Solve(s);

        // Assert
        Assert.Equal("AceCreIm", rezultat);
    }

    [Fact]
    public void Solve_Hello_ReturneazaHolle()
    {
        // Arrange
        string s = "hello";

        // Act
        string rezultat = ReverseVowels.Solve(s);

        // Assert
        Assert.Equal("holle", rezultat);
    }

    [Fact]
    public void Solve_FaraVocale_NeschimbatString()
    {
        // Arrange
        string s = "bcdfg";

        // Act
        string rezultat = ReverseVowels.Solve(s);

        // Assert
        Assert.Equal("bcdfg", rezultat);
    }
}
