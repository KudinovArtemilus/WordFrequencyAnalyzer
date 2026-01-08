using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Чтение текста
        string text = File.ReadAllText("Data/input.txt");

        // Разделение текста на слова и фильтр
        string[] words = text
            .Split(new[] { ' ', '\n', '\r', '\t', ',', '.', '!', '?', ';', ':', '-', '\"', '«', '»' },
                   StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.ToLower())
            .Where(w => w.All(char.IsLetter)) // фильтр: только буквы
            .ToArray();

        Console.WriteLine($"Всего слов после фильтра: {words.Length}");

        // Подсчёт количества повторений слов
        var wordCount = new Dictionary<string, int>();
        foreach (var word in words)
        {
            if (wordCount.ContainsKey(word))
                wordCount[word]++;
            else
                wordCount[word] = 1;
        }

        Console.WriteLine($"Уникальных слов после фильтра: {wordCount.Count}");

        // Топ-10 самых частых слов
        var top10 = wordCount
            .OrderByDescending(kvp => kvp.Value)
            .Take(10);

        Console.WriteLine("\nТоп-10 слов:");
        foreach (var kvp in top10)
        {
            Console.WriteLine($"{kvp.Key} — {kvp.Value} раз");
        }

        Console.ReadLine();
    }
}
