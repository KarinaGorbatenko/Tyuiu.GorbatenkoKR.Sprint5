using Tyuiu.GorbatenkoKR.Sprint5.Task6.V28.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task6.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService ds = new DataService();
        [TestMethod]
       
        public void ValidFile_ReturnsThree()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "TestTask6V28.txt"
            );

            string text = "1234 это просто 487 строка 432123 с 34509 циф 3244 ра 23 ми 43 4567";

            File.WriteAllText(path, text);

            int result = ds.LoadFromDataFile(path);

            Assert.AreEqual(3, result);

            File.Delete(path);
        }

        [TestMethod]
        public void NoFourDigitNumbers_ReturnsZero()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "TestTask6V28_2.txt"
            );

            File.WriteAllText(path, "12 345 67890 123456");

            int result = ds.LoadFromDataFile(path);

            Assert.AreEqual(0, result);

            File.Delete(path);
        }
    }
}
