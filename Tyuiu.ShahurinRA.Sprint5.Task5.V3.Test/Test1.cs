using Tyuiu.ShahurinRA.Sprint5.Task5.V3.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task5.V3.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(path, "1 2.125 -3 4.5 10");
        Assert.AreEqual(8.0, new DataService().LoadFromDataFile(path), 1e-12);
        File.Delete(path);
    }
}
