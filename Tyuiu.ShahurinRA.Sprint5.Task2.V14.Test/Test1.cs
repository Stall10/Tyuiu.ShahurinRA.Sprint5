using Tyuiu.ShahurinRA.Sprint5.Task2.V14.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task2.V14.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        int[,] matrix = { { -3, -6, -3 }, { 6, 8, 3 }, { -6, -5, 5 } };
        string path = new DataService().SaveToFileTextData(matrix);
        CollectionAssert.AreEqual(new[] { "0;0;0", "1;1;1", "0;0;1" }, File.ReadAllLines(path));
    }
}
