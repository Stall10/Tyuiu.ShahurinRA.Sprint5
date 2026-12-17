using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task2.V14.Lib;
public class DataService : ISprint5Task2V14
{
    public string SaveToFileTextData(int[,] matrix)
    {
        int[,] result = (int[,])matrix.Clone();
        for (int row = 0; row < result.GetLength(0); row++)
            for (int col = 0; col < result.GetLength(1); col++)
                if (result[row, col] > 0) result[row, col] = 1; else if (result[row, col] < 0) result[row, col] = 0;
        string[] lines = Enumerable.Range(0, result.GetLength(0)).Select(row => string.Join(";", Enumerable.Range(0, result.GetLength(1)).Select(col => result[row, col]))).ToArray();
        string outputPath = Path.Combine(Path.GetTempPath(), "OutputFileTask2.csv");
        File.WriteAllLines(outputPath, lines);
        return outputPath;
    }
}
