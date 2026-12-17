using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task3.V20.Lib;
public class DataService : ISprint5Task3V20
{
    public string SaveToFileTextData(int value)
    {
        double result = value / Math.Sqrt(value * value + value);
        double rounded = Math.Round(result, 3);
        string outputPath = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");
        using (var stream = File.Create(outputPath))
        using (var writer = new BinaryWriter(stream)) writer.Write(rounded);
        return outputPath;
    }
}
