using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void CholeskyOperationsReconstructPositiveDefiniteFixtures() {
            Matrix[] fixtures = MatrixTestCases.PositiveMatrixs;
            for (int i = 0; i < fixtures.Length; i++) {
                MatrixHP matrix = fixtures[i];
                MatrixHP lower = MatrixHP.Cholesky(matrix);
                MatrixHP inverse = MatrixHP.InversePositiveSymmetric(matrix);
                VectorHP expected = VectorHP.Fill(matrix.Size, 1d);
                expected[0] += qdouble.ScaleB(qdouble.One, -160);
                VectorHP solution = MatrixHP.SolvePositiveSymmetric(matrix, matrix * expected);

                Assert.IsTrue((lower * lower.T - matrix).Norm < 1e-56d * matrix.Norm, $"Fixture {i} reconstruction.");
                for (int row = 0; row < matrix.Size; row++) {
                    Assert.IsTrue(lower[row, row] > 0d, $"Fixture {i} positive diagonal.");
                    for (int column = 0; column < row; column++) {
                        Assert.AreEqual(qdouble.Zero, lower[column, row], $"Fixture {i} lower factor.");
                    }
                }
                Assert.IsTrue(MatrixHP.IsSymmetric(inverse), $"Fixture {i} inverse symmetry.");
                Assert.IsTrue((matrix * inverse - MatrixHP.Identity(matrix.Size)).Norm < 1e-56d, $"Fixture {i} inverse.");
                Assert.IsTrue((solution - expected).Norm < 1e-56d, $"Fixture {i} solution.");
            }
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
