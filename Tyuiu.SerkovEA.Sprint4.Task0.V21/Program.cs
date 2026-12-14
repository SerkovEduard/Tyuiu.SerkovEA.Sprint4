using Tyuiu.SerkovEA.Sprint4.Task0.V21.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task0.V21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task0 | V21");
            Console.WriteLine("***************************************************************************");
            int[] arr = { 8, 2, 4, 3, 8, 5, 6, 7, 9, 8 };
            Console.WriteLine("Сумма четных элементов = " + ds.GetSumEvenArrEl(arr));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
