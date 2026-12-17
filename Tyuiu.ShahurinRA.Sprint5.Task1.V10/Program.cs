using Tyuiu.ShahurinRA.Sprint5.Task1.V10.Lib;
using System.Globalization;
namespace Tyuiu.ShahurinRA.Sprint5.Task1.V10;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #5 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5 | Задание 1 | Вариант 10".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        string outputPath = new DataService().SaveToFileTextData(-5, 5);
        Console.WriteLine(File.ReadAllText(outputPath));
        Console.WriteLine("Файл: " + outputPath);
    }
}
