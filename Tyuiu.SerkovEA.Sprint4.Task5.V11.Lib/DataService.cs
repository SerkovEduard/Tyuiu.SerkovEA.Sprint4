using tyuiu.cources.programming.interfaces.Sprint4;
using System;

namespace Tyuiu.SerkovEA.Sprint4.Task5.V11.Lib
{
    public class DataService : ISprint4Task5V11
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] res = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    res[i, j] = matrix[i, j] > 0 ? 1 : matrix[i, j];
                }
            }
            return res;
        }
    }
}
