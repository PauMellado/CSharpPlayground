using System.Security.Cryptography.X509Certificates;

namespace CSharpPlayground.Models;

public class Employee
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public string Position { get; private set; }
    public bool IsActive { get; private set; }

    public Employee(int id, string name, string position)
    {
        Id = id;
        Name = name;
        Position = position;
        IsActive = true;
    }
    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
    public void ChangePosition(string newPosition)
    {
        Position = newPosition;
    }
}
