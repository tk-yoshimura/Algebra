using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    [TestClass]
    public class HighPrecisionTests {
        [TestMethod]
        public void ZeroAndUnsetElements() {
            qdouble[,] elements = new qdouble[2, 2];
            elements[1, 1] = qdouble.One;
            MatrixHP matrix = elements;
            Assert.IsNull(elements[0, 1]);
            Assert.AreEqual(qdouble.Zero, matrix[0, 1]);
            Assert.IsTrue(MatrixHP.IsZero(MatrixHP.Zero(2)));
            Assert.IsTrue(VectorHP.IsZero(VectorHP.Zero(2)));
            Assert.IsTrue(MatrixHP.IsIdentity(MatrixHP.FromDiagonals([1, 1])));

            VectorHP vector = new qdouble[] { qdouble.One, null };
            vector.X = null;
            Assert.IsTrue(VectorHP.IsZero(vector));
            Assert.IsTrue(qdouble.IsNaN(VectorHP.Zero(0).Mean));
        }

        [TestMethod]
        public void AggregatesKeepQuadrupleDoublePrecision() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            VectorHP vector = new(1 + delta, -qdouble.One);
            Assert.AreEqual(delta, vector.Sum);
            Assert.AreEqual(qdouble.Ldexp(delta, -1), vector.Mean);
            Assert.AreEqual(-qdouble.One, vector.Min);
            Assert.AreEqual(1 + delta, vector.Max);
        }

        [TestMethod]
        public void TriangularDecompositionsAndSolving() {
            MatrixHP matrix = new double[,] { { 4, 2, 0 }, { 2, 5, 2 }, { 0, 2, 5 } };
            MatrixHP chol = MatrixHP.Cholesky(matrix);
            Assert.AreEqual(matrix, chol * chol.T);

            MatrixHP pivoted = matrix[new[] { 2, 0, 1 }, ..];
            (MatrixHP p, MatrixHP l, MatrixHP u) = MatrixHP.LU(pivoted);
            Assert.IsTrue((p * pivoted - l * u).Norm < 1e-58);
            VectorHP expected = (1, 2, 3);
            Assert.IsTrue((MatrixHP.Solve(pivoted, pivoted * expected) - expected).Norm < 1e-58);
        }

        [TestMethod]
        public void QROfZeroHasAnOrthogonalFactor() {
            (MatrixHP q, MatrixHP r) = MatrixHP.QR(MatrixHP.Zero(3));
            Assert.IsTrue(MatrixHP.IsIdentity(q.T * q));
            Assert.IsTrue(MatrixHP.IsZero(r));
        }

        [TestMethod]
        public void SvdRetainsSmallSingularValuesAndOrthogonality() {
            qdouble offDiagonal = qdouble.Ldexp(qdouble.One, -120);
            qdouble small = qdouble.Ldexp(qdouble.One, -130);
            MatrixHP matrix = new qdouble[,] { { 1, offDiagonal }, { 0, small } };
            (MatrixHP u, VectorHP s, MatrixHP v) = MatrixHP.SVD(matrix);

            Assert.IsTrue(qdouble.Abs(s[1] / small - 1) < 1e-58);
            Assert.IsTrue((u.T * u - MatrixHP.Identity(2)).Norm < 1e-58);
            Assert.IsTrue((v.T * v - MatrixHP.Identity(2)).Norm < 1e-58);
            Assert.IsTrue((u * MatrixHP.FromDiagonals(s) * v.T - matrix).Norm < 1e-58);
        }

        [TestMethod]
        public void SvdBuildsAnOrthogonalBasisForARankDeficientMatrix() {
            MatrixHP matrix = new double[,] { { 1, 1, 1 }, { 2, 2, 2 }, { 3, 3, 3 }, { 4, 4, 4 } };
            (MatrixHP u, VectorHP s, MatrixHP v) = MatrixHP.SVD(matrix);

            Assert.AreEqual(qdouble.Zero, s[1]);
            Assert.AreEqual(qdouble.Zero, s[2]);
            Assert.IsTrue((u.T * u - MatrixHP.Identity(4)).Norm < 1e-58);
            Assert.IsTrue((v.T * v - MatrixHP.Identity(3)).Norm < 1e-58);
            Assert.IsTrue((u[.., ..3] * MatrixHP.FromDiagonals(s) * v.T - matrix).Norm < 1e-58);
        }

        [TestMethod]
        public void EigenPairsOfScaledMatrixAndNearDiagonalMatrix() {
            MatrixHP matrix = new double[,] { { 2, 1 }, { 1, 2 } };
            MatrixHP scaled = MatrixHP.ScaleB(matrix, 600);
            qdouble[] values = MatrixHP.EigenValues(scaled);
            Assert.AreEqual((qdouble)3d, qdouble.Ldexp(values[0], -600));
            Assert.AreEqual(qdouble.One, qdouble.Ldexp(values[1], -600));

            qdouble offDiagonal = qdouble.Ldexp(qdouble.One, -150);
            MatrixHP triangular = new qdouble[,] { { 1, 0 }, { offDiagonal, 2 } };
            (qdouble[] eigenvalues, VectorHP[] vectors) = MatrixHP.EigenValueVectorHPs(triangular);
            for (int i = 0; i < eigenvalues.Length; i++) {
                Assert.IsTrue((triangular * vectors[i] - eigenvalues[i] * vectors[i]).Norm < 1e-58);
                Assert.IsTrue(qdouble.Abs(vectors[i].Norm - 1) < 1e-58);
            }
        }

        [TestMethod]
        public void ScalarDivisionAndNormalizationAtSmallExponents() {
            qdouble small = qdouble.Ldexp(qdouble.One, -1050);
            VectorHP vector = new(small, small);
            Assert.AreEqual(new VectorHP(1d, 1d), vector / small);
            Assert.IsTrue(qdouble.Abs(vector.Normal.Norm - 1) < 1e-58);
        }

        [TestMethod]
        public void EigenvalueIterationPreservesAnAlreadyDecoupledRow() {
            MatrixHP matrix = new double[,] { { 0, 0, 1 }, { 1, 0, 0 }, { 0, 0, 1 } };
            (qdouble[] eigenvalues, VectorHP[] vectors) = MatrixHP.EigenValueVectorHPs(matrix);
            CollectionAssert.AreEqual(new qdouble[] { 1, 0, 0 }, eigenvalues);
            CollectionAssert.AreEqual(eigenvalues, MatrixHP.EigenValues(matrix));
            for (int i = 0; i < eigenvalues.Length; i++) {
                Assert.IsTrue((matrix * vectors[i] - eigenvalues[i] * vectors[i]).Norm < 1e-10);
            }
        }

        [TestMethod]
        public void RectangularInverseWithLargeAndSmallScaling() {
            MatrixHP matrix = new double[,] { { 1, 2 }, { 3, 4 }, { 5, 6 } };
            foreach (int exponent in new[] { -600, 600 }) {
                MatrixHP scaled = MatrixHP.ScaleB(matrix, exponent);
                MatrixHP inverse = MatrixHP.ScaleB(scaled.Inverse, exponent);
                Assert.IsTrue((inverse * matrix - MatrixHP.Identity(2)).Norm < 1e-58);

                MatrixHP wideInverse = MatrixHP.ScaleB(scaled.T.Inverse, exponent);
                Assert.IsTrue((matrix.T * wideInverse - MatrixHP.Identity(2)).Norm < 1e-58);
            }
        }

        [TestMethod]
        public void CrossProductChecksBothDimensions() {
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Cross((1, 2, 3), (1, 2)));
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Cross((1, 2, 3), (1, 2, 3, 4)));
        }
    }
}
