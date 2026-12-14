using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint4.Task7.V1.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task7.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int res = ds.Calculate(3, 3, "135792468");
            Assert.AreEqual(4, res);
        }
    }
}
