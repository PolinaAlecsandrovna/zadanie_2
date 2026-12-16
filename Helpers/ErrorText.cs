using System.IO;
using System.Net.Sockets;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ProdLogMinimal;

public static class ErrorText
{
    public static string Describe(Exception exception)
    {
        if (Find<PostgresException>(exception) is { } postgres)
            return DescribePostgres(postgres);

        if (Find<NpgsqlException>(exception) is not null || Find<SocketException>(exception) is not null)
            return "Не удалось подключиться к PostgreSQL. Проверьте, что сервер запущен, а логин и пароль в строке подключения указаны верно.";

        if (Find<DbUpdateException>(exception) is not null)
            return "Не удалось сохранить изменения. Проверьте обязательные поля и связи между записями.";

        var message = exception.Message;
        return HasCyrillic(message)
            ? message
            : "Не удалось выполнить операцию. Подробности записаны в журнал ошибок.";
    }

    private static string DescribePostgres(PostgresException exception) => exception.SqlState switch
    {
        "23505" => "Такая запись уже существует. Проверьте уникальные поля: артикул, код, ИНН или логин.",
        "23503" => "Нельзя выполнить операцию: запись связана с другими данными.",
        "23502" => "Не заполнено обязательное поле.",
        "23514" => "Значение не прошло проверку ограничения базы данных.",
        "22001" => "Слишком длинное значение для поля.",
        "22P02" => "Некорректный формат значения.",
        "28P01" => "Неверный пароль пользователя PostgreSQL.",
        "3D000" => "База данных не найдена.",
        "42P01" => "Таблица не найдена. Удалите базу prodlog_minimal и запустите приложение заново.",
        "40001" or "40P01" => "Конфликт одновременного изменения данных. Повторите попытку.",
        _ => $"Ошибка базы данных (код {exception.SqlState}). Подробности записаны в журнал ошибок."
    };

    private static T? Find<T>(Exception exception) where T : Exception
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is T match)
                return match;
        }
        return null;
    }

    private static bool HasCyrillic(string text) => text.Any(character => character is >= 'А' and <= 'я' or 'Ё' or 'ё');
}

public static class ErrorLog
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ProdLogMinimal");

    public static void Write(Exception exception)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.AppendAllText(Path.Combine(Folder, "error.log"),
                $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {exception}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // журнал недоступен — сообщение пользователю всё равно будет показано
        }
    }
}
