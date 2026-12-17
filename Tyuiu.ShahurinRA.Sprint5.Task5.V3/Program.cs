using Tyuiu.ShahurinRA.Sprint5.Task5.V3.Lib;
using System.Globalization;
namespace Tyuiu.ShahurinRA.Sprint5.Task5.V3;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #5 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5 | Задание 5 | Вариант 3".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        string path = CopyInputToTemp("InPutDataFileTask5V3.txt");
        double result = new DataService().LoadFromDataFile(path);
        Console.WriteLine("Сумма целых чисел: " + result.ToString("F1", CultureInfo.InvariantCulture));
    }
    private static string CopyInputToTemp(string fileName)
    {
        string sourcePath = Path.Combine(AppContext.BaseDirectory, fileName);
        string tempPath = Path.Combine(Path.GetTempPath(), fileName);
        File.Copy(sourcePath, tempPath, true);
        return tempPath;
    }
}
