using Tyuiu.GorbatenkoKR.Sprint5.Task4.V29.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.WriteLine("****************************************************");
        Console.WriteLine("* Спринт #5");
        Console.WriteLine("* Тема: Чтение данных из текстового файла");
        Console.WriteLine("* Задание #4");
        Console.WriteLine("* Вариант #29");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1");
        Console.WriteLine("****************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Дан файл InPutDataFileTask4V29.txt.");
        Console.WriteLine("* Вычислить y = x / (2x) + sin(x²).");
        Console.WriteLine("* Округлить до трёх знаков после запятой.");
        Console.WriteLine("****************************************************");

        string path = Path.Combine(
            Path.GetTempPath(),
            "InPutDataFileTask4V29.txt"
        );

        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("* x = -3.57");

        double result = ds.LoadFromDataFile(path);

        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("* y = " + result);

        Console.WriteLine("****************************************************");
        Console.ReadKey();
    }
}