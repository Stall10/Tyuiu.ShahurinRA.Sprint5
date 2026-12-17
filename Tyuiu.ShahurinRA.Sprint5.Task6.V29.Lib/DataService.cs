using System.Globalization;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.ShahurinRA.Sprint5.Task6.V29.Lib;
public class DataService : ISprint5Task6V29
{
    public int LoadFromDataFile(string path)
    {
        string text = File.ReadAllText(path);
        return Regex.Matches(text, @"[\p{L}\p{N}_]+").Count(match => match.Length == 7);
    }
}
