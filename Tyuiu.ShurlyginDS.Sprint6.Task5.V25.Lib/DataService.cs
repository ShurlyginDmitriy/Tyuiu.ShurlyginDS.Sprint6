using System;
using System.Globalization;
using System.IO;
using System.Linq;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.ShurlyginDS.Sprint6.Task5.V25.Lib
{
    public class DataService : ISprint6Task5V25
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    len++;
                }
            }

            double[] numsArray = new double[len];
            int index = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    double val = double.Parse(line.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                    numsArray[index] = Math.Round(val, 3);
                    index++;
                }
            }

            numsArray = numsArray.Where(val => val != 0).ToArray();

            return numsArray;
        }
    }
}
