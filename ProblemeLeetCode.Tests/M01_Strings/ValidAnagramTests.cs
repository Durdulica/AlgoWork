using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class ValidAnagramTests
{
    [Fact]
    public void Solve_AnagramVsNagaram_ReturneazaTrue()
    {
        // Arrange
        string s = "anagram";
        string t = "nagaram";

        // Act
        bool rezultat = ValidAnagram.Solve(s, t);

        // Assert
        Assert.True(rezultat);
    }

    [Fact]
    public void Solve_RatVsCar_ReturneazaFalse()
    {
        // Arrange
        string s = "rat";
        string t = "car";

        // Act
        bool rezultat = ValidAnagram.Solve(s, t);

        // Assert
        Assert.False(rezultat);
    }

    [Fact]
    public void Solve_LungimiDiferite_ReturneazaFalse()
    {
        // Arrange
        string s = "abc";
        string t = "abcd";

        // Act
        bool rezultat = ValidAnagram.Solve(s, t);

        // Assert
        Assert.False(rezultat);
    }
}
