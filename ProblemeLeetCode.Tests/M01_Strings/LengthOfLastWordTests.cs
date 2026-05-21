using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class LengthOfLastWordTests
{
    [Fact]
    public void Solve_HelloWorld_Returneaza5()
    {
        // Arrange
        string s = "Hello World";

        // Act
        int rezultat = LengthOfLastWord.Solve(s);

        // Assert
        Assert.Equal(5, rezultat);
    }

    [Fact]
    public void Solve_SpatiiInaintea_Returneaza4()
    {
        // Arrange
        string s = "   fly me   to   the moon  ";

        // Act
        int rezultat = LengthOfLastWord.Solve(s);

        // Assert
        Assert.Equal(4, rezultat);
    }

    [Fact]
    public void Solve_UnSingurCuvant_ReturneazaLungimea()
    {
        // Arrange
        string s = "luffy";

        // Act
        int rezultat = LengthOfLastWord.Solve(s);

        // Assert
        Assert.Equal(5, rezultat);
    }
}
