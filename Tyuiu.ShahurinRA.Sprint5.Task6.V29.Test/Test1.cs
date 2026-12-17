using Tyuiu.ShahurinRA.Sprint5.Task6.V29.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task6.V29.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(path, "длинное длинный кот котенок");
        Assert.AreEqual(3, new DataService().LoadFromDataFile(path));
        File.Delete(path);
    }
}
