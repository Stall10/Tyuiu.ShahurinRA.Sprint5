using Tyuiu.ShahurinRA.Sprint5.Task7.V22.Lib;
using System.Globalization;
namespace Tyuiu.ShahurinRA.Sprint5.Task7.V22;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #5 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5 | Задание 7 | Вариант 22".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        string inputPath = CopyInputToTemp("InPutDataFileTask7V22.txt");
        string outputPath = new DataService().LoadDataAndSave(inputPath);
        Console.WriteLine(File.ReadAllText(outputPath));
        Console.WriteLine("Файл: " + outputPath);
    }
    private static string CopyInputToTemp(string fileName)
    {
        string sourcePath = Path.Combine(AppContext.BaseDirectory, fileName);
        string tempPath = Path.Combine(Path.GetTempPath(), fileName);
        File.Copy(sourcePath, tempPath, true);
        return tempPath;
    }
}
