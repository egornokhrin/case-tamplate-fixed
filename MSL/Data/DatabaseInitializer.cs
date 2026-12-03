using Microsoft.EntityFrameworkCore;
using MSL.Models;
using MSL.Security;

namespace MSL.Data;

public static class DatabaseInitializer
{
    public static void Initialize(DatabaseContext db)
    {
        db.Database.EnsureCreated();
        if (db.Employees.Any()) return;

        var departments = new[]
        {
            new Department { Name = "Департамент Специальной Связи" },
            new Department { Name = "Аналитический Департамент" },
            new Department { Name = "Общий Отдел" }
        };
        db.Departments.AddRange(departments);
        db.SaveChanges();

        Employee CreateEmployee(string login, string password, string fullName, Department department, ClearanceLevel level)
        {
            var credentials = PasswordHasher.Hash(password);
            return new Employee
            {
                Login = login,
                PasswordHash = credentials.Hash,
                PasswordSalt = credentials.Salt,
                FullName = fullName,
                DepartmentId = department.Id,
                ClearanceLevel = level,
                IsActive = true
            };
        }

        var employees = new[]
        {
            CreateEmployee("minister", "ChangeMe-Minister-2026!", "Воронов В.В.", departments[0], ClearanceLevel.TopSecret),
            CreateEmployee("analyst_petrov", "ChangeMe-Analyst-2026!", "Петров П.П.", departments[1], ClearanceLevel.Confidential),
            CreateEmployee("clerk_sidorov", "ChangeMe-Clerk-2026!", "Сидоров С.С.", departments[2], ClearanceLevel.Internal)
        };
        db.Employees.AddRange(employees);
        db.SaveChanges();

        db.ClassifiedDocuments.AddRange(
            new ClassifiedDocument
            {
                Title = "Спецификация защищённой связи", Content = "Демонстрационный документ высокого уровня доступа.",
                SecretLevel = ClearanceLevel.TopSecret, AuthorId = employees[0].Id, DepartmentId = departments[0].Id
            },
            new ClassifiedDocument
            {
                Title = "Анализ угроз информационной безопасности", Content = "Демонстрационный аналитический материал.",
                SecretLevel = ClearanceLevel.Confidential, AuthorId = employees[1].Id, DepartmentId = departments[1].Id
            },
            new ClassifiedDocument
            {
                Title = "График дежурств", Content = "Демонстрационный документ общего отдела.",
                SecretLevel = ClearanceLevel.Internal, AuthorId = employees[2].Id, DepartmentId = departments[2].Id
            });

        db.CitizenRequests.Add(new CitizenRequest
        {
            CitizenFio = "Иванов И.И.", RequestText = "Демонстрационное обращение на выдачу справки",
            AssignedEmployeeId = employees[2].Id, Status = CitizenRequestStatus.InProgress
        });
        db.SaveChanges();
    }

    /// <summary>DDL формируется самим EF Core из актуальной модели, поэтому схема документации не расходится с кодом.</summary>
    public static string GetDdl(DatabaseContext db) => db.Database.GenerateCreateScript();
}
