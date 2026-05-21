using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class IsSubsequenceTests
{
    [Fact]
    public void Solve_AbcInAhbgdc_ReturneazaTrue()
    {
        // Arrange
        string s = "abc";
        string t = "ahbgdc";

        // Act
        bool rezultat = IsSubsequence.Solve(s, t);

        // Assert
        Assert.True(rezultat);
    }

    [Fact]
    public void Solve_AxcInAhbgdc_ReturneazaFalse()
    {
        // Arrange
        string s = "axc";
        string t = "ahbgdc";

        // Act
        bool rezultat = IsSubsequence.Solve(s, t);

        // Assert
        Assert.False(rezultat);
    }

    [Fact]
    public void Solve_StringGolInOrice_ReturneazaTrue()
    {
        // Arrange
        string s = "";
        string t = "abc";

        // Act
        bool rezultat = IsSubsequence.Solve(s, t);

        // Assert
        Assert.True(rezultat);
    }
}
