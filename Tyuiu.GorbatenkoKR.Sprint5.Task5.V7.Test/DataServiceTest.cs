using Tyuiu.GorbatenkoKR.Sprint5.Task5.V7.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task5.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService service = new DataService();

            string path = Path.GetTempFileName();

            File.WriteAllText(path, "8 19 2.64 3.31 -5 14");

            double result = service.LoadFromDataFile(path);

            Assert.AreEqual(40320, result);

            File.Delete(path);
        }
    }
}
