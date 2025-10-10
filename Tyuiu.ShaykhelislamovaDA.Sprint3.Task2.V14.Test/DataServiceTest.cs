using Tyuiu.ShaykhelislamovaDA.Sprint3.Task2.V14.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task2.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 5;
            int start = 1;
            int stop = 6;
            double wait = 10220.275;
            var res = ds.GetMultiplySeries(x, start, stop);
            Assert.AreEqual(wait, res);
        }
    }
}
