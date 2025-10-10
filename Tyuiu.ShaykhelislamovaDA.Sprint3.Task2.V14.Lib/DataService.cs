using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task2.V14.Lib
{
    public class DataService : ISprint3Task2V14
    {
        public double GetMultiplySeries(int value, int startValue, int stopValue)
        {
            value = 5;
            startValue = 1;
            stopValue = 6;
            double p = 1;
            do
            {
                p = p * Math.Pow((double)value / startValue, 3);
                startValue++;
            } while (startValue <= stopValue);
            return Math.Round(p, 3);
        }
    }
}
