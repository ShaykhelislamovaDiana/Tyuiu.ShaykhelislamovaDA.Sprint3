using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task1.V17.Lib
{
    public class DataService : ISprint3Task1V17
    {
        public double GetMultiplySeries(int value, int startValue, int stopValue)
        {
            value = 1;
            startValue = 1;
            stopValue = 4;
            double p = 1;
            while(startValue<=stopValue)
            {
                p *= Math.Pow((2 / Math.Cos(value)), startValue);
                startValue += 1;
            }
            return Math.Round(p, 3);
        }
    }
}
