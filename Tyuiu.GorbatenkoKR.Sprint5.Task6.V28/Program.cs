using Tyuiu.GorbatenkoKR.Sprint5.Task6.V28.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("");
        Console.WriteLine(" Спринт #5                                                               ");
        Console.WriteLine(" Тема: Обработка текстовых файлов                                        ");
        Console.WriteLine(" Задание #6                                                              ");
        Console.WriteLine(" Вариант #28                                                             ");
        Console.WriteLine(" Выполнила: Горбатенко К. Р. | ИСПБ-26-1                                 ");
        Console.WriteLine("");
        Console.WriteLine("* УСЛОВИЕ:                                                                ");
        Console.WriteLine(" Дан файл. Найти количество четырёхзначных чисел в заданной строке.     ");
        Console.WriteLine("");
        Console.WriteLine(" ИСХОДНЫЕ ДАННЫЕ:                                                        ");
        Console.WriteLine("*");

        string path = Path.Combine(
            @"C:\DataSprint5",
            "InPutDataFileTask6V28.txt"
        );

        string tempPath = Path.Combine(
            Path.GetTempPath(),
            "InPutDataFileTask6V28.txt"
        );

        try
        {
            File.Copy(path, tempPath, true);

            DataService ds = new DataService();

            Console.WriteLine("Файл: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.LoadFromDataFile(tempPath));

            Console.WriteLine("***************************************************************************");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }

        Console.ReadKey();
    }
}
