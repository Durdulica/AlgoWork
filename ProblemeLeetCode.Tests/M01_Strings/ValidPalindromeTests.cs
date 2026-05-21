using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class ValidPalindromeTests
{
    [Fact]
    public void Solve_AManAPlanACanalPanama_ReturneazaTrue()
    {
        // Arrange
        string s = "A man, a plan, a canal: Panama";

        // Act
        bool rezultat = ValidPalindrome.Solve(s);

        // Assert
        Assert.True(rezultat);
    }

    [Fact]
    public void Solve_RaceACar_ReturneazaFalse()
    {
        // Arrange
        string s = "race a car";

        // Act
        bool rezultat = ValidPalindrome.Solve(s);

        // Assert
        Assert.False(rezultat);
    }

    [Fact]
    public void Solve_DoarSpatiu_ReturneazaTrue()
    {
        // Arrange
        string s = " ";

        // Act
        bool rezultat = ValidPalindrome.Solve(s);

        // Assert
        Assert.True(rezultat);
    }
}
