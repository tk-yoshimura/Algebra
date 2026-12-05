using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void IncompatibleShapesAreRejected() {
            MatrixHP wide = MatrixHP.Zero(2, 3), square = MatrixHP.Identity(2);

            Assert.ThrowsExactly<ArithmeticException>(() => _ = wide.Size);
            Assert.ThrowsExactly<ArgumentException>(() => _ = wide * square);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => wide[.., ..] = square);
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.VConcat(wide, square));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Func((x, y) => x + y, wide, square));
        }

        [TestMethod]
        public void NonFiniteMatricesReturnInvalidDecompositionFactors() {
            MatrixHP matrix = new qdouble[,] { { 1, qdouble.PositiveInfinity }, { 0, 2 } };
            Assert.IsTrue(MatrixHP.IsValid(matrix));
            Assert.IsTrue(MatrixHP.IsInfinity(matrix));
            Assert.IsFalse(MatrixHP.IsFinite(matrix));
            Assert.IsTrue(qdouble.IsPositiveInfinity(matrix.Norm));

            (MatrixHP q, MatrixHP r) = MatrixHP.QR(matrix);
            Assert.IsFalse(MatrixHP.IsValid(q));
            Assert.IsFalse(MatrixHP.IsValid(r));

            (MatrixHP u, VectorHP s, MatrixHP v) = MatrixHP.SVD(matrix);
            Assert.IsFalse(MatrixHP.IsValid(u));
            Assert.IsFalse(VectorHP.IsValid(s));
            Assert.IsFalse(MatrixHP.IsValid(v));
        }
    }
}
