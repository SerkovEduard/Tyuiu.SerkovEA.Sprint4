using Tyuiu.SerkovEA.Sprint4.Task7.V1.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task7.V1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task7 | V1");
            Console.WriteLine("***************************************************************************");
            int res = ds.Calculate(3, 3, "135792468");
            Console.WriteLine("Количество четных чисел = " + res);
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
