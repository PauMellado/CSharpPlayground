using CSharpPlayground.Models;
using CSharpPlayground.Interfaces;

namespace CSharpPlayground.Services;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public bool AddEmployee(Employee employee)
    {
        if (_employees.Any(e => e.Id == employee.Id))
        {
            return false;
        }
        _employees.Add(employee);
        return true;
    }

    public Employee? GetEmployee(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public List<Employee> GetAllEmployees()
    {
        /*
          List<Employee> listAux = new();

          foreach (Employee employee in _employees)
          {
              listAux.Add(employee);

          }
          return listAux;*/
        return _employees.ToList();
    }

    public bool UpdateEmployee(int id, string newPosition)
    {
        Employee? employeeCurrent = GetEmployee(id);
        if (employeeCurrent == null)
        {
            return false;
        }
        employeeCurrent.ChangePosition(newPosition);
        return true;
    }

    public bool DeleteEmployee(int id)
    {
        Employee? employeeCurrent = GetEmployee(id);
        if (employeeCurrent == null)
        {
            return false;

        }

        return _employees.Remove(employeeCurrent);
    }

    public bool DeactivateEmployee(int id)
    {
        Employee? employeeCurrent = GetEmployee(id);
        if (employeeCurrent == null)
        {
            return false;
        }

        employeeCurrent.Deactivate();

        return true;
    }

    public bool ActivateEmployee(int id)
    {
        Employee? employeeCurrent = GetEmployee(id);

        if (employeeCurrent == null)
        {
            return false;
        }

        employeeCurrent.Activate();

        return true;
    }


}
