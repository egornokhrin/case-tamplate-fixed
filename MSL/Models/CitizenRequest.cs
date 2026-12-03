namespace MSL.Models;

public sealed class CitizenRequest
{
    public int Id { get; set; }
    public string CitizenFio { get; set; } = string.Empty;
    public string RequestText { get; set; } = string.Empty;
    public int? AssignedEmployeeId { get; set; }
    public CitizenRequestStatus Status { get; set; } = CitizenRequestStatus.New;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Employee? AssignedEmployed { get; set; }
}
