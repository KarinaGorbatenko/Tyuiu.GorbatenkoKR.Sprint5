using Tyuiu.GorbatenkoKR.Sprint5.Task2.V18.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task2.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();
            int[,] mtrx = {
{ 3, 8, 4 },
{ -5, -4, -3 },
{ -9, 0, 2 }
};

            string res = ds.SaveToFileTextData(mtrx);

            string expected = "1;1;1\r\n0;0;0\r\n0;0;1";

            Assert.AreEqual(expected.Replace("\r\n", "\n"), res.Replace("\r\n", "\n"));
        }
    }
}
