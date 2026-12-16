using System;
using System.IO;
using Tyuiu.ShurlyginDS.Sprint6.Task6.V27.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task6.V27
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #6 | Выполнил: Шурлыгин Д. С. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Создание Desktop приложения на базе WinForms. Обработка строк      *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #27                                                             *");
            Console.WriteLine("* Выполнил: Шурлыгин Д. С. | ИБКСб-26-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл InPutDataFileTask6V27.txt. Вывести слова, в которых встречается*");
            Console.WriteLine("* буква Н, в результирующую строку.                                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\DataSprint6", "InPutDataFileTask6V27.txt");

            Console.WriteLine("Данные находятся в файле: " + path);
            Console.WriteLine("Исходный текст:");
            Console.WriteLine(File.ReadAllText(path));

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.CollectTextFromFile(path);
            Console.WriteLine(res);
            Console.ReadKey();
        }
    }
}
