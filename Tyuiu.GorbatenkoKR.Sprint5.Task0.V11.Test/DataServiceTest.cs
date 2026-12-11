using Tyuiu.GorbatenkoKR.Sprint5.Task0.V11.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task0.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();
            int x = 3;

            string res = ds.SaveToFileTextData(x);

            string wait = "-2,556"; 

            Assert.AreEqual(wait, res);
        }
    }
}
