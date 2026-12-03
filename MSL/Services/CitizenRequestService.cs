using Microsoft.EntityFrameworkCore;
using MSL.Data;
using MSL.Errors;
using MSL.Models;

namespace MSL.Services;

public sealed class CitizenRequestService(DatabaseContext db)
{
    public int Create(Employee currentUser, string citizenFio, string requestText, int? assignedEmployeeId)
    {
        if (currentUser is null) throw new AccessDeniedException("Для регистрации обращения требуется авторизация.");
        if (string.IsNullOrWhiteSpace(citizenFio) || citizenFio.Length > 160)
            throw new DomainValidationException("Укажите ФИО гражданина (не более 160 символов).");
        if (string.IsNullOrWhiteSpace(requestText) || requestText.Length > 4000)
            throw new DomainValidationException("Текст обращения обязателен и не должен превышать 4000 символов.");

        if (assignedEmployeeId.HasValue)
        {
            var assigneeExists = db.Employees.Any(x => x.Id == assignedEmployeeId.Value &&
                                                       x.IsActive && x.DepartmentId == currentUser.DepartmentId);
            if (!assigneeExists)
                throw new DomainValidationException("Назначенный сотрудник не найден, отключён или относится к другому подразделению.");
        }

        using var transaction = db.Database.BeginTransaction();
        try
        {
            var request = new CitizenRequest
            {
                CitizenFio = citizenFio.Trim(),
                RequestText = requestText.Trim(),
                AssignedEmployeeId = assignedEmployeeId,
                Status = CitizenRequestStatus.New,
                CreatedAtUtc = DateTime.UtcNow
            };
            db.CitizenRequests.Add(request);
            db.SaveChanges();

            // Не записываем в аудит текст обращения и персональные данные гражданина.
            db.AuditLogs.Add(new AuditLog
            {
                EmployeeId = currentUser.Id,
                UserLogin = currentUser.Login,
                ActionTimeUtc = DateTime.UtcNow,
                ActionDescription = $"Создано обращение ID={request.Id}"
            });
            db.SaveChanges();
            transaction.Commit();
            return request.Id;
        }
        catch (DbUpdateException ex)
        {
            transaction.Rollback();
            throw new DataIntegrityException("Не удалось сохранить обращение. Проверьте назначенного сотрудника и данные формы.", ex);
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
