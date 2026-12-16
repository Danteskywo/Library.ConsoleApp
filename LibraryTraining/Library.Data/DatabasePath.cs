namespace Library.Data;

/// <summary>

/// Определяет абсолютный путь к файлу library.db в папке Library.ConsoleApp.

/// Единая точка правды для фабрики миграций и для приложения.

/// </summary>

// EXPLAIN: dotnet ef и dotnet run могут запускаться из разных папок.

// Чтобы оба указали на один и тот же файл, ищем корень решения (.sln)

// и от него строим путь до Library.ConsoleApp/library.db.

// TERM: Корень решения — папка, где лежит файл .sln.

public static class DatabasePath

{

    /// <summary>Возвращает абсолютный путь к файлу БД.</summary>

    public static string Resolve()

    {

        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory is not null && !directory.GetFiles("*.sln").Any())

        {

            directory = directory.Parent;

        }

        var solutionRoot = directory?.FullName ?? Directory.GetCurrentDirectory();

        return Path.Combine(solutionRoot, "Library.ConsoleApp", "library.db");

    }

}

