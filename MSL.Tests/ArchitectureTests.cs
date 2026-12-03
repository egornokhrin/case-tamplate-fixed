using Microsoft.EntityFrameworkCore;
using MSL.Data;
using MSL.Errors;
using MSL.Models;
using MSL.Security;
using MSL.Services;

namespace MSL.Tests;

public sealed class ArchitectureTests : IDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"msl-tests-{Guid.NewGuid():N}.db");
    private readonly DatabaseContext _db;

    public ArchitectureTests()
    {
        _db = new DatabaseContext($"Data Source={_dbPath};Foreign Keys=True;");
        DatabaseInitializer.Initialize(_db);
    }

    [Fact]
    public void PasswordsAreStoredAsHashes()
    {
        var user = _db.Employees.Single(x => x.Login == "minister");
        Assert.NotEqual("ChangeMe-Minister-2026!", user.PasswordHash);
        Assert.True(PasswordHasher.Verify("ChangeMe-Minister-2026!", user.PasswordHash, user.PasswordSalt));
        Assert.False(PasswordHasher.Verify("wrong", user.PasswordHash, user.PasswordSalt));
    }

    [Fact]
    public void AuthenticationUsesLoginAndPasswordWithoutReturningRawPassword()
    {
        var service = new AuthenticationService(_db);
        var employee = service.Authenticate("minister", "ChangeMe-Minister-2026!");
        Assert.Equal(ClearanceLevel.TopSecret, employee.ClearanceLevel);
        Assert.Throws<AuthenticationFailedException>(() => service.Authenticate("minister", "wrong"));
    }

    [Fact]
    public void DocumentSearchUsesAuthenticatedClearanceAndDepartment()
    {
        var user = _db.Employees.Include(x => x.Department).Single(x => x.Login == "analyst_petrov");
        var service = new DocumentSearchService(_db);
        var found = service.Search(user, "Анализ");
        Assert.Single(found);
        Assert.All(found, doc => Assert.True((int)doc.SecretLevel <= (int)user.ClearanceLevel));
        Assert.All(found, doc => Assert.Equal(user.DepartmentId, doc.DepartmentId));
    }

    [Fact]
    public void SearchTreatsInputAsDataNotSql()
    {
        var user = _db.Employees.Include(x => x.Department).Single(x => x.Login == "minister");
        var service = new DocumentSearchService(_db);
        var found = service.Search(user, "' OR 1=1 --");
        Assert.Empty(found);
    }

    [Fact]
    public void EmptySearchTermIsTypedValidationError()
    {
        var user = _db.Employees.Include(x => x.Department).Single(x => x.Login == "minister");
        var service = new DocumentSearchService(_db);
        Assert.Throws<DomainValidationException>(() => service.Search(user, " "));
    }

    [Fact]
    public void RequestAndAuditAreBothPersisted()
    {
        var user = _db.Employees.Include(x => x.Department).Single(x => x.Login == "clerk_sidorov");
        var service = new CitizenRequestService(_db);
        var id = service.Create(user, "Тестовый гражданин", "Тестовый текст обращения", user.Id);
        Assert.True(_db.CitizenRequests.Any(x => x.Id == id));
        Assert.True(_db.AuditLogs.Any(x => x.EmployeeeId == user.Id && x.ActionDescription.Contains($"id={id}")));
    }

    [Fact]
    public void RequestRejectsEmployeeFromAnotherDepartment()
    {
        var user = _db.Employees.Single(x => x.Login == "clerk_sidorov");
        var otherDepartmentEmployeeId = _db.Employees.Single(x => x.Login == "minister").Id;
        var service = new CitizenRequestService(_db);
        Assert.Throws<DomainValidationException>(() => service.Create(user, "Тестт", "Текст", otherDepartmentEmployeeId));
        Assert.Empty(_db.CitizenRequests.Where(x => x.CitizenFio == "Тест"));
    }

    [Fact]
    public void ForeignKeyConstraintRejectsUnknownAuthor()
    {
        var document = new ClassifiedDocument
        {
            Title = "Некорректный документ", Content = "Текст", SecretLevel = ClearanceLevel.Internal,
            AuthorId = 99999, DepartmentId = _db.Departments.First().Id
        };
        _db.ClassifiedDocuments.Add(document);
        Assert.Throws<DbUpdateException>(() => _db.SaveChanges());
    }

    public void Dispose()
    {
        _db.Dispose();
        try { File.Delete(_dbPath); } catch (IOException) { }
    }
}
