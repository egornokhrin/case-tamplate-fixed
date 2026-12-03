using MSL.Errors;
using MSL.Models;
using MSL.Services;

namespace MSL.Demos;

public static class CitizenServiceDemo
{
    public static void Run(CitizenRequestService requestService, Employee currentUser)
    {
        Console.Write("\nФИО гражданина: ");
        var fio = Console.ReadLine() ?? string.Empty;
        Console.Write("Суть обращения: ");
        var requestText = Console.ReadLine() ?? string.Empty;
        Console.Write("Назначить сотрудника этого подразделения (ID, Enter — не назначать): ");
        var assignedInput = Console.ReadLine();

        int? assignedEmployeeId = null;
        if (!string.IsNullOrWhiteSpace(assignedInput))
        {
            if (!int.TryParse(assignedInput, out var parsedId) || parsedId <= 0)
            {
                Console.WriteLine("[ОТКАЗ] ID сотрудника должен быть положительным целым числом.");
                return;
            }
            assignedEmployeeId = parsedId;
        }

        try
        {
            var requestId = requestService.Create(currentUser, fio, requestText, assignedEmployeeId);
            Console.WriteLine($"[УСПЕХ] Обращение №{requestId} зарегистрировано вместе с записью аудита.");
        }
        catch (DomainValidationException ex)
        {
            Console.WriteLine($"[ПРОВЕРКА ДАННЫХ] {ex.Message}");
        }
        catch (DataIntegrityException ex)
        {
            Console.WriteLine($"[ОШИБКА ДАННЫХ] {ex.Message}");
        }
        catch (Exception)
        {
            Console.WriteLine("[ОШИБКА] Не удалось зарегистрировать обращение. Внутренние детали не отображаются пользователю.");
        }
    }
}
