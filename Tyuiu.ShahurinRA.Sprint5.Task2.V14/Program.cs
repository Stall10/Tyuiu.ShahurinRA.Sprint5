using Tyuiu.ShahurinRA.Sprint5.Task2.V14.Lib;
using System.Globalization;
namespace Tyuiu.ShahurinRA.Sprint5.Task2.V14;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #5 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5 | Задание 2 | Вариант 14".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("Введите 9 целых чисел по три в строке, разделяя значения пробелами или точкой с запятой:");
        int[,] matrix = new int[3, 3];
        for (int row = 0; row < 3; row++)
        {
            int[] values = Console.ReadLine()!.Split(new[] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
            if (values.Length != 3) throw new ArgumentException("Введите ровно три числа в каждой строке.");
            for (int col = 0; col < 3; col++) matrix[row, col] = values[col];
        }
        string outputPath = new DataService().SaveToFileTextData(matrix);
        Console.WriteLine("Результат:");
        Console.WriteLine(File.ReadAllText(outputPath));
        Console.WriteLine("Файл: " + outputPath);
    }
}
