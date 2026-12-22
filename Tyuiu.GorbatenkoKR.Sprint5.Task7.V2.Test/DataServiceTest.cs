using Tyuiu.GorbatenkoKR.Sprint5.Task7.V2.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task7.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        [TestMethod]
        public void ReplaceDigitsWithStars()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "TestTask7V2.txt"
            );

            string expected = "*** Привет, это тестовая строка ***.";

            File.WriteAllText(
                path,
                "123 Привет, это тестовая строка 456."
            );

            string result = ds.LoadDataAndSave(path);

            Assert.AreEqual(expected, result);

            string outputPath = Path.Combine(
                Path.GetTempPath(),
                "OutPutDataFileTask7V2.txt"
            );

            Assert.AreEqual(expected, File.ReadAllText(outputPath));

            File.Delete(path);
            File.Delete(outputPath);
        }
    }
}
