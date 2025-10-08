using Tyuiu.ShaykhelislamovaDA.Sprint3.Task.Lib;
internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();
        int a = 3;
        int b = 2;
        int c = 5;
        int d = 9;
        Console.WriteLine(ds.DistanceOverTime());
    }
}