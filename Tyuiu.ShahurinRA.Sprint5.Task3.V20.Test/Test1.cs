using Tyuiu.ShahurinRA.Sprint5.Task3.V20.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task3.V20.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = new DataService().SaveToFileTextData(3);
        using var reader = new BinaryReader(File.OpenRead(path));
        Assert.AreEqual(0.866, reader.ReadDouble(), 1e-12);
    }
}
