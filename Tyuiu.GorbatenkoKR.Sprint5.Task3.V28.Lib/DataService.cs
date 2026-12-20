using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task3.V28.Lib
{
    public class DataService : ISprint5Task3V28
    {
        public byte[] SaveToFileTextData(int x)
        {
            double y = -0.25 * (Math.Pow(x, 3)
            - 3 * Math.Pow(x, 2) + 4);

            double result = Math.Round(y, 3);

            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask3.bin");

            using (BinaryWriter writer = new BinaryWriter(
                File.Open(path, FileMode.Create)))
            {
                writer.Write(result);
            }

            return File.ReadAllBytes(path);
        }

        string ISprint5Task3V28.SaveToFileTextData(int x)
        {
            return Convert.ToBase64String(
                SaveToFileTextData(x));
        }
    
    }
}
