using System;
using System.IO;
using Tyuiu.ShurlyginDS.Sprint6.Task7.V17.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task7.V17
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #6 | Выполнил: Шурлыгин Д. С. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #17                                                             *");
            Console.WriteLine("* Выполнил: Шурлыгин Д. С. | ИБКСб-26-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл InPutDataFileTask7V17.csv в котором хранится матрица           *");
            Console.WriteLine("* целочисленных значений. Изменить во второй строке четные числа на 4.    *");
            Console.WriteLine("* Сохранить результат в файл OutPutFileTask7.csv.                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\DataSprint6", "InPutDataFileTask7V17.csv");

            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int[,] resMatrix = ds.GetMatrix(path);
            int rows = resMatrix.GetUpperBound(0) + 1;
            int columns = resMatrix.Length / rows;

            string outPath = Path.Combine(Path.GetTempPath(), "OutPutFileTask7.csv");
            File.WriteAllText(outPath, "");

            Console.WriteLine("Измененная матрица:");
            for (int r = 0; r < rows; r++)
            {
                string str = "";
                for (int c = 0; c < columns; c++)
                {
                    Console.Write($"{resMatrix[r, c],4} \t");
                    if (c != columns - 1)
                    {
                        str += resMatrix[r, c] + ";";
                    }
                    else
                    {
                        str += resMatrix[r, c];
                    }
                }
                Console.WriteLine();
                File.AppendAllText(outPath, str + Environment.NewLine);
            }

            Console.WriteLine();
            Console.WriteLine("Файл сохранён: " + outPath);
            Console.ReadKey();
        }
    }
}
