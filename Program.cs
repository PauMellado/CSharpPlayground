using CSharpPlayground.Interfaces;
using CSharpPlayground.Services;
using CSharpPlayground.Models;

var employee = new Employee(
    1,
    "Ana",
    "Software Engineer"
);

Console.WriteLine($"Id: {employee.Id}");
Console.WriteLine($"Name: {employee.Name}");
Console.WriteLine($"Position: {employee.Position}");
Console.WriteLine($"IsActive: {employee.IsActive}");

employee.Deactivate();

Console.WriteLine($"After deactivation: {employee.IsActive}");

employee.Activate();

Console.WriteLine($"After activation: {employee.IsActive}");

employee.ChangePosition("Senior Software Engineer");

Console.WriteLine($"New position: {employee.Position}");

Console.WriteLine("\n--- Employee Service ---");

IEmployeeService service = new EmployeeService();

service.AddEmployee(
    new Employee(1, "Ana", "iOS Developer")
);

service.AddEmployee(
    new Employee(2, "Luis", "Backend Developer")
);

service.AddEmployee(
    new Employee(3, "Maria", "QA Engineer")
);

var result = service.GetEmployee(2);

Console.WriteLine($"Id: {result?.Id}");
Console.WriteLine($"Name: {result?.Name}");
Console.WriteLine($"Position: {result?.Position}");

List<Employee> employees = service.GetAllEmployees();

foreach (Employee currentEmployee in employees)
{
    Console.WriteLine($"Name: {currentEmployee.Name}");
}


