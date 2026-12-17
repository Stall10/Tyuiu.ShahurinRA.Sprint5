using Tyuiu.ShahurinRA.Sprint5.Task6.V29.Lib;
using System.Globalization;
namespace Tyuiu.ShahurinRA.Sprint5.Task6.V29;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #5 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5 | Задание 6 | Вариант 29".PadRight(74) + "*");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        string path = CopyInputToTemp("InPutDataFileTask6V29.txt");
        int count = new DataService().LoadFromDataFile(path);
        Console.WriteLine("Слов длиной 7 символов: " + count);
    }
    private static string CopyInputToTemp(string fileName)
    {
        string sourcePath = Path.Combine(AppContext.BaseDirectory, fileName);
        string tempPath = Path.Combine(Path.GetTempPath(), fileName);
        File.Copy(sourcePath, tempPath, true);
        return tempPath;
    }
}
