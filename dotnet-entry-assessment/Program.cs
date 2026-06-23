using System.Collections.Generic;

internal class Program
{
    public static void ConsoleStatistic()
    {
        Console.WriteLine("Введите строку с числами");
        string input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Переданно пустое значение");
            Console.ReadKey();
            return;
        }
        List<string> arr = input.Split(" ").ToList();
        List<int> fin = [];
        List<string> finInCorrect = [];
        int chet = 0;
        foreach (var ele in arr)
        {
            if (int.TryParse(ele, out int correct))
            {
                fin.Add(correct);
                if (correct % 2 == 0)
                    chet++;
            }
            else
            {
                finInCorrect.Add(ele);
            }
        }
        if (fin.Count > 0)
        {
            Console.WriteLine("Кол-во четных чисел = " + chet);
            Console.WriteLine("Максимальное число = " + fin.Max());
            Console.WriteLine("Минимальное число = " + fin.Min());
            Console.WriteLine("Среднее число = " + fin.Average());
            Console.WriteLine("Сумма всех чисел = " + fin.Sum());
        }
        else
        {
            Console.WriteLine("Чисел в запросе нет");
        }
        Console.Write("Массив некорректных значений: ");
        foreach (var ele in finInCorrect)
        {
            Console.Write(ele + " ");
        }
        Console.ReadKey();
    }

    private static void Main(string[] args)
    {

        while (true)
        {
            Console.WriteLine("Введите режим, который хотите выбрать:");
            Console.WriteLine("0 - Запустить консольную статистику");
            Console.WriteLine("1 - Добавить задачу (Каталог задач)");
            Console.WriteLine("2 - Завершить задачу (Каталог задач)");
            Console.WriteLine("3 - Показать все задачи (Каталог задач)");
            Console.WriteLine("4 - Показать просроченные задачи (Каталог задач)");
            Console.WriteLine("5 - Сохранить задачи (Каталог задач)");
            Console.WriteLine("6 - Выйти из приложения");
            string trigger = Console.ReadLine();
            switch (trigger)
            {
                case "0":
                    ConsoleStatistic();
                    break;
                case "1":
                    ConsoleStatistic();
                    break;
                case "2":
                    ConsoleStatistic();
                    break;
                case "3":
                    ConsoleStatistic();
                    break;
                case "4":
                    ConsoleStatistic();
                    break;
                case "5":
                    ConsoleStatistic();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Введено некорретное значение");
                    break;
            }
        }
    }
}