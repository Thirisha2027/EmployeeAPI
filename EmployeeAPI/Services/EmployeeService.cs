using EmployeeAPI.Models;
using EmployeeAPI.Repositories;

namespace EmployeeAPI.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public List<Employee> GetAll()
    {
        return _repository.GetAll();
    }

    public Employee? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public Employee Add(Employee employee)
    {
        return _repository.Add(employee);
    }

    public Employee? Update(int id, Employee employee)
    {
        return _repository.Update(id, employee);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}