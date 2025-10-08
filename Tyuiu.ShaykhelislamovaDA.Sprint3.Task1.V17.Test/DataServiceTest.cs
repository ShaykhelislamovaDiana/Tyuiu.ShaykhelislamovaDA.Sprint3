using Tyuiu.ShaykhelislamovaDA.Sprint3.Task1.V17.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task1.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 1;
            int start = 1;
            int stop = 4;
            double wait = 482982.891;
            var res = ds.GetMultiplySeries(x, start, stop);
            Assert.AreEqual(wait, res);
        }
    }
}
