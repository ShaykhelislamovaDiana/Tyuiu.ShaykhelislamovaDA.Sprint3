using Tyuiu.ShaykhelislamovaDA.Sprint3.Task0.V14.Lib;
internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #1 | Выолнила: Шайхелисламова Д. А. | ПКТБ-25-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #1                                                               *");
        Console.WriteLine("* Оператор цикла for                                                      *");
        Console.WriteLine("* Задание #0                                                              *");
        Console.WriteLine("* Вариант #14                                                             *");
        Console.WriteLine("* Выполнила: Шайхелисламова Диана Артуровна | ПКТБ-25-1                   *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Написать программу используя цикл for, которая вычисляет произведение   *");
        Console.WriteLine("* ряда по формуле, при n = 2:                                             *");
        Console.WriteLine("*       5                                                                 *");
        Console.WriteLine("*       __     1     -1                                                   *");
        Console.WriteLine("*  P = |  | ( ---- )                                                      *");
        Console.WriteLine("*      |  |     n                                                         *");
        Console.WriteLine("*      k=1     k                                                          *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* n = 2                                                                   *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");
        int start = 1;
        int stop = 5;
        int n = 2;
        Console.WriteLine(ds.GetMultiplySeries(n, start, stop));
    }
}
