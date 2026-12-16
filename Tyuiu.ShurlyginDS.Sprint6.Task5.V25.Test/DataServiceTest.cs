using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.ShurlyginDS.Sprint6.Task5.V25.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task5.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V25.txt");
            File.WriteAllText(path, "0\n-1.5678\n0\n4.12\n0\n-9");

            double[] res = ds.LoadFromDataFile(path);
            double[] wait = new double[] { -1.568, 4.12, -9 };

            CollectionAssert.AreEqual(wait, res);
        }

        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V25.txt");
            File.WriteAllText(path, "0\n-1.5678\n0\n4.12\n0\n-9");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
