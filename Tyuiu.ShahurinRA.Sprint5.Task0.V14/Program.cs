using Tyuiu.ShahurinRA.Sprint5.Task0.V14.Lib;
using System.Globalization;
namespace Tyuiu.ShahurinRA.Sprint5.Task0.V14;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #5 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5 | Задание 0 | Вариант 14".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        string outputPath = new DataService().SaveToFileTextData(3);
        Console.WriteLine("Результат: " + File.ReadAllText(outputPath));
        Console.WriteLine("Файл: " + outputPath);
    }
}
