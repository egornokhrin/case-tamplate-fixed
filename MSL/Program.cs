using MSL.Data;
using MSL.Demos;
using MSL.Models;
using MSL.Services;

namespace MSL;

internal static class Program
{
    private static void Main(string[] args)
    {
        using var db = new DatabaseContext();
        try
        {
            DatabaseInitializer.Initialize(db);
        }
        catch (Exception)
        {
            Console.WriteLine("Не удалось инициализировать базу данных. Проверьте права на папку приложения.");
            return;
        }

        var authentication = new AuthenticationService(db);
        var search = new DocumentSearchService(db);
        var requests = new CitizenRequestService(db);
        Employee? currentUser = null;

        while (true)
        {
            Console.WriteLine("\n=== АИС ВЕДОМСТВЕННОГО КОНТРОЛЯ И ДОКУМЕНТООБОРОТА ===");
            Console.WriteLine(currentUser is null
                ? "Текущий пользователь: не авторизован"
                : $"Текущий пользователь: {currentUser.Login} ({currentUser.ClearanceLevel})");
            Console.WriteLine("1. Аутентификация сотрудника");
            Console.WriteLine("2. Поиск документов по уровню допуска");
            Console.WriteLine("3. Регистрация обращения и аудит");
            Console.WriteLine("4. Получить DDL текущей модели EF Core");
            Console.WriteLine("5. Завершить сеанс");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите раздел: ");

            switch (Console.ReadLine())
            {
                case "1":
                    currentUser = AuthenticationDemo.Run(authentication);
                    break;
                case "2":
                    if (currentUser is null) RequireLogin();
                    else DocumentSearchDemo.Run(search, currentUser);
                    break;
                case "3":
                    if (currentUser is null) RequireLogin();
                    else CitizenServiceDemo.Run(requests, currentUser);
                    break;
                case "4":
                    Console.WriteLine(DatabaseInitializer.GetDdl(db));
                    break;
                case "5":
                    currentUser = null;
                    Console.WriteLine("Сеанс завершён.");
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }
        }
    }

    private static void RequireLogin() => Console.WriteLine("Сначала выполните вход в систему.");
}
