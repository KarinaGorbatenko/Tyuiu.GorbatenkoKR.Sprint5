using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.GorbatenkoKR.Sprint5.Task6.V28.Lib
{
    public class DataService : ISprint5Task6V28
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            MatchCollection numbers = Regex.Matches(
                text,
                @"(?<!\d)\d{4}(?!\d)"
            );

            return numbers.Count;
        }
    }
}
