using Tyuiu.GorbatenkoKR.Sprint5.Task5.V7.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5                                                               *");
        Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
        Console.WriteLine("* Задание #5                                                              *");
        Console.WriteLine("* Вариант #7                                                              *");
        Console.WriteLine("* Выполнил: Горбатенко К. Р. | ИСПБ-26-1                                  *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask5V7.txt в котором есть набор   *");
        Console.WriteLine("* целых значений. Найти факториал первого целого числа в файле.           *");
        Console.WriteLine("* Полученный результат вывести на консоль.                                *");
        Console.WriteLine("* У вещественных значений округлить до трёх знаков после запятой.         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");

        string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V7.txt");
        Console.WriteLine($"* Файл: {path}");

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        Console.WriteLine(ds.LoadFromDataFile(path));

        Console.WriteLine("***************************************************************************");
        Console.ReadLine();
    }
}