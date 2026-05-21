using ProblemeLeetCode.M01_Strings;
using Xunit;

namespace ProblemeLeetCode.Tests.M01_Strings;

public class LongestCommonPrefixTests
{
    [Fact]
    public void Solve_FlowerFlowFlight_ReturneazaFl()
    {
        // Arrange
        string[] strs = new string[] { "flower", "flow", "flight" };

        // Act
        string rezultat = LongestCommonPrefix.Solve(strs);

        // Assert
        Assert.Equal("fl", rezultat);
    }

    [Fact]
    public void Solve_DogRacecarCar_ReturneazaGol()
    {
        // Arrange
        string[] strs = new string[] { "dog", "racecar", "car" };

        // Act
        string rezultat = LongestCommonPrefix.Solve(strs);

        // Assert
        Assert.Equal("", rezultat);
    }

    [Fact]
    public void Solve_UnSingurString_ReturneazaStringul()
    {
        // Arrange
        string[] strs = new string[] { "alone" };

        // Act
        string rezultat = LongestCommonPrefix.Solve(strs);

        // Assert
        Assert.Equal("alone", rezultat);
    }
}
