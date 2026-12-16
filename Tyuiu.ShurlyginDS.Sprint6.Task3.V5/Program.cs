using System;
using Tyuiu.ShurlyginDS.Sprint6.Task3.V5.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task3.V5
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #6 | Выполнил: Шурлыгин Д. С. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Создание Desktop приложения на базе WinForms. Матрицы             *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #5                                                              *");
            Console.WriteLine("* Выполнил: Шурлыгин Д. С. | ИБКСб-26-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию в      *");
            Console.WriteLine("* третьем столбце.                                                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int[,] mtrx = new int[5, 5] { { 30, -20,   7, -8,   9 },
                                          { 32,  17, -14, -7,  33 },
                                          { 19, -19, -13, 14, -20 },
                                          { 11,  30,  -1, 26,   6 },
                                          { 30, -15, -20, -5,  15 } };

            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            Console.WriteLine("Исходный массив:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{mtrx[i, j],4} \t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int[,] res = ds.Calculate(mtrx);

            Console.WriteLine("Отсортированный массив:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{res[i, j],4} \t");
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
