using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task4.V29.Lib
{
    public class DataService : ISprint5Task4V29
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            double x = double.Parse(
                text.Trim(),
                CultureInfo.InvariantCulture);

            double y = x / (2 * x) + Math.Sin(x * x);

            return Math.Round(y, 3);
        }
    }
}
