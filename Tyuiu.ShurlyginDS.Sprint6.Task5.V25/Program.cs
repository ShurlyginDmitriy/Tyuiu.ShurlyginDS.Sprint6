using System;
using System.IO;
using Tyuiu.ShurlyginDS.Sprint6.Task5.V25.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task5.V25
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #6 | Выполнил: Шурлыгин Д. С. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Создание Desktop приложения на базе WinForms. Чтение данных из файла*");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #25                                                             *");
            Console.WriteLine("* Выполнил: Шурлыгин Д. С. | ИБКСб-26-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Прочитать данные из файла InPutFileTask5V25.txt. Вывести все числа,     *");
            Console.WriteLine("* не равные 0. У вещественных значений округлить до трёх знаков после     *");
            Console.WriteLine("* запятой.                                                                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\DataSprint6", "InputDataFileTask5V25.txt");

            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double[] numsMass = ds.LoadFromDataFile(path);

            Console.WriteLine("+----------+----------+");
            Console.WriteLine("|  Индекс  | Значение |");
            Console.WriteLine("+----------+----------+");
            for (int i = 0; i < numsMass.Length; i++)
            {
                Console.WriteLine("|{0,5:d}     | {1,8:f3} |", i, numsMass[i]);
            }
            Console.WriteLine("+----------+----------+");
            Console.ReadKey();
        }
    }
}
