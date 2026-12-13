using CSharpPlayground.Models;

namespace CSharpPlayground.Interfaces;

public interface IEmployeeService
{
    void AddEmployee(Employee employee);
    Employee? GetEmployee(int id);
    List<Employee> GetAllEmployees();
}