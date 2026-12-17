using Tyuiu.ShahurinRA.Sprint5.Task4.V13.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task4.V13.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(path, "1.06");
        double result = new DataService().LoadFromDataFile(path);
        Assert.AreEqual(Math.Round(Math.Cos(1.06) + 1.06 * 1.06 / 2, 3), result, 1e-12);
        File.Delete(path);
    }
}
