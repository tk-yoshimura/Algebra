using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void EigenvectorsIncludeAnExactlyDecoupledCoordinate() {
            MatrixHP matrix = new double[,] { { 1d, 1d, 0d }, { 0d, 2d, 0d }, { 0d, 0d, 3d } };
            (qdouble[] eigenvalues, VectorHP[] vectors) = MatrixHP.EigenValueVectorHPs(matrix);

            CollectionAssert.AreEqual(new qdouble[] { 3d, 2d, 1d }, eigenvalues);
            Assert.AreEqual((VectorHP)(0d, 0d, 1d), vectors[0]);
            for (int i = 0; i < vectors.Length; i++) {
                Assert.IsTrue(qdouble.Abs(vectors[i].Norm - 1d) < 1e-58d);
                Assert.IsTrue((matrix * vectors[i] - eigenvalues[i] * vectors[i]).Norm < 1e-58d);
            }
        }

        [TestMethod]
        [DataRow(1, 2)]
        [DataRow(2, 3)]
        [DataRow(3, 4)]
        [DataRow(4, 5)]
        public void SquareInverseAndSolveCoverEachMatrixSizePath(int size, int determinant) {
            MatrixHP full = new double[,] {
                { 2, 1, 0, 0 },
                { 1, 2, 1, 0 },
                { 0, 1, 2, 1 },
                { 0, 0, 1, 2 },
            };
            MatrixHP matrix = full[..size, ..size];
            MatrixHP inverse = matrix.Inverse;
            MatrixHP identity = MatrixHP.Identity(size);
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            VectorHP expected = new VectorHP(precise, 2, -1, 3)[..size];
            VectorHP rhs = matrix * expected;

            Assert.IsTrue(qdouble.Abs(matrix.Det - determinant) < 1e-58);
            Assert.IsTrue((matrix * inverse - identity).Norm < 1e-58);
            Assert.IsTrue((inverse * matrix - identity).Norm < 1e-58);
            Assert.IsTrue((MatrixHP.Solve(matrix, rhs) - expected).Norm < 1e-58);
            Assert.AreEqual(full[..size, ..size], matrix);
        }

        [TestMethod]
        public void LuPermutationAndDeterminantReflectThePivotSwap() {
            MatrixHP matrix = new double[,] {
                { 1, 2, 1, 0 },
                { 2, 1, 0, 0 },
                { 0, 1, 2, 1 },
                { 0, 0, 1, 2 },
            };
            (MatrixHP p, MatrixHP l, MatrixHP u) = MatrixHP.LU(matrix);
            MatrixHP expectedPermutation = new double[,] {
                { 0, 1, 0, 0 },
                { 1, 0, 0, 0 },
                { 0, 0, 1, 0 },
                { 0, 0, 0, 1 },
            };

            Assert.AreEqual(expectedPermutation, p);
            Assert.AreEqual(VectorHP.Fill(4, 1), (VectorHP)l.Diagonals);
            foreach ((int row, int column, qdouble value) in l) {
                if (row < column) {
                    Assert.AreEqual(qdouble.Zero, value);
                }
            }
            foreach ((int row, int column, qdouble value) in u) {
                if (row > column) {
                    Assert.AreEqual(qdouble.Zero, value);
                }
            }
            Assert.IsTrue((p * matrix - l * u).Norm < 1e-58);
            Assert.IsTrue(qdouble.Abs(matrix.Det + 5) < 1e-58);
        }

        [TestMethod]
        public void QrReconstructsADenseMatrixWithOrthogonalColumns() {
            MatrixHP matrix = new double[,] { { 12, -51, 4 }, { 6, 167, -68 }, { -4, 24, -41 } };
            (MatrixHP q, MatrixHP r) = MatrixHP.QR(matrix);

            Assert.AreEqual(qdouble.Zero, r[1, 0]);
            Assert.AreEqual(qdouble.Zero, r[2, 0]);
            Assert.AreEqual(qdouble.Zero, r[2, 1]);
            Assert.IsTrue(r[0, 0] > 0 && r[1, 1] > 0 && r[2, 2] > 0);
            Assert.IsTrue((q * r - matrix).Norm < 1e-58 * matrix.Norm);
            Assert.IsTrue((q.T * q - MatrixHP.Identity(3)).Norm < 1e-58);
        }

        [TestMethod]
        public void PositiveSymmetricInverseAndSolveRetainLowBits() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            MatrixHP matrix = new double[,] { { 7, 2, 1 }, { 2, 6, 2 }, { 1, 2, 5 } };
            VectorHP expected = (precise, 2, -3);
            MatrixHP inverse = MatrixHP.InversePositiveSymmetric(matrix);
            VectorHP solution = MatrixHP.SolvePositiveSymmetric(matrix, matrix * expected);

            Assert.IsTrue(MatrixHP.IsSymmetric(inverse));
            Assert.IsTrue((matrix * inverse - MatrixHP.Identity(3)).Norm < 1e-58);
            Assert.IsTrue((solution - expected).Norm < 1e-58);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void RectangularInverseSatisfiesTheMoorePenroseConditions(bool transpose) {
            MatrixHP tall = new double[,] { { 2, -1 }, { 3, 4 }, { -2, 5 } };
            MatrixHP matrix = transpose ? tall.T : tall;
            MatrixHP inverse = matrix.Inverse;
            MatrixHP columnProjection = matrix * inverse;
            MatrixHP rowProjection = inverse * matrix;

            Assert.AreEqual((matrix.Columns, matrix.Rows), inverse.Shape);
            Assert.IsTrue((columnProjection * matrix - matrix).Norm < 1e-58);
            Assert.IsTrue((rowProjection * inverse - inverse).Norm < 1e-58);
            Assert.IsTrue((columnProjection - columnProjection.T).Norm < 1e-58);
            Assert.IsTrue((rowProjection - rowProjection.T).Norm < 1e-58);
        }

        [TestMethod]
        public void SvdOfAWideMatrixReconstructsItWithOrthonormalFactors() {
            MatrixHP matrix = new double[,] { { 2, -1, 3 }, { 1, 4, -2 } };
            (MatrixHP u, VectorHP s, MatrixHP v) = MatrixHP.SVD(matrix);

            Assert.AreEqual((2, 2), u.Shape);
            Assert.AreEqual((3, 3), v.Shape);
            Assert.AreEqual(2, s.Dim);
            Assert.IsTrue(s[0] > s[1] && s[1] > 0);

            MatrixHP sigma = new qdouble[,] { { s[0], 0, 0 }, { 0, s[1], 0 } };
            Assert.IsTrue((u * sigma * v.T - matrix).Norm < 1e-58);
            Assert.IsTrue((u.T * u - MatrixHP.Identity(2)).Norm < 1e-58);
            Assert.IsTrue((v.T * v - MatrixHP.Identity(3)).Norm < 1e-58);
            Assert.IsTrue(qdouble.Abs(s.SquareNorm - 35) < 1e-58);
        }

        [TestMethod]
        public void EigenpairsOfTridiagonalMatrixMatchKnownEigenvalues() {
            MatrixHP matrix = new double[,] { { 2, 1, 0 }, { 1, 2, 1 }, { 0, 1, 2 } };
            qdouble sqrtTwo = qdouble.Sqrt(2);
            VectorHP expected = (2 + sqrtTwo, 2, 2 - sqrtTwo);
            (qdouble[] values, VectorHP[] vectors) = MatrixHP.EigenValueVectorHPs(matrix);

            Assert.IsTrue((expected - values).Norm < 1e-58);
            CollectionAssert.AreEqual(values, MatrixHP.EigenValues(matrix));
            for (int i = 0; i < values.Length; i++) {
                Assert.IsTrue((matrix * vectors[i] - values[i] * vectors[i]).Norm < 1e-58, $"Eigenpair {i} has a large residual.");
                Assert.IsTrue(qdouble.Abs(vectors[i].Norm - 1) < 1e-58, $"Eigenvector {i} does not have unit length.");
            }
        }

        [TestMethod]
        public void SingularSquareMatrixHasZeroDeterminantAndInvalidInverse() {
            MatrixHP matrix = MatrixHP.Fill(4, 1);

            Assert.AreEqual(qdouble.Zero, matrix.Det);
            Assert.IsFalse(MatrixHP.IsRegular(matrix));
            Assert.IsFalse(MatrixHP.IsValid(matrix.Inverse));
            Assert.IsFalse(VectorHP.IsValid(MatrixHP.Solve(matrix, VectorHP.Fill(4, 1))));
        }

        [TestMethod]
        public void PivotedEliminationUsesTheThresholdOfEachPrecision() {
            ddouble small = ddouble.Ldexp(ddouble.One, -150);
            Matrix matrix = Matrix.FromDiagonals([1, small, 1, 1]);
            MatrixHP matrixHP = matrix;
            Vector rhs = (1, small, 1, 1);

            Assert.AreEqual(ddouble.Zero, matrix.Det);
            Assert.IsFalse(Vector.IsValid(Matrix.Solve(matrix, rhs)));
            Assert.IsFalse(Matrix.IsValid(matrix.Inverse));

            Assert.AreEqual((qdouble)small, matrixHP.Det);
            Assert.AreEqual((VectorHP)(1, 1, 1, 1), MatrixHP.Solve(matrixHP, rhs));
            Assert.IsTrue(MatrixHP.IsIdentity(matrixHP * matrixHP.Inverse));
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

        [TestMethod]
        public void PositiveSymmetricOperationsRejectAnIndefiniteMatrix() {
            MatrixHP matrix = new double[,] { { 1, 2 }, { 2, 1 } };
            VectorHP rhs = (3, 4);

            Assert.IsTrue(MatrixHP.IsSymmetric(matrix));
            Assert.IsFalse(MatrixHP.IsFinite(MatrixHP.Cholesky(matrix)));
            Assert.IsFalse(MatrixHP.IsValid(MatrixHP.InversePositiveSymmetric(matrix)));
            Assert.IsFalse(VectorHP.IsValid(MatrixHP.SolvePositiveSymmetric(matrix, rhs)));
        }
    }
}
