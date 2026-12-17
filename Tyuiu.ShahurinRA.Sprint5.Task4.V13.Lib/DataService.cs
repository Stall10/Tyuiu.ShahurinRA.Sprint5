using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task4.V13.Lib;
public class DataService : ISprint5Task4V13
{
    public double LoadFromDataFile(string path)
    {
        string text = File.ReadAllText(path).Trim();
        double x = double.Parse(text, CultureInfo.InvariantCulture);
        return Math.Round(Math.Cos(x) + x * x / 2.0, 3);
    }
}
