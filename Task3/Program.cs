using Task3.Services;


string inputFile = "test.log";
string testContent = @"10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'
2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'
10.03.2025 15:14:52.123 WARNING Предупреждение
Пустая строка";

File.WriteAllText(inputFile, testContent);

string outputFile = args.Length > 1 ? args[1] : "standardized.log";
string problemsFile = "problems.txt";

if (!File.Exists(inputFile))
{
    Console.WriteLine($"Input file '{inputFile}' not found.");
    return;
}

try
{
    var processor = new LogProcessor();
    var stats = processor.ProcessFile(inputFile, outputFile, problemsFile);

    Console.WriteLine($"Успешно обработано: {stats.ProcessedCount} записей");
    Console.WriteLine($"Проблемных записей: {stats.ProblemsCount} записей");
    Console.WriteLine($"Выходной файл: {outputFile}");
    Console.WriteLine($"Проблемный файл: {problemsFile}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
}