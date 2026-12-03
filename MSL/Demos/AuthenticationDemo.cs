using MSL.Errors;
using MSL.Models;
using MSL.Services;

namespace MSL.Demos;

public static class AuthenticationDemo
{
    public static Employee? Run(AuthenticationService authenticationService)
    {
        Console.Write("\nЛогин сотрудника: ");
        var login = Console.ReadLine() ?? string.Empty;
        Console.Write("Пароль: ");
        var password = ReadPassword();

        try
        {
            var employee = authenticationService.Authenticate(login, password);
            Console.WriteLine($"\n[АВТОРИЗОВАН] {employee.FullName}");
            Console.WriteLine($"Подразделение: {employee.Department.Name} | Допуск: {employee.ClearanceLevel}");
            return employee;
        }
        catch (AuthenticationFailedException ex)
        {
            Console.WriteLine($"\n[ОТКАЗ] {ex.Message}");
            return null;
        }
        finally
        {
            // Сокращаем время жизни ссылки на пароль в памяти приложения.
            password = string.Empty;
        }
    }

    private static string ReadPassword()
    {
        var result = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace && result.Length > 0)
            {
                result.Length--;
                Console.Write("\b \b");
                continue;
            }
            if (!char.IsControl(key.KeyChar))
            {
                result.Append(key.KeyChar);
                Console.Write('*');
            }
        }
        Console.WriteLine();
        return result.ToString();
    }
}
