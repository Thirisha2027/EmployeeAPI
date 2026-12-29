
namespace EmpolyeeAPI.Tests;

public class EmployeeFixtureTests : IClassFixture<EmployeeFixture>
{
    private readonly EmployeeFixture _fixture;

    public EmployeeFixtureTests(EmployeeFixture fixture)
    {
        _fixture = fixture;
    }

    // Test 1: Get all employees
    [Fact]
    public void GetAll_ShouldReturnTwoEmployees()
    {
        var result = _fixture.Service.GetAll();

        Assert.Equal(2, result.Count);
    }

    // Test 2: Get Arun by ID
    [Fact]
    public void GetById_ShouldReturnArun()
    {
        var result = _fixture.Service.GetById(1);

        Assert.NotNull(result);
        Assert.Equal("Arun", result.Name);
    }

    // Test 3: Get Priya by ID
    [Fact]
    public void GetById_ShouldReturnPriya()
    {
        var result = _fixture.Service.GetById(2);

        Assert.NotNull(result);
        Assert.Equal("Priya", result.Name);
    }

    // Test 4: Invalid employee ID
    [Fact]
    public void GetById_ShouldReturnNullForInvalidId()
    {
        var result = _fixture.Service.GetById(100);

        Assert.Null(result);
    }
}
