using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task1.V14.Lib
{
    public class DataService : ISprint5Task1V14
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            StringBuilder sb = new StringBuilder();

            for (int x = startValue; x <= stopValue; x++)
            {
                if (x + 1.7 == 0)
                {
                    sb.AppendLine("0");
                }
                else
                {
                    double fx = (Math.Sin(x) / (x + 1.7)) - Math.Cos(x) * 4 * x - 6;
                    double roundedFx = Math.Round(fx, 2);
                   
                    sb.AppendLine(roundedFx.ToString());
                }
            }

            string result = sb.ToString().TrimEnd();

            File.WriteAllText(path, result);

            return result;
        }
    }
}
