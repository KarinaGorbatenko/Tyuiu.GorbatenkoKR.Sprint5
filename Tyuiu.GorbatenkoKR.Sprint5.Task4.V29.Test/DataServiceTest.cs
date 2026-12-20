using Tyuiu.GorbatenkoKR.Sprint5.Task4.V29.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task4.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(
                Path.GetTempPath(),
                "InPutDataFileTask4V29.txt"
            );

            File.WriteAllText(path, "-3.57");

            double wait = 0.678;
            double res = ds.LoadFromDataFile(path);

            Assert.AreEqual(wait, res, 0.001);
        }
    }
}
