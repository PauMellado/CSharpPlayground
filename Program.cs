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

Console.WriteLine("\n--- CREATE ---");

bool added = service.AddEmployee(
    new Employee(4, "Sofia", "Android Developer")
);

Console.WriteLine($"Employee added: {added}");

bool duplicate = service.AddEmployee(
    new Employee(4, "Carlos", "Backend Developer")
);

Console.WriteLine($"Duplicate added: {duplicate}");

Console.WriteLine("\n--- UPDATE ---");

bool updated = service.UpdateEmployee(
    2, "Senior Backend Developer"
);

Console.WriteLine($"Employee updated: {updated}");

var updatedEmployee = service.GetEmployee(2);

Console.WriteLine($"Position: {updatedEmployee?.Position}");

Console.WriteLine("\n--- DEACTIVATE ---");

bool deactivated = service.DeactivateEmployee(2);

Console.WriteLine($"Employee deactivated: {deactivated}");
Console.WriteLine($"IsActive: {service.GetEmployee(2)?.IsActive}");

Console.WriteLine("\n--- ACTIVATE ---");

bool activated = service.ActivateEmployee(2);

Console.WriteLine($"Employee activated: {activated}");
Console.WriteLine($"IsActive: {service.GetEmployee(2)?.IsActive}");

Console.WriteLine("\n--- DELETE ---");

bool deleted = service.DeleteEmployee(3);

Console.WriteLine($"Employee deleted: {deleted}");

var deletedEmployee = service.GetEmployee(3);

Console.WriteLine($"Employee exists: {deletedEmployee != null}");

Console.WriteLine("\n--- NEGATIVE CASES ---");

Console.WriteLine(service.UpdateEmployee(99, "Developer"));
Console.WriteLine(service.DeleteEmployee(99));
Console.WriteLine(service.DeactivateEmployee(99));
Console.WriteLine(service.ActivateEmployee(99));

Console.WriteLine("\n--- FINAL EMPLOYEE LIST ---");

foreach (var currentEmployee in service.GetAllEmployees())
{
    Console.WriteLine(
        $"Id: {currentEmployee.Id} | " +
        $"Name: {currentEmployee.Name} | " +
        $"Position: {currentEmployee.Position} | " +
        $"Active: {currentEmployee.IsActive}"
    );
}