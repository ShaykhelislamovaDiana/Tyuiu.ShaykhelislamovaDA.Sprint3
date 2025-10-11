using tyuiu.cources.programming.interfaces.Sprint3;
namespace Tyuiu.ShaykhelislamovaDA.Sprint3.Task5.V7.Lib
{
    public class DataService : ISprint3Task5V7
    {
        public double GetSumSumSeries(int x, int startValue1, int startValue2, int stopValue1, int stopValue2)
        {
            double s = 0; 
            for(int start1 = startValue1; start1 <= stopValue1; start1++)
            {
                for(int start2 = startValue2; start2 <= stopValue2; start2++)
                {
                    s += 1 / Math.Cos(start2) + x;
                }
            }
            return Math.Round(s, 3);
        }
    }
}
