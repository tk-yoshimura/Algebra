using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void RangesAndFromEndIndicesReadAndWriteTheRequestedSlice() {
            MatrixHP matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            MatrixHP slice = matrix[1.., 1..];
            Assert.AreEqual(new MatrixHP(new double[,] { { 5, 6 }, { 8, 9 } }), slice);
            slice[0, 0] = 0;
            Assert.AreEqual((qdouble)5, matrix[1, 1]);

            matrix[1.., ..2] = new double[,] { { 10, 11 }, { 12, 13 } };
            matrix[.., ^1] = (20, 21, 22);

            Assert.AreEqual((qdouble)13, matrix[^1, ^2]);
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 2, 20 }, { 10, 11, 21 }, { 12, 13, 22 } }), matrix);
        }

        [TestMethod]
        public void IndexListsPreserveTheRequestedOrderWhenReadingAndWriting() {
            MatrixHP matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int[] rows = [2, 0], columns = [1, 0];

            Assert.AreEqual(new MatrixHP(new double[,] { { 8, 7 }, { 2, 1 } }), matrix[rows, columns]);
            matrix[rows, columns] = new double[,] { { 10, 11 }, { 12, 13 } };

            Assert.AreEqual(new MatrixHP(new double[,] { { 13, 12, 3 }, { 4, 5, 6 }, { 11, 10, 9 } }), matrix);
        }

        [TestMethod]
        public void MixedRangeAndIndexListSlicesReadAndWriteInRequestedOrder() {
            MatrixHP matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            IEnumerable<int> reversed = new List<int> { 2, 0 };

            Assert.AreEqual((VectorHP)(8, 9), matrix[^1, 1..]);
            Assert.AreEqual(new MatrixHP(new double[,] { { 8, 9 }, { 2, 3 } }), matrix[reversed, 1..]);
            Assert.AreEqual(new MatrixHP(new double[,] { { 6, 4 }, { 9, 7 } }), matrix[1.., reversed]);

            matrix[reversed, 1..] = new double[,] { { 10, 11 }, { 12, 13 } };
            matrix[1.., reversed] = new double[,] { { 14, 15 }, { 16, 17 } };
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 12, 13 }, { 15, 5, 14 }, { 17, 10, 16 } }), matrix);

            matrix[^1, ^1] = null;
            Assert.AreEqual(qdouble.Zero, matrix[2, 2]);
        }

        [TestMethod]
        [DataRow(2, 3)]
        [DataRow(3, 2)]
        public void SliceAssignmentsRejectIncorrectShapesAlongEitherAxis(int rows, int columns) {
            Matrix matrix = Matrix.Identity(3), wrong = Matrix.Zero(rows, columns);
            MatrixHP matrixHP = matrix, wrongHP = wrong;
            int[] indices = [0, 2];

            Assert.ThrowsExactly<ArgumentException>(() => matrix[indices, indices] = wrong);
            Assert.ThrowsExactly<ArgumentException>(() => matrix[indices, ..2] = wrong);
            Assert.ThrowsExactly<ArgumentException>(() => matrix[..2, indices] = wrong);
            Assert.ThrowsExactly<ArgumentException>(() => matrixHP[indices, indices] = wrongHP);
            Assert.ThrowsExactly<ArgumentException>(() => matrixHP[indices, ..2] = wrongHP);
            Assert.ThrowsExactly<ArgumentException>(() => matrixHP[..2, indices] = wrongHP);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrixHP[..2, ..2] = wrongHP);

            Assert.IsTrue(Matrix.IsIdentity(matrix));
            Assert.IsTrue(MatrixHP.IsIdentity(matrixHP));
        }

        [TestMethod]
        public void RowAndColumnAssignmentsRequireTheMatchingVectorLength() {
            Matrix matrix = Matrix.Identity(3);
            MatrixHP matrixHP = matrix;
            Vector wrong = (1, 2);
            VectorHP wrongHP = wrong;

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrix[1, ..] = wrong);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrix[.., 1] = wrong);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrixHP[1, ..] = wrongHP);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrixHP[.., 1] = wrongHP);
        }
    }
}
