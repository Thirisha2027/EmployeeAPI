
using EmployeeAPI.Services;

namespace EmpolyeeAPI.Tests;

public class EmployeeFixture
{
    public EmployeeServices Service { get; }

    public EmployeeFixture()
    {
        // Create employee service
        Service = new EmployeeServices();
    }
}
