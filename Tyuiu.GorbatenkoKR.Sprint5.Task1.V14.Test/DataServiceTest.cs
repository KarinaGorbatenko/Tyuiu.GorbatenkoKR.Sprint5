using Tyuiu.GorbatenkoKR.Sprint5.Task1.V14.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task1.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;

            string res = ds.SaveToFileTextData(start, stop);

            Assert.IsNotNull(res);
            Assert.AreNotEqual("", res);
        }
    }
}
