using dotnet_entry_assessment;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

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

    public static void AddTask(List <TaskItem> taskList) {
        String taskName;
        String input;
        DateTime deadLine;
        Console.WriteLine("Введите название задачи");
        taskName = Console.ReadLine();
        do
        {
            Console.WriteLine("Введите срок задачи в формате ДДММГГ");
            input = Console.ReadLine();
        }
        while (DateTime.TryParse(input, out deadLine));
        taskList.Add(new TaskItem(taskName, deadLine));

    }
    public static void FinishTask(List<TaskItem> taskList) {
        Console.WriteLine("Введите название задачи, которую хотите завершить:");
        String input = Console.ReadLine();
        var finishedTask = taskList.FirstOrDefault(x => x.Name == input);
        if (finishedTask is null)
        {
            Console.WriteLine("Нет задачи с таким названием");
            return;
        }
        finishedTask.Status = Status.Done;
    }
    public static void ShowAllTask(List<TaskItem> taskList)
    {
        Console.WriteLine("Список задачь ниже (Название задачи, статус, дедлайн)");
        foreach (var task in taskList)
        {
            Console.WriteLine("Название задачи: {0}, Статус: {1}, Дедлайн: {2}",task.Name,task.Status,task.Deadline);
        }
        Console.ReadKey();
    }
    public static void ShowExpiredTaskTask(List<TaskItem> taskList) {
        Console.WriteLine("Список просроченных задачь ниже (Название задачи, статус, дедлайн)");
        foreach (var task in taskList)
        {
            if (task.Deadline <= DateTime.UtcNow)
            Console.WriteLine("Название задачи: {0}, Статус: {1}, Дедлайн: {2}", task.Name, task.Status, task.Deadline);
        }
        Console.ReadKey();
    }
    public static void SaveTasksToJson(List<TaskItem> taskList) {

        string extPath = "C:\\taskList\\";
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
        File.WriteAllText(Path.Combine(extPath, "tasks.json"), JsonSerializer.Serialize(taskList, options));
        Console.WriteLine("Задачи успешно экспортированы в файл");
    }


    private static void Main(string[] args)
    {
        string path = "C:\\taskList\\tasks.json";
        var json = File.ReadAllText(path);
        List<TaskItem>? taskList = JsonSerializer.Deserialize<List<TaskItem>>(json);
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
                    AddTask(taskList);
                    break;
                case "2":
                    FinishTask(taskList);
                    break;
                case "3":
                    ShowAllTask(taskList);
                    break;
                case "4":
                    ShowExpiredTaskTask(taskList);
                    break;
                case "5":
                    SaveTasksToJson(taskList);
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