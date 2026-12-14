using Tyuiu.SerkovEA.Sprint4.Task4.V1.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task4.V1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task4 | V1");
            Console.WriteLine("***************************************************************************");
            int[,] m = {
                { 2, 5, 1, 7, 5 },
                { 4, 4, 7, 4, 4 },
                { 7, 1, 6, 8, 8 },
                { 8, 1, 5, 8, 4 },
                { 8, 9, 1, 7, 3 }
            };
            Console.WriteLine("Сумма четных элементов = " + ds.Calculate(m));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
