using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task4.V13.Lib
{
    public class DataService : ISprint3Task4V13
    {
        public double Calculate(int startValue, int stopValue)
        {
            double p = 1;
            for(int x = startValue; x <= stopValue; x++)
            {
                if(x == 0)
                {
                    continue;
                }
                p *= (Math.Tan(x));
            }
            return Math.Round(p, 3);
        }
    }
}
