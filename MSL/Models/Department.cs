namespace MSL.Models;

public sealed class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<ClassifiedDocument> Documents { get; set; } = new List<ClassifiedDocument>();
}
