using System.Collections.Generic;

void ConsoleStatistic (String input)
{
    if (String.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Переданно пустое значение");
        Console.ReadKey();
        return;
    }
    List<String> arr = input.Split(" ").ToList();
    List<Int32> fin = [];
    List<String> finInCorrect = [];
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

Console.WriteLine("Введите строку с числами");
ConsoleStatistic(Console.ReadLine());
