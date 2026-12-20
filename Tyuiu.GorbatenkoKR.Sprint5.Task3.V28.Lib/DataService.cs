using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task3.V28.Lib
{
    public class DataService : ISprint5Task3V28
    {
        public string SaveToFileTextData(int x)
        {
            double y = -1.0 / 4.0 *
(Math.Pow(x, 3) - 3 * Math.Pow(x, 2) + 4);

            double result = Math.Round(y, 3);

            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask3.bin"
            );

            using (FileStream fs = new FileStream(
                path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(result);
            }

            byte[] fileBytes = File.ReadAllBytes(path);

            return Convert.ToBase64String(fileBytes);
        }
    }
}
