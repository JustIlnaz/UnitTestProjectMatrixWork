using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using MatrixWork;

namespace MatrixWorkTests
{
    [TestClass]
    public class MatrixTests
    {
        [TestMethod]
        public void Matrix_3x3_Returns105()
        {
            double[,] matrix =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            double result = Program.MultiplySecondaryDiagonal(matrix, 0.01);
            Assert.AreEqual(105, result);
        }

        [TestMethod]
        public void Matrix_2x2_Returns12()
        {
            double[,] matrix =
            {
                { 2, 3 },
                { 4, 5 }
            };

            double result = Program.MultiplySecondaryDiagonal(matrix, 0.01);
            Assert.AreEqual(12, result);
        }

        [TestMethod]
        public void Matrix_DoubleValues_Rounded()
        {
            double[,] matrix =
            {
                { 1.5, 2.0 },
                { 3.0, 4.5 }
            };

            double result = Program.MultiplySecondaryDiagonal(matrix, 0.01);
            Assert.AreEqual(6.0, result);
        }

        [TestMethod]
        public void Matrix_NotSquare_ThrowsException()
        {
            double[,] matrix =
            {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };

            Assert.ThrowsException<ArgumentException>(() =>
                Program.MultiplySecondaryDiagonal(matrix, 0.01));
        }
    }
}