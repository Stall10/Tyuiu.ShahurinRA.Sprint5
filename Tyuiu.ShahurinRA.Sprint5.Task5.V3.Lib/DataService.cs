using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task5.V3.Lib;
public class DataService : ISprint5Task5V3
{
    public double LoadFromDataFile(string path)
    {
        string text = File.ReadAllText(path);
        int sum = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Where(token => int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            .Sum(token => int.Parse(token, CultureInfo.InvariantCulture));
        return sum;
    }
}
