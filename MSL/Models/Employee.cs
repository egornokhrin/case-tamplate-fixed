namespace MSL.Models;

/// <summary>Учётная запись сотрудника. Открытый пароль и паспортные данные в сущности не хранятся.</summary>
public sealed class Employee
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public ClearanceLevel ClearanceLevel { get; set; }
    public bool IsActive { get; set; } = true;

    public Department Department { get; set; } = null!;
    public ICollection<ClassifiedDocument> AuthoredDocuments { get; set; } = new List<ClassifiedDocument>();
    public ICollection<CitizenRequest> AssignedRequests { get; set; } = new List<CitizenRequest>();
    public ICollection<AuditLog> AuditEntries { get; set; } = new List<AuditLog>();
}
