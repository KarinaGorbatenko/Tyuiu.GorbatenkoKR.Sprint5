using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task3.V28.Lib
{
    public class DataService : ISprint5Task3V28
    {
        public string SaveToFileTextData(int x)
        {
            double y = -0.25 * (Math.Pow(x, 3) -
3 * Math.Pow(x, 2) + 4);

            y = Math.Round(y, 3);

            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask3.bin");

            using (FileStream fs = new FileStream(
                path, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(y);
            }

            byte[] bytes = File.ReadAllBytes(path);

            return Convert.ToBase64String(bytes);
        }
    
    }
}
