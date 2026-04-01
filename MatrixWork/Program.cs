using System;

namespace MatrixWork
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                double[,] matrix =
                {
                    { 1, 2, 3 },
                    { 4, 5, 6 },
                    { 7, 8, 9 }
                };

                double result = MultiplySecondaryDiagonal(matrix, 0.01);
                Console.WriteLine($"Произведение побочной диагонали: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        public static double MultiplySecondaryDiagonal(double[,] matrix, double precision)
        {
            int n = matrix.GetLength(0);

            if (n != matrix.GetLength(1))
                throw new ArgumentException("Матрица должна быть квадратной");

            double product = 1;

            for (int i = 0; i < n; i++)
            {
                product *= matrix[i, n - i - 1];
            }

            return Math.Round(product, (int)Math.Abs(Math.Log10(precision)));
        }
    }
}