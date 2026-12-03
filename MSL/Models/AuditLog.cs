namespace MSL.Models;

public sealed class AuditLog
{
    public int Id { get; set; }
    public DateTime ActionTimeUtc { get; set; } = DateTime.UtcNow;
    public int? EmployeeId { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public string ActionDescription { get; set; } = string.Empty;

    public Employee? Employee { get; set; }
}
