using Tyuiu.GorbatenkoKR.Sprint5.Task7.V2.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5                                                               *");
        Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
        Console.WriteLine("* Задание #7                                                              *");
        Console.WriteLine("* Вариант #2                                                              *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Заменить все цифры в текстовом файле на символ '*'.                    *");
        Console.WriteLine("* Результат сохранить в выходной файл.                                   *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");

        string sourcePath = Path.Combine(
            @"C:\DataSprint5",
            "InPutDataFileTask7V2.txt"
        );

        string tempPath = Path.Combine(
            Path.GetTempPath(),
            "InPutDataFileTask7V2.txt"
        );

        try
        {
            if (!File.Exists(sourcePath))
            {
                Console.WriteLine("Исходный файл не найден!");
                Console.ReadKey();
                return;
            }

            File.Copy(sourcePath, tempPath, true);

            DataService ds = new DataService();

            Console.WriteLine("Исходный файл: " + sourcePath);

            string result = ds.LoadDataAndSave(tempPath);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(result);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Результат сохранён в файл:                                              *");
            Console.WriteLine("* OutPutDataFileTask7V2.txt                                               *");
            Console.WriteLine("***************************************************************************");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }

        Console.ReadKey();
    }
}