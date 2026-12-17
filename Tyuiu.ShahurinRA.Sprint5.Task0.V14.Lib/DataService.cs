using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task0.V14.Lib;
public class DataService : ISprint5Task0V14
{
    public string SaveToFileTextData(int value)
    {
        double result = 4.0 * Math.Pow(value, 3) / (Math.Pow(value, 3) - 1);
        string text = Math.Round(result, 3).ToString("F3", CultureInfo.InvariantCulture);
        string outputPath = Path.Combine(Path.GetTempPath(), "OutPutFileTask0.txt");
        File.WriteAllText(outputPath, text);
        return outputPath;
    }
}
