
using EmployeeAPI.models;

namespace EmployeeAPI.Services;

public class EmployeeServices
{    private List<Employee> employees = new List<Employee>
    {
        new Employee
        {
            Id = 1,
            Name = "Arun",
            Department = "IT",
            Email = "arun@gmail.com",
            Salary = 25000
        },
        new Employee
        {
            Id = 2,
            Name = "Priya",
            Department = "HR",
            Email = "priya@gmail.com",
            Salary = 30000
        }
    };

    // Get all employees
    public List<Employee> GetAll()
    {
        return employees;
    }

    // Get employee by ID
    public Employee? GetById(int id)
    {
        return employees.FirstOrDefault(e => e.Id == id);
    }

    // Add employee
    public Employee Add(Employee employee)
    {
        employee.Id = employees.Count == 0 ? 1 : employees.Max(e => e.Id) + 1;

        employees.Add(employee);

        return employee;
    }

    // Update employee
    public Employee? Update(int id, Employee updatedEmployee)
    {
        var employee = GetById(id);

        if (employee == null)
            return null;

        employee.Name = updatedEmployee.Name;
        employee.Department = updatedEmployee.Department;
        employee.Email = updatedEmployee.Email;
        employee.Salary = updatedEmployee.Salary;

        return employee;
    }

    // Delete employee
    public bool Delete(int id)
    {
        var employee = GetById(id);

        if (employee == null)
            return false;

        employees.Remove(employee);

        return true;
    }
}