
using EmployeeAPI.Services;

namespace EmpolyeeAPI.Tests;

public class EmployeeTheoryTests
{
    // Test 1: Addition
    [Theory]
    [InlineData(10, 20, 30)]
    [InlineData(5, 5, 10)]
    [InlineData(0, 0, 0)]
    public void Add_TwoNumbers_ReturnsExpectedResult(
        int a, int b, int expected)
    {
        int result = a + b;

        Assert.Equal(expected, result);
    }

    // Test 2: Get employee by valid ID
    [Theory]
    [InlineData(1, "Arun")]
    [InlineData(2, "Priya")]
    public void GetById_ShouldReturnEmployee_ForValidId(
        int id, string expectedName)
    {
        // Arrange
        var service = new EmployeeServices();

        // Act
        var result = service.GetById(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedName, result.Name);
    }

    // Test 3: Get employee by invalid ID
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(100)]
    public void GetById_ShouldReturnNull_ForInvalidId(int id)
    {
        // Arrange
        var service = new EmployeeServices();

        // Act
        var result = service.GetById(id);

        // Assert
        Assert.Null(result);
    }
}
