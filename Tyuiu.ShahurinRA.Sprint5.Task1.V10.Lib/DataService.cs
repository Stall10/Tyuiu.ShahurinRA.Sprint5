using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task1.V10.Lib;
public class DataService : ISprint5Task1V10
{
    public string SaveToFileTextData(int startValue, int stopValue)
    {
        var rows = new List<string> { "x\tF(x)" };
        for (int x = startValue; x <= stopValue; x++)
        {
            double denominator = 2 * x - 1;
            double value = denominator == 0 ? 0 : (2 * Math.Cos(x) + 2) / denominator + Math.Cos(x) - 5 * x + 3;
            rows.Add(x.ToString(CultureInfo.InvariantCulture) + "\t" + Math.Round(value, 2).ToString("F2", CultureInfo.InvariantCulture));
        }
        string outputPath = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
        File.WriteAllLines(outputPath, rows);
        return outputPath;
    }
}
