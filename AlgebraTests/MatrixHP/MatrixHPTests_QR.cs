using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void QrReconstructsRegularAndSingularFixtures() {
            Matrix[] fixtures = [.. MatrixTestCases.RegularMatrixs, .. MatrixTestCases.LargeMatrixs, .. MatrixTestCases.SingularMatrixs];
            for (int i = 0; i < fixtures.Length; i++) {
                MatrixHP matrix = fixtures[i];
                (MatrixHP q, MatrixHP r) = MatrixHP.QR(matrix);

                Assert.IsTrue((q * r - matrix).Norm < 1e-56d * qdouble.Max(matrix.Norm, qdouble.One), $"Fixture {i} reconstruction.");
                Assert.IsTrue((q.T * q - MatrixHP.Identity(matrix.Size)).Norm < 1e-56d, $"Fixture {i} orthogonality.");
                for (int row = 0; row < matrix.Size; row++) {
                    for (int column = 0; column < row; column++) {
                        Assert.AreEqual(qdouble.Zero, r[row, column], $"Fixture {i} upper factor.");
                    }
                }
            }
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
        public void QROfZeroHasAnOrthogonalFactor() {
            (MatrixHP q, MatrixHP r) = MatrixHP.QR(MatrixHP.Zero(3));
            Assert.IsTrue(MatrixHP.IsIdentity(q.T * q));
            Assert.IsTrue(MatrixHP.IsZero(r));
        }
    }
}
