class Program
{
    static void Main(string[] args)
    {
        // Словарь для замены английских букв на русские аналоги (транслитерация)
        // Это базовый набор; можно расширить по необходимости
        Dictionary<char, char> transliteration = new Dictionary<char, char>()
        {
            {'A', 'А'}, {'B', 'В'}, {'C', 'С'}, {'D', 'Д'}, {'E', 'Е'},
            {'F', 'Ф'}, {'G', 'Г'}, {'H', 'Н'}, {'I', 'И'}, {'J', 'Ж'},
            {'K', 'К'}, {'L', 'Л'}, {'M', 'М'}, {'N', 'Н'}, {'O', 'О'},
            {'P', 'Р'}, {'Q', 'К'}, {'R', 'Р'}, {'S', 'С'}, {'T', 'Т'},
            {'U', 'У'}, {'V', 'В'}, {'W', 'В'}, {'X', 'Х'}, {'Y', 'У'},
            {'Z', 'З'},
            {'a', 'а'}, {'b', 'в'}, {'c', 'с'}, {'d', 'д'}, {'e', 'е'},
            {'f', 'ф'}, {'g', 'г'}, {'h', 'н'}, {'i', 'и'}, {'j', 'ж'},
            {'k', 'к'}, {'l', 'л'}, {'m', 'м'}, {'n', 'н'}, {'o', 'о'},
            {'p', 'р'}, {'q', 'к'}, {'r', 'р'}, {'s', 'с'}, {'t', 'т'},
            {'u', 'у'}, {'v', 'в'}, {'w', 'в'}, {'x', 'х'}, {'y', 'у'},
            {'z', 'з'}
        };

        // Запрос путей к файлам
        Console.Write("Введите путь к входному файлу: ");
        string inputFilePath = Console.ReadLine();

        Console.Write("Введите путь к выходному файлу: ");
        string outputFilePath = Console.ReadLine();

        try
        {
            // Чтение всех строк из входного файла
            string[] lines = File.ReadAllLines(inputFilePath);

            // Множество для хранения уникальных строк после замены
            HashSet<string> uniqueLines = new HashSet<string>();

            // Обработка каждой строки
            foreach (string line in lines)
            {
                // Замена английских букв на русские
                string transformedLine = new string(line.Select(c => transliteration.ContainsKey(c) ? transliteration[c] : c).ToArray());

                // Добавление в множество (автоматически удаляет дубликаты)
                uniqueLines.Add(transformedLine);

                // Если строка содержит Ё или ё, добавить версию с заменой на Е/е
                if (transformedLine.Contains('Ё') || transformedLine.Contains('ё'))
                {
                    string versionWithoutYo = transformedLine.Replace('Ё', 'Е').Replace('ё', 'е');
                    uniqueLines.Add(versionWithoutYo);
                }
            }

            // Запись уникальных строк в выходной файл
            File.WriteAllLines(outputFilePath, uniqueLines);

            Console.WriteLine("Обработка завершена. Уникальные строки сохранены в файл: " + outputFilePath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Ошибка: Входной файл не найден.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}
