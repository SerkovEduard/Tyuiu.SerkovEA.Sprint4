using Tyuiu.SerkovEA.Sprint4.Task3.V3.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task3.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task3 | V3");
            Console.WriteLine("***************************************************************************");
            int[,] m = {
                { 9, 4, 5, 4, 8 },
                { 7, 6, 7, 7, 4 },
                { 4, 4, 3, 5, 6 },
                { 6, 5, 9, 4, 9 },
                { 9, 7, 8, 7, 7 }
            };
            Console.WriteLine("Количество нечетных = " + ds.Calculate(m));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
