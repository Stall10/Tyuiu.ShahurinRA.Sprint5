using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task7.V22.Lib;
public class DataService : ISprint5Task7V22
{
    public string LoadDataAndSave(string path)
    {
        string text = File.ReadAllText(path);
        string transformed = new string(text.Select(ch => char.IsPunctuation(ch) ? '#' : ch).ToArray());
        string outputPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V22.txt");
        File.WriteAllText(outputPath, transformed);
        return outputPath;
    }
}
