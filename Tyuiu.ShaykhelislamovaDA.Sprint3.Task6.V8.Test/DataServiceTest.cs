using Tyuiu.ShaykhelislamovaDA.Sprint3.Task6.V8.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task6.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int start = 18;
            int stop = 28;
            double wait = 292;
            var res = ds.GetSumTheDivisors(start, stop);
            Assert.AreEqual(wait, res);
        }
    }
}
