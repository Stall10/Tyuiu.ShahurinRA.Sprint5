using Tyuiu.ShahurinRA.Sprint5.Task7.V22.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task7.V22.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(path, "Ст!ока, и? -точка.");
        string output = new DataService().LoadDataAndSave(path);
        Assert.AreEqual("Ст#ока# и# #точка#", File.ReadAllText(output));
        File.Delete(path);
    }
}
