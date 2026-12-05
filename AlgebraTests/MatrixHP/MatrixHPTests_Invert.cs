using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class MatrixHPTests {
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
        public void InverseAndSolveSatisfyBothMatrixIdentitiesForRegularFixtures() {
            Matrix[] fixtures = [.. MatrixTestCases.RegularMatrixs, .. MatrixTestCases.LargeMatrixs];
            for (int i = 0; i < fixtures.Length; i++) {
                MatrixHP matrix = fixtures[i];
                MatrixHP inverse = matrix.Inverse;
                MatrixHP identity = MatrixHP.Identity(matrix.Size);
                VectorHP expected = VectorHP.Fill(matrix.Size, -1d);
                expected[0] += qdouble.ScaleB(qdouble.One, -160);

                Assert.IsTrue((matrix * inverse - identity).Norm < 1e-56d, $"Fixture {i} right inverse.");
                Assert.IsTrue((inverse * matrix - identity).Norm < 1e-56d, $"Fixture {i} left inverse.");
                Assert.IsTrue((MatrixHP.Solve(matrix, matrix * expected) - expected).Norm < 1e-56d, $"Fixture {i} solution.");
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
        [DataRow(2)]
        [DataRow(3)]
        public void SmallInverseSurvivesOverflowOfTheScaledDeterminant(int size) {
            Matrix matrix = Matrix.Identity(size);
            matrix[0, 1] = 1d;
            matrix[1, 0] = -1d;
            Matrix expected = Matrix.Identity(size);
            expected[0, 0] = expected[1, 1] = 0.5d;
            expected[0, 1] = -0.5d;
            expected[1, 0] = 0.5d;

            Matrix large = Matrix.ScaleB(matrix, 1023);
            MatrixHP largeHigh = large;

            Assert.AreEqual(expected, Matrix.ScaleB(large.Inverse, 1023));
            Assert.AreEqual((MatrixHP)expected, MatrixHP.ScaleB(largeHigh.Inverse, 1023));
        }

        [TestMethod]
        public void SmallInversePreservesStructuralZerosWhenTheReciprocalOverflows() {
            Matrix matrix = Matrix.ScaleB(Matrix.Identity(2), -1074);
            Matrix inverse = matrix.Inverse;
            MatrixHP highInverse = ((MatrixHP)matrix).Inverse;

            Assert.AreEqual(Matrix.FromDiagonals([ddouble.PositiveInfinity, ddouble.PositiveInfinity]), inverse);
            Assert.AreEqual(MatrixHP.FromDiagonals([qdouble.PositiveInfinity, qdouble.PositiveInfinity]), highInverse);
        }

        [TestMethod]
        [DataRow(1023, 1d, 0d, 1d)]
        [DataRow(-1074, 0d, 0.5d, 0.5d)]
        public void LinearSolvePreservesFiniteResultsAtTheExponentLimits(int exponent, double rhsY, double expectedX, double expectedY) {
            Matrix matrix = Matrix.ScaleB(new double[,] { { 1, 1 }, { -1, 1 } }, exponent);
            Vector rhs = Vector.ScaleB((1d, rhsY), exponent);

            Assert.AreEqual((Vector)(expectedX, expectedY), Matrix.Solve(matrix, rhs));
            Assert.AreEqual((VectorHP)(expectedX, expectedY), MatrixHP.Solve(matrix, rhs));
        }
    }
}
