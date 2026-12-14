using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint4.Task2.V17.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task2.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int[] arr = { 3, 4, 5, 6, 7, 8, 9, 3, 5 };
            int res = ds.Calculate(arr);
            Assert.AreEqual(14175, res);
        }
    }
}
