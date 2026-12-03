namespace MSL.Models;

public sealed class ClassifiedDocument
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public ClearanceLevel SecretLevel { get; set; }
    public int AuthorId { get; set; }
    public int DepartmentId  { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Employee Author { get; set; } = null!
    public Department Department { get; set; } = null!;
}
