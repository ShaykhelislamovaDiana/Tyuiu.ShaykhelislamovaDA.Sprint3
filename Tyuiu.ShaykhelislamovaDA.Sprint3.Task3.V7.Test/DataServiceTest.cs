using Tyuiu.ShaykhelislamovaDA.Sprint3.Task3.V7.Lib;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task3.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string str = "gft hggt ntg" ;
            char replaceablee = 'g';
            char replacementt = '4';
            string wait = "4ft h44t nt4";
            var res = ds.ReplaceCharOnNum(str, replaceablee, replacementt);
            Assert.AreEqual(wait, res);
        }
    }
}
