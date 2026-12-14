using Tyuiu.SerkovEA.Sprint4.Task5.V11.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task5.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task5 | V11");
            Console.WriteLine("***************************************************************************");
            int[,] m = {
                { -3, 1, 2 },
                { 0, -5, 1 },
                { 1, -7, 2 }
            };
            int[,] res = ds.Calculate(m);
            Console.WriteLine("Положительные заменены на 1: " + res[0, 1]);
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
