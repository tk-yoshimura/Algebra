using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void LuReconstructsRegularFixturesWithTriangularFactors() {
            Matrix[] fixtures = [.. MatrixTestCases.RegularMatrixs, .. MatrixTestCases.LargeMatrixs];
            for (int i = 0; i < fixtures.Length; i++) {
                MatrixHP matrix = fixtures[i];
                (MatrixHP permutation, MatrixHP lower, MatrixHP upper) = MatrixHP.LU(matrix);

                Assert.IsTrue(MatrixHP.IsIdentity(permutation * permutation.T), $"Fixture {i} permutation.");
                CollectionAssert.AreEqual((qdouble[])VectorHP.Fill(matrix.Size, 1d), lower.Diagonals, $"Fixture {i} lower diagonal.");
                for (int row = 0; row < matrix.Size; row++) {
                    for (int column = 0; column < row; column++) {
                        Assert.AreEqual(qdouble.Zero, lower[column, row], $"Fixture {i} lower factor.");
                        Assert.AreEqual(qdouble.Zero, upper[row, column], $"Fixture {i} upper factor.");
                    }
                }
                Assert.IsTrue((permutation * matrix - lower * upper).Norm < 1e-56d * matrix.Norm, $"Fixture {i} reconstruction.");
            }
        }

        [TestMethod]
        public void LuReportsSingularFixtures() {
            Matrix[] fixtures = MatrixTestCases.SingularMatrixs;
            for (int i = 0; i < fixtures.Length; i++) {
                MatrixHP matrix = fixtures[i];
                (MatrixHP permutation, MatrixHP lower, MatrixHP upper) = MatrixHP.LU(matrix);

                Assert.IsTrue(MatrixHP.IsIdentity(permutation), $"Fixture {i} permutation.");
                Assert.IsFalse(MatrixHP.IsValid(lower), $"Fixture {i} lower factor.");
                Assert.IsTrue(MatrixHP.IsZero(upper), $"Fixture {i} upper factor.");
                Assert.AreEqual(qdouble.Zero, matrix.Det, $"Fixture {i} determinant.");
            }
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
    }
}
