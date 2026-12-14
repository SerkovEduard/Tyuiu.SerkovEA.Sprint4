using Tyuiu.SerkovEA.Sprint4.Task6.V11.Lib;

namespace Tyuiu.SerkovEA.Sprint4.Task6.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4 | Task6 | V11");
            Console.WriteLine("***************************************************************************");
            string[] arr = { "Кошка", "Собака", "Слон", "Жираф", "Бегемот", "Игуана", "Ягуар" };
            Console.WriteLine("Количество строк длиной 5 = " + ds.Calculate(arr));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
