using Tyuiu.GorbatenkoKR.Sprint5.Task1.V14.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5                                                               *");
        Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
        Console.WriteLine("* Задание #1                                                              *");
        Console.WriteLine("* Вариант #14                                                             *");
        Console.WriteLine("* Выполнил: Горбатенко К. Р. | ИСПБ-26-1                                  *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Дана функция F(x) = sin(x)/(x+1.7) - cos(x)*4x - 6                      *");
        Console.WriteLine("* Произвести табулирование на диапазоне [-5; 5] с шагом 1.                *");
        Console.WriteLine("* Произвести проверку деления на ноль. При делении на ноль вернуть 0.     *");
        Console.WriteLine("* Результат сохранить в OutPutFileTask1.txt и вывести на консоль в таблицу*");
        Console.WriteLine("* Значения округлить до двух знаков после запятой.                        *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Начальное значение X: -5                                                *");
        Console.WriteLine("* Конечное значение X:  5                                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        Console.WriteLine("+----------+----------+");
        Console.WriteLine("|    X     |   F(x)   |");
        Console.WriteLine("+----------+----------+");

        for (int x = -5; x <= 5; x++)
        {
            double fx;
            if (x + 1.7 == 0)
            {
                fx = 0;
            }
            else
            {
                fx = (Math.Sin(x) / (x + 1.7)) - Math.Cos(x) * 4 * x - 6;
                fx = Math.Round(fx, 2);
            }

            Console.WriteLine($"| {x,8} | {fx,8} |");
        }
        Console.WriteLine("+----------+----------+");

        ds.SaveToFileTextData(-5, 5);

        Console.WriteLine("***************************************************************************");
        Console.WriteLine($"* Файл успешно сохранен в temp папку: {System.IO.Path.GetTempPath()}OutPutFileTask1.txt");
        Console.WriteLine("***************************************************************************");

        Console.ReadLine();
    }
}