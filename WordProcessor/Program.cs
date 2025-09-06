
internal class Program
{
    const string DictPath = "./dict";
    const string DictExt = "*.lst";
    private static void Main(string[] args)
    {
        var words = LoadWordFromFiles();

        Console.Write("Введите символы (например АБВ):");
        string? charsInput = Console.ReadLine();

        while (true)
        {            
            Console.Write("Введите маску (например .Б.):");
            string maskInput = Console.ReadLine();

            Console.Write("Показывать все варианты(0) или только совпавшие со словарем (1):");
            string variant = Console.ReadLine();
            variant ??= "0";

            if(charsInput == null || maskInput == null)
            {
                Console.WriteLine("Завершаем...");
                return;
            }

            var strOut = GenerateString(charsInput, maskInput);

            if (strOut.Count > 0)
            {
                Console.WriteLine("Результат:");
                foreach (var s in strOut.OrderBy(x => x))
                {
                    string flag = words.Contains(s) ? "1" : "0";
                    if (flag == "0" && variant != "0")
                        continue;
                    Console.WriteLine($"{s} - {flag}");
                }
            }
            else
            {
                Console.WriteLine("Нет вариантов для заданных данных.");
            }

            Console.Write("Если хотите завершить введите Q:");
            if (Console.ReadKey().Key == ConsoleKey.Q)
                break;
            Console.WriteLine(Environment.NewLine);
        }

        Console.WriteLine("Done");
    }

    private static ICollection<string> GenerateString(string charsInput, string maskInput)
    {
        var chars = charsInput.ToArray();

        // Проверяем, что все фиксированные символы маски есть в chars
        var fixedChars = maskInput.Where(x => x != '.').Distinct().ToArray();
        foreach (var cf in fixedChars)
        {
            if (!chars.Contains(cf))
            {
                Console.WriteLine($"Фиксированный символ '{cf}' из маски отсутствует в наборе символов.");
                return new List<string>();
            }
        }

        var dotsCount = maskInput.Count(c => c == '.');

        // Подсчёт количества фиксированных символов в маске
        var fixedCharsCount = fixedChars.ToDictionary(
            c => c,
            c => maskInput.Count(ch => ch == c)
        );

        // Формируем список доступных символов для заполнения точек
        var availableChars = chars.ToList();

        // Убираем фиксированные символы из availableChars столько раз, сколько они встречаются в маске
        foreach (var kvp in fixedCharsCount)
        {
            for (int i = 0; i < kvp.Value; i++)
            {
                availableChars.Remove(kvp.Key);
            }
        }

        var results = new List<string>();

        // Генерируем все перестановки длины dotsCount из availableChars без повторений
        var permutations = GetPermutations(availableChars, dotsCount);

        foreach (var perm in permutations)
        {
            var candidate = new List<string>();
            int permIndex = 0;
            var permArray = perm.ToArray();

            foreach (var ch in maskInput)
            {
                if (ch == '.')
                    candidate.Add(permArray[permIndex++].ToString());
                else
                    candidate.Add(ch.ToString());
            }
            results.Add(string.Concat(candidate));
        }

        return results;
    }

    private static IEnumerable<IEnumerable<T>> GetPermutations<T>(IList<T> list, int length)
    {
        var used = new bool[list.Count];
        var result = new T[length];

        IEnumerable<IEnumerable<T>> Permute(int depth)
        {
            if (depth == length)
            {
                yield return result.ToArray();
                yield break;
            }

            for (int i = 0; i < list.Count; i++)
            {
                if (used[i]) continue;

                used[i] = true;
                result[depth] = list[i];

                foreach (var perm in Permute(depth + 1))
                    yield return perm;

                used[i] = false;
            }
        }

        return Permute(0);
    }

    private static ICollection<string> LoadWordFromFiles()
    {
        var words = new HashSet<string>();

        if(!Directory.Exists(DictPath))
        {
            Console.WriteLine("Директория {} не обнаружена. Загрузка отменена.");
            return words;
        }

        foreach (var file in Directory.GetFiles(DictPath, DictExt))
        {
            Console.WriteLine($"Загрузка файла: {file}");
            foreach (var item in File.ReadAllLines(file))
                words.Add(item);
        }
        Console.WriteLine($"Загружено {words.Count} уникальных слов.");
        return words;
    }

}