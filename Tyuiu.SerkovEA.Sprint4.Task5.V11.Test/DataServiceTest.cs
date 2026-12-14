using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint4.Task5.V11.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task5.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int[,] m = {
                { -3, 1, 2 },
                { 0, -5, 1 },
                { 1, -7, 2 }
            };
            int[,] res = ds.Calculate(m);
            Assert.AreEqual(1, res[0, 1]);
            Assert.AreEqual(1, res[1, 2]);
            Assert.AreEqual(-7, res[2, 1]);
        }
    }
}
