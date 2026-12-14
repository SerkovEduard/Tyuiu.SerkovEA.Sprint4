using Tyuiu.SerkovEA.Sprint4.Task1.V5.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task1.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task1 | V5");
            Console.WriteLine("***************************************************************************");
            int[] arr = { 9, 6, 6, 9, 7, 8, 5, 9, 6, 6, 8, 6, 8, 6, 7 };
            Console.WriteLine("Сумма четных элементов = " + ds.Calculate(arr));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
