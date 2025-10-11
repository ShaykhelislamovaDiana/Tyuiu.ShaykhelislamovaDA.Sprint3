using Tyuiu.ShaykhelislamovaDA.Sprint3.Task5.V7.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task5.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 5;
            int start1 = 1;
            int start2 = 1;
            int stop1 = 3;
            int stop2 = 10;
            double wait = 130.917;
            var res = ds.GetSumSumSeries(x, start1, start2, stop1, stop2);
            Assert.AreEqual(wait, res);
        }
    }
}
