using Tyuiu.ShahurinRA.Sprint5.Task3.V20.Lib;
using System.Globalization;
namespace Tyuiu.ShahurinRA.Sprint5.Task3.V20;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #5 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5 | Задание 3 | Вариант 20".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        string outputPath = new DataService().SaveToFileTextData(3);
        using var stream = File.OpenRead(outputPath);
        using var reader = new BinaryReader(stream);
        Console.WriteLine("Результат: " + reader.ReadDouble().ToString("F3", CultureInfo.InvariantCulture));
        Console.WriteLine("Бинарный файл: " + outputPath);
    }
}
