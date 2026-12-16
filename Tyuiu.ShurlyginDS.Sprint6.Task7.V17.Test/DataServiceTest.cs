using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.ShurlyginDS.Sprint6.Task7.V17.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task7.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V17.csv");
            File.WriteAllText(path, "1;2;3\n2;5;6\n7;8;9");

            int[,] res = ds.GetMatrix(path);
            int[,] wait = new int[3, 3] { { 1, 2, 3 },
                                          { 4, 5, 4 },
                                          { 7, 8, 9 } };

            CollectionAssert.AreEqual(wait, res);
        }

        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V17.csv");
            File.WriteAllText(path, "1;2;3\n2;5;6\n7;8;9");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
