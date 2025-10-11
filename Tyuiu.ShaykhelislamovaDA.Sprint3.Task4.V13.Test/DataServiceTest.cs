using Tyuiu.ShaykhelislamovaDA.Sprint3.Task4.V13.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task4.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;
            double wait = -3.605;
            var res = ds.Calculate(start, stop);
            Assert.AreEqual(wait, res);
        }
    }
}
