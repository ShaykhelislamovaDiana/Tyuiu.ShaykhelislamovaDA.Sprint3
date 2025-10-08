using Tyuiu.ShaykhelislamovaDA.Sprint3.Task0.V14.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task0.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int n = 2;
            int start = 1;
            int end = 5;
            int wait = 14400;
            var res = ds.GetMultiplySeries(n, start, end);
            Assert.AreEqual(wait, res);
        }
    }
}
