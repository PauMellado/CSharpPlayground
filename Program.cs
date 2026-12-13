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