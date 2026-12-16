using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Tyuiu.ShurlyginDS.Sprint6.Task6.V27.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task6.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V27.txt");
            File.WriteAllText(path, "Ночь улица фонарь Наш дом Hello");

            string res = ds.CollectTextFromFile(path);
            string wait = "Ночь Наш Hello";

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V27.txt");
            File.WriteAllText(path, "Ночь улица фонарь Наш дом Hello");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
