using EmployeeAPI.Models;

namespace EmployeeAPI.Repositories;

public interface IEmployeeRepository
{
    List<Employee> GetAll();

    Employee? GetById(int id);

    Employee Add(Employee employee);

    Employee? Update(int id, Employee employee);

    bool Delete(int id);
}