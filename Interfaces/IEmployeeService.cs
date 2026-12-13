using CSharpPlayground.Models;

namespace CSharpPlayground.Interfaces;

public interface IEmployeeService
{
    bool AddEmployee(Employee employee);
    Employee? GetEmployee(int id);
    List<Employee> GetAllEmployees();

    bool UpdateEmployee(int id, string newPosition);

    bool DeleteEmployee(int id);

    bool DeactivateEmployee(int id);

    bool ActivateEmployee(int id);
}