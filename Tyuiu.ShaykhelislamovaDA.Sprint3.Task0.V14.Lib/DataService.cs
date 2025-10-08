using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task0.V14.Lib
{
    public class DataService : ISprint3Task0V14
    {
        public double GetMultiplySeries(int value, int startValue, int stopValue)
        {
            startValue = 1;
            stopValue = 5;
            double p = 1;
            int n = 2;
            for (int i = startValue; i <= stopValue; i++)
            {
                p *= Math.Pow((1 / Math.Pow(i, n)), -1);
            }
            return p;
        }
    }
}
