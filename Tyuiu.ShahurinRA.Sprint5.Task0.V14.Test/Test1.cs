using Tyuiu.ShahurinRA.Sprint5.Task0.V14.Lib;
namespace Tyuiu.ShahurinRA.Sprint5.Task0.V14.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        string path = new DataService().SaveToFileTextData(3);
        Assert.AreEqual("4.154", File.ReadAllText(path));
    }
}
