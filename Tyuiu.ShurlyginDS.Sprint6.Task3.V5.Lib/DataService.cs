using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShurlyginDS.Sprint6.Task3.V5.Lib
{
    public class DataService : ISprint6Task3V5
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int[] colValues = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                colValues[i] = matrix[i, 2];
            }

            Array.Sort(colValues);

            for (int i = 0; i < rows; i++)
            {
                matrix[i, 2] = colValues[i];
            }

            return matrix;
        }
    }
}
