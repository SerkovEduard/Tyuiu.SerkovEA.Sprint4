using Tyuiu.SerkovEA.Sprint4.Task2.V17.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task2.V17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task2 | V17");
            Console.WriteLine("***************************************************************************");
            Random rnd = new Random();
            int[] arr = new int[9];
            for (int i = 0; i < 9; i++) arr[i] = rnd.Next(3, 10);
            Console.WriteLine("Произведение нечетных элементов = " + ds.Calculate(arr));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
