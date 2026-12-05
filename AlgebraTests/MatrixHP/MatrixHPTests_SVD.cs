using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void SvdReconstructsRegularAndSingularFixtures() {
            Matrix[] regular = MatrixTestCases.RegularMatrixs, singular = MatrixTestCases.SingularMatrixs;
            for (int i = 0; i < regular.Length; i++) {
                AssertSvdReconstruction(regular[i], $"Regular fixture {i}.");
            }
            for (int i = 0; i < singular.Length; i++) {
                VectorHP singularValues = AssertSvdReconstruction(singular[i], $"Singular fixture {i}.");
                Assert.AreEqual(qdouble.Zero, singularValues[^1], $"Singular fixture {i} final singular value.");
            }
        }

        [TestMethod]
        public void SvdReconstructsDenseSquareAndRectangularFixtures() {
            AssertSvdReconstruction(MatrixTestCases.LargeMatrixs[0], "Dense square fixture.");
            MatrixHP tall = MatrixTestCases.LargeMatrixs[1][.., ..6];
            AssertSvdReconstruction(tall, "Dense tall fixture.");
            AssertSvdReconstruction(tall.T, "Dense wide fixture.");
        }

        private static VectorHP AssertSvdReconstruction(MatrixHP matrix, string fixture) {
            (MatrixHP u, VectorHP s, MatrixHP v) = MatrixHP.SVD(matrix);
            MatrixHP sigma = MatrixHP.Zero(matrix.Rows, matrix.Columns);
            Assert.AreEqual(int.Min(matrix.Rows, matrix.Columns), s.Dim, fixture);
            for (int i = 0; i < s.Dim; i++) {
                Assert.IsTrue(s[i] >= 0d, $"{fixture} Singular values must be nonnegative.");
                if (i > 0) {
                    Assert.IsTrue(s[i - 1] >= s[i], $"{fixture} Singular values must be descending.");
                }
                sigma[i, i] = s[i];
            }

            Assert.IsTrue((u * sigma * v.T - matrix).Norm < 1e-56d * qdouble.Max(matrix.Norm, qdouble.One), $"{fixture} Reconstruction.");
            Assert.IsTrue((u.T * u - MatrixHP.Identity(matrix.Rows)).Norm < 1e-56d, $"{fixture} Left orthogonality.");
            Assert.IsTrue((v.T * v - MatrixHP.Identity(matrix.Columns)).Norm < 1e-56d, $"{fixture} Right orthogonality.");
            return s;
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
    }
}
