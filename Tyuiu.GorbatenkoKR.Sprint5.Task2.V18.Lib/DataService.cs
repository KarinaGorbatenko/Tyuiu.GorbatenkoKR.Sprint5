using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task2.V18.Lib
{
    public class DataService : ISprint5Task2V18
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            StringBuilder sb = new StringBuilder();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int value = matrix[i, j];

                    if (value > 0) value = 1;
                    else if (value < 0) value = 0;

                    sb.Append(value);

                    if (j < cols - 1)
                    {
                        sb.Append(";");
                    }
                }

                if (i < rows - 1)
                {
                    sb.AppendLine();
                }
            }

            string result = sb.ToString();
            File.WriteAllText(path, result);

            return result;
        }
    }
}
