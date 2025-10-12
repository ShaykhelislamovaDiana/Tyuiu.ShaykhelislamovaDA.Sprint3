using Tyuiu.ShaykhelislamovaDA.Sprint3.Task7.V3.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task7.V3.Test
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
            int len = stop - start + 1;
            double[] valueWaitArray;
            valueWaitArray = new double [len];

            valueWaitArray[0] = 4.34;
            valueWaitArray[1] = 4.16;
            valueWaitArray[2] = 3.71;
            valueWaitArray[3] = 3.27;
            valueWaitArray[4] = 2.93;
            valueWaitArray[5] = 2.5;
            valueWaitArray[6] = 0.71;
            valueWaitArray[7] = - 47.61;
            valueWaitArray[8] = 55.15;
            valueWaitArray[9] = 45.17;
            valueWaitArray[10] = 14.97;
            double[] res;
            res = new double[len];
            res = ds.GetMassFunction(start, stop);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
