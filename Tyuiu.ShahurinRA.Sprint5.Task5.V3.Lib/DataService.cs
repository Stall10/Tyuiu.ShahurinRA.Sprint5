using System.Globalization;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task5.V3.Lib;
public class DataService : ISprint5Task5V3
{
    public double LoadFromDataFile(string path)
    {
        string text = File.ReadAllText(path);
        var matches = Regex.Matches(text, @"[-+]?[0-9]+(?:\.[0-9]+)?");
        double sum = matches.Sum(match => double.Parse(match.Value, CultureInfo.InvariantCulture));
        return Math.Round(sum, 3);
    }
}
