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

            byte[] res = ds.SaveToFileTextData(3);

            byte[] expected =
                Convert.FromBase64String("AAAAAAAA8L8=");

            CollectionAssert.AreEqual(expected, res);
        }
    }
}
