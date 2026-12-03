using Microsoft.EntityFrameworkCore;
using MSL.Data;
using MSL.Errors;
using MSL.Models;
using MSL.Security;

namespace MSL.Services;

public sealed class AuthenticationService(DatabaseContext db)
{
    public Employee Authenticate(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            throw new AuthenticationFailedException();

        var employee = db.Employees
            .Include(x => x.Department)
            .AsNoTracking()
            .SingleOrDefault(x => x.Login == login.Trim() && x.IsActive);

        if (employee is null || !PasswordHasher.Verify(password, employee.PasswordHash, employee.PasswordSalt))
            throw new AuthenticationFailedException();

        return employee;
    }
}
