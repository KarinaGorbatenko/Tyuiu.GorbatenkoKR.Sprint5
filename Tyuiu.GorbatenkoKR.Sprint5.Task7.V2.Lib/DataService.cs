using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task7.V2.Lib
{
    public class DataService : ISprint5Task7V2
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);

            string result = Regex.Replace(text, @"\d", "*");

            string directory = Path.GetDirectoryName(path);

            string outputPath = Path.Combine(
                directory,
                "OutPutDataFileTask7V2.txt"
            );

            File.WriteAllText(outputPath, result);

            return result;
        }
    }
}
