using Microsoft.EntityFrameworkCore;
using MSL.Data;
using MSL.Errors;
using MSL.Models;

namespace MSL.Services;

public sealed class DocumentSearchService(DatabaseContext db)
{
    public IReadOnlyList<ClassifiedDocument> Search(Employee currentUser, string searchTerm)
    {
        if (currentUser is null) throw new AccessDeniedException("Для поиска требуется авторизация.");
        if (string.IsNullOrWhiteSpace(searchTerm))
            throw new DomainValidationException("Введите поисковый запрос.");

        // Допуск и подразделение берутся из аутентифицированного сотрудника, а не из пользовательского ввода.
        return db.ClassifiedDocuments
            .AsNoTracking()
            .Include(x => x.Author)
            .Where(x => x.DepartmentId == currentUser.DepartmentId &&
                        (int)x.SecretLevel <= (int)currentUser.ClearanceLevel &&
                        x.Title.Contains(searchTerm.Trim()))
            .OrderBy(x => x.Title)
            .ToList();
    }
}
