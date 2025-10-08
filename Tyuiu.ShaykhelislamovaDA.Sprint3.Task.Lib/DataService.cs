using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task.Lib
{
    public class DataService
    {
        public double DistanceOverTime()
        {
            int a = 1;
            int b = 2;
            int c = 3;
            int d = 4;
            int i = 1;
            while(i!=4)
            {
                a++;
                b -= a;
                c = b - a;
                d = c + a + i;  
                i++;
            }
            return d;
        }
    }
}
