using MSL.Errors;
using MSL.Models;
using MSL.Services;

namespace MSL.Demos;

public static class DocumentSearchDemo
{
    public static void Run(DocumentSearchService searchService, Employee currentUser)
    {
        Console.WriteLine($"\nПоиск выполняется от имени {currentUser.FullName}. Допуск: {currentUser.ClearanceLevel}.");
        Console.Write("Поисковый запрос по названию документа: ");
        var term = Console.ReadLine() ?? string.Empty;

        try
        {
            var documents = searchService.Search(currentUser, term);
            Console.WriteLine("\n--- ДОСТУПНЫЕ РЕЗУЛЬТАТЫ ---");
            if (documents.Count == 0)
            {
                Console.WriteLine("Документы не найдены или у текущего сотрудника нет допуска к ним.");
                return;
            }

            foreach (var document in documents)
            {
                Console.WriteLine($"[{document.Id}] ({document.SecretLevel}) {document.Title}");
                Console.WriteLine($"Автор: {document.Author.FullName}");
                Console.WriteLine($"Содержание: {document.Content}\n");
            }
        }
        catch (DomainValidationException ex)
        {
            Console.WriteLine($"[ПРОВЕРКА ДАННЫХ] {ex.Message}");
        }
        catch (AccessDeniedException ex)
        {
            Console.WriteLine($"[ДОСТУП ЗАПРЕЩЁН] {ex.Message}");
        }
        catch (Exception)
        {
            Console.WriteLine("[ОШИБКА] Не удалось выполнить поиск. Подробности доступны администратору в журнале приложения.");
        }
    }
}
