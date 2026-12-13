using CSharpPlayground.Models;
using CSharpPlayground.Interfaces;

namespace CSharpPlayground.Services;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void AddEmployee(Employee employee)
    {
        _employees.Add(employee);
    }

    public Employee? GetEmployee(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public List<Employee> GetAllEmployees()
    {

        List<Employee> listAux = new();

        foreach (Employee employee in _employees)
        {
            listAux.Add(employee);

        }
        return listAux;
    }
}