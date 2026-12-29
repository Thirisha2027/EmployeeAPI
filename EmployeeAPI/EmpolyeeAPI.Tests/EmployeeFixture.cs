
using EmployeeAPI.Services;
using EmployeeAPI.Repositories;
using EmployeeAPI.Models;

namespace EmpolyeeAPI.Tests;

public class EmployeeFixture
{
    public IEmployeeService Service { get; }

    public EmployeeFixture()
    {
        var repository = new FakeEmployeeRepository();

        // Test data
        repository.Add(new Employee
        {
            Name = "Arun",
            Department = "IT",
            Email = "arun@gmail.com",
            Salary = 25000
        });

        repository.Add(new Employee
        {
            Name = "Priya",
            Department = "HR",
            Email = "priya@gmail.com",
            Salary = 30000
        });

        Service = new EmployeeService(repository);
    }
}

public class FakeEmployeeRepository : IEmployeeRepository
{
    private readonly List<Employee> _employees = new();

    public List<Employee> GetAll() => _employees;

    public Employee? GetById(int id)
        => _employees.FirstOrDefault(e => e.Id == id);

    public Employee Add(Employee employee)
    {
        employee.Id = _employees.Count + 1;
        _employees.Add(employee);
        return employee;
    }

    public Employee? Update(int id, Employee updatedEmployee)
    {
        var employee = GetById(id);

        if (employee == null) return null;

        employee.Name = updatedEmployee.Name;
        employee.Department = updatedEmployee.Department;
        employee.Email = updatedEmployee.Email;
        employee.Salary = updatedEmployee.Salary;

        return employee;
    }

    public bool Delete(int id)
    {
        var employee = GetById(id);

        if (employee == null) return false;

        _employees.Remove(employee);
        return true;
    }
}
