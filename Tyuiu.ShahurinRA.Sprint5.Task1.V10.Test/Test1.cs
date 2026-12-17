using Tyuiu.ShahurinRA.Sprint5.Task1.V10.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task1.V10.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = new DataService().SaveToFileTextData(-5, 5);
        CollectionAssert.AreEqual(
            new[] { "28,05", "22,27", "17,01", "12,35", "7,51", "0", "1,62", "-7,03", "-12,99", "-17,55", "-21,43" },
            File.ReadAllLines(path));
    }
}
