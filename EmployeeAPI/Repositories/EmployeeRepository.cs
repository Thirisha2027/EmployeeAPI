
using EmployeeAPI.Data;
using EmployeeAPI.Models;

namespace EmployeeAPI.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Employee> GetAll()
    {
        return _context.Employees.ToList();
    }

    public Employee? GetById(int id)
    {
        return _context.Employees.Find(id);
    }

    public Employee Add(Employee employee)
    {
        _context.Employees.Add(employee);
        _context.SaveChanges();
        return employee;
    }

    public Employee? Update(int id, Employee updatedEmployee)
    {
        var employee = GetById(id);

        if (employee == null)
            return null;

        employee.Name = updatedEmployee.Name;
        employee.Department = updatedEmployee.Department;
        employee.Email = updatedEmployee.Email;
        employee.Salary = updatedEmployee.Salary;

        _context.SaveChanges();

        return employee;
    }

    public bool Delete(int id)
    {
        var employee = GetById(id);

        if (employee == null)
            return false;

        _context.Employees.Remove(employee);
        _context.SaveChanges();

        return true;
    }
}
