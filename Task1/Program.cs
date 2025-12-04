using TaskOne;
using System;
using System.Text;

Console.WriteLine("Введите исходную строку :");
string? original_string = Console.ReadLine();
try
{
    string compressed_string = Compressor.Compress(original_string);
    Console.WriteLine(compressed_string);
    Console.WriteLine(Compressor.Decompress(compressed_string));
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(ex.Message);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
catch (FormatException ex)
{
    Console.WriteLine(ex.Message);
}
Compressor.RunTests();
Console.ReadLine();

namespace TaskOne
{
    public static class Compressor
    {
        private static bool IsValidChar(char c) => c >= 'a' && c <= 'z'; //Проверка на регистр латинской буквы
        public static string Compress(string? input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Входная строка не может быть null");

            if (input.Length == 0)
                return string.Empty;

            for (int i = 0; i < input.Length; i++)
            {
                if (!IsValidChar(input[i]))
                {
                    throw new ArgumentException(
                        $"Недопустимый символ '{input[i]}' в позиции {i}. \n" +
                        "Допускаются только маленькие латинские буквы (a-z).",
                        nameof(input));
                }

            }


            var result = new StringBuilder();
            int count = 1;
            for (int i = 0; i < input.Length; i++)
            {
                if (i + 1 < input.Length && input[i] == input[i + 1])// Если следующий символ совпадает с текущим, увеличиваем счетчик
                {
                    count++;
                }
                else
                {
                    result.Append(input[i]);// Добавляем символ в результат

                    if (count > 1)
                    {
                        result.Append(count);// Добавляем количество, если больше 1
                    }

                    count = 1;//Сбрасываем счетчик 
                }
            }

            return result.ToString();
        }

      
        public static string Decompress(string? compressed)
        {
            if (compressed == null)
                throw new ArgumentNullException(nameof(compressed), "Сжатая строка не может быть null");

            if (compressed.Length == 0)
                return string.Empty;

            var result = new StringBuilder();
            int i = 0;

            while (i < compressed.Length)
            {
                if (!IsValidChar(compressed[i]))
                {
                    throw new ArgumentException(
                        $"Ожидается маленькая латинская буква в позиции {i}, но получен '{compressed[i]}'",
                        nameof(compressed));
                }

                char currentChar = compressed[i];
                i++;
                if (i < compressed.Length && char.IsDigit(compressed[i]))  // Проверяем, есть ли после буквы число
                {
                    var builder = new StringBuilder();
                    if (compressed[i] == '0' )
                    {
                        throw new FormatException(
                            $"Число не может начинаться с 0 или 1");
                    }
                    while (i < compressed.Length && char.IsDigit(compressed[i]))//Собираем число
                    {
                        builder.Append(compressed[i]);
                        i++;
                    }
                    if (!int.TryParse(builder.ToString(), out int count) || count <= 1)//Парсим число
                    {
                        throw new FormatException(
                            $"Некорректное количество повторений '{builder}' для символа '{currentChar}'. " +
                            "Ожидается положительное целое число.");
                    }


                    result.Append(currentChar, count); // Добавляем символ count раз
                }
                else
                {
                    result.Append(currentChar); // Если числа нет, добавляем символ один раз
                }
            }

            return result.ToString();
        }
  
        public static void RunTests()
        {

            var testCases = new Dictionary<string, string>
            {
                { "aaabbcccddeaa", "a3b2c3d2ea2" },          
                { "abc", "abc" },                        
                { "aaaaa", "a5" },                      
                { "a", "a" },                          
                { "", "" },                                      
                { "zzzzzzzzzz", "z10" },                
                { "dasdasdsadas", "dasdasdsadas" } 
            };

            bool allTestsPassed = true;

            foreach (var testCase in testCases)
            {
                try
                {
                    string original = testCase.Key;
                    string expectedCompressed = testCase.Value;
                    string compressed = Compress(original);
                    bool compressionOk = compressed == expectedCompressed;
                    bool decompressionOk = true;
                    if (original.Length > 0)
                    {
                        string decompressed = Decompress(compressed);
                        decompressionOk = decompressed == original;
                    }

                    if (compressionOk && decompressionOk)
                    {
                        Console.WriteLine($"Совпало: {original} - {compressed}");
                    }
                    else
                    {
                        Console.WriteLine($"{original}");
                        if (!compressionOk)
                            Console.WriteLine($"Ожидалось: {expectedCompressed}, получено: {compressed}");
                        if (!decompressionOk)
                            Console.WriteLine($"Распаковка не соответствует оригиналу");
                        allTestsPassed = false;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при обработке {testCase.Key}: {ex.Message}");
                    allTestsPassed = false;
                }
            }

            TestErrorHandling();

            if (allTestsPassed)
            {
                Console.WriteLine("Все тесты пройдены успешно");
            }
            else
            {
                Console.WriteLine("Некоторые тесты не пройдены");
            }
        }

        private static void TestErrorHandling()
        {
            string?[] invalidInputs = ["aA", "123", "a b", "куку",null];

            foreach (var input in invalidInputs)
            {
                try
                {
                    Compress(input);
                    Console.WriteLine($"Ожидалась ошибка для {input}, но ее не было");
                }
                catch (ArgumentException)
                {
                    Console.WriteLine($"Корректно обработана ошибка для {input}");
                }
            }

            string?[] invalidCompressed = ["a1b", "2a", "ab0c", "a-1", "a999999999999999999999",null];

            foreach (var input in invalidCompressed)
            {
                try
                {
                    Decompress(input);
                    Console.WriteLine($"Ожидалась ошибка для сжатой строки {input}, но ее не было");
                }
                catch (ArgumentException)
                {
                    Console.WriteLine($"Корректно обработана ошибка для сжатой строки {input}");
                }
                catch (FormatException)
                {
                    Console.WriteLine($"Корректно обработана ошибка для сжатой строки {input}");
                }
            }
        }
    }

}
