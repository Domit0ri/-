using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

class Result
{
    public string Athlete { get; }
    public double Score { get; }

    public Result(string athlete, double score)
    {
        Athlete = athlete;
        Score = score;
    }
}

class Program
{
    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = Console.ReadLine().Trim().Replace(',', '.');
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                return value;
            Console.WriteLine("Введите число.");
        }
    }

    static void Main()
    {
        List<Result> results = new List<Result>(); //новый лист

        Console.WriteLine("Вводите результаты.");
        while (true)
        {
            Console.Write("\nИмя спортсмена: ");
            string name = Console.ReadLine().Trim();
            if (name == "") break; //тормоз

            double score = ReadDouble("Результат: ");
            results.Add(new Result(name, score)); //сохраняем данные
        }

        if (results.Count == 0) //введи
        {
            Console.WriteLine("Нет данных.");
            return;
        }

        //больше = лучше
        var rating = results
            .GroupBy(r => r.Athlete) //обьед зап по имени
            .Select(g => new { Athlete = g.Key, Best = g.Max(r => r.Score) }) //создаем новую записку для группи, ищем лучшего
            .OrderByDescending(x => x.Best) //сорт по убыванию
            .ToList();

        Console.WriteLine("\nРейтинг участников:");
        for (int i = 0; i < rating.Count; i++) //сначала с нуля, потом +1
        {
            Console.WriteLine($"{i + 1}. {rating[i].Athlete} - {rating[i].Best}");
        }
    }
}