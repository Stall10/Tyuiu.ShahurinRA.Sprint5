using Tyuiu.ShahurinRA.Sprint5.Task1.V10.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task1.V10.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = new DataService().SaveToFileTextData(-5, 5);
        Assert.AreEqual(12, File.ReadAllLines(path).Length);
    }
}
