using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class CountVowelsTests
{
    [Fact]
    public void Solve_HelloWorld_Returneaza3()
    {
        // Arrange
        string s = "Hello World";

        // Act
        int rezultat = CountVowels.Solve(s);

        // Assert
        Assert.Equal(3, rezultat);
    }

    [Fact]
    public void Solve_DoarVocaleMari_Returneaza5()
    {
        // Arrange
        string s = "AEIOU";

        // Act
        int rezultat = CountVowels.Solve(s);

        // Assert
        Assert.Equal(5, rezultat);
    }

    [Fact]
    public void Solve_FaraVocale_Returneaza0()
    {
        // Arrange
        string s = "bcdfg";

        // Act
        int rezultat = CountVowels.Solve(s);

        // Assert
        Assert.Equal(0, rezultat);
    }
}
