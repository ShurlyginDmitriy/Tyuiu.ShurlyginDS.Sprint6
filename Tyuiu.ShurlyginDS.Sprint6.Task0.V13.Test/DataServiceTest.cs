
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ShurlyginDS.Sprint6.Task0.V13.Lib;

namespace Tyuiu.ShurlyginDS.Sprint6.Task0.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double wait = 3.375;
            Assert.AreEqual(wait, res);
        }
    }
}
