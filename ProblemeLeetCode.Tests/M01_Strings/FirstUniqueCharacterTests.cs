using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class FirstUniqueCharacterTests
{
    [Fact]
    public void Solve_Leetcode_Returneaza0()
    {
        // Arrange
        string s = "leetcode";

        // Act
        int rezultat = FirstUniqueCharacter.Solve(s);

        // Assert
        Assert.Equal(0, rezultat);
    }

    [Fact]
    public void Solve_Loveleetcode_Returneaza2()
    {
        // Arrange
        string s = "loveleetcode";

        // Act
        int rezultat = FirstUniqueCharacter.Solve(s);

        // Assert
        Assert.Equal(2, rezultat);
    }

    [Fact]
    public void Solve_Aabb_ReturneazaMinusUnu()
    {
        // Arrange
        string s = "aabb";

        // Act
        int rezultat = FirstUniqueCharacter.Solve(s);

        // Assert
        Assert.Equal(-1, rezultat);
    }
}
