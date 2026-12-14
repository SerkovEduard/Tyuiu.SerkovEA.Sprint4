using tyuiu.cources.programming.interfaces.Sprint4;
using System;

namespace Tyuiu.SerkovEA.Sprint4.Task6.V11.Lib
{
    public class DataService : ISprint4Task6V11
    {
        public int Calculate(string[] array)
        {
            return Array.FindAll(array, s => s != null && s.Length == 5).Length;
        }
    }
}
