using Tyuiu.ShaykhelislamovaDA.Sprint3.Task5.V7.Lib;
internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #3 | Выолнила: Шайхелисламова Д. А. | ПКТБ-25-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3                                                               *");
        Console.WriteLine("* Вложенные циклы                                                         *");
        Console.WriteLine("* Задание #5                                                              *");
        Console.WriteLine("* Вариант #7                                                              *");
        Console.WriteLine("* Выполнила: Шайхелисламова Диана Артуровна | ПКТБ-25-1                   *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("*        3   10                                                           *");
        Console.WriteLine("*       ___  ___                                                          *");
        Console.WriteLine("*  y =  |    |       1                                                    *");
        Console.WriteLine("*       /    /    -------- + x   , при x = 5                              *");
        Console.WriteLine("*       ---  ---   cos(k)                                                 *");
        Console.WriteLine("*       i=1  k=1                                                          *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        int x = 5;
        int start1 = 1;
        int start2 = 1;
        int stop1 = 3;
        int stop2 = 10;
        Console.WriteLine(ds.GetSumSumSeries(x, start1, start2, stop1, stop2));
    }
}