using Tyuiu.GorbatenkoKR.Sprint5.Task3.V28.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task3.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();

            string res = ds.SaveToFileTextData(3);

            string expected = "AAAAAAAA8L8=";

            Assert.AreEqual(expected, res);
        }
    }
}
