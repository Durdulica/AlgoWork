using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class ReverseStringTests
{
    [Fact]
    public void Solve_Hello_ReturneazaOlleh()
    {
        // Arrange
        char[] s = new char[] { 'h', 'e', 'l', 'l', 'o' };

        // Act
        ReverseString.Solve(s);

        // Assert
        Assert.Equal('o', s[0]);
        Assert.Equal('l', s[1]);
        Assert.Equal('l', s[2]);
        Assert.Equal('e', s[3]);
        Assert.Equal('h', s[4]);
    }

    [Fact]
    public void Solve_UnSingurCaracter_NuSeSchimba()
    {
        // Arrange
        char[] s = new char[] { 'a' };

        // Act
        ReverseString.Solve(s);

        // Assert
        Assert.Single(s);
        Assert.Equal('a', s[0]);
    }

    [Fact]
    public void Solve_DouaCaractere_SeInverseaza()
    {
        // Arrange
        char[] s = new char[] { 'a', 'b' };

        // Act
        ReverseString.Solve(s);

        // Assert
        Assert.Equal('b', s[0]);
        Assert.Equal('a', s[1]);
    }
}
