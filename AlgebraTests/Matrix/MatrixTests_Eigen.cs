using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class MatrixTests {
        [TestMethod]
        public void InverseIterationKeepsAFiniteVectorWhenTheNextStepOverflows() {
            // The middle eigenvalue's shift leaves a finite inverse whose first row is near the exponent limit.
            double gap = double.ScaleB(17d, -954);
            ddouble eigenvalue = ddouble.ScaleB(ddouble.One, -74) - gap;
            Matrix matrix = new ddouble[,] { { 0d, 1d, 0d }, { 0d, eigenvalue, -1d }, { 0d, 0d, 1d } };
            MatrixHP high = matrix;

            Matrix inverse = Matrix.DiagonalAdd(matrix, gap).Inverse;
            MatrixHP highInverse = MatrixHP.DiagonalAdd(high, gap).Inverse;
            Vector seed = (0.125d, 1d, 0.125d);
            VectorHP highSeed = seed;
            Assert.IsTrue(Matrix.IsFinite(inverse));
            Assert.IsTrue(MatrixHP.IsFinite(highInverse));
            Assert.IsFalse(Vector.IsFinite(inverse * seed.Normal));
            Assert.IsFalse(VectorHP.IsFinite(highInverse * highSeed.Normal));

            (ddouble[] values, Vector[] vectors) = Matrix.EigenValueVectors(matrix);
            (qdouble[] highValues, VectorHP[] highVectors) = MatrixHP.EigenValueVectorHPs(high);

            CollectionAssert.AreEqual(new ddouble[] { 1d, eigenvalue, 0d }, values);
            CollectionAssert.AreEqual(new qdouble[] { 1d, eigenvalue, 0d }, highValues);
            Assert.IsTrue(Vector.IsFinite(vectors[1]));
            Assert.IsTrue(VectorHP.IsFinite(highVectors[1]));
            Assert.IsTrue(ddouble.Abs(vectors[1].Norm - 1d) < 1e-29d);
            Assert.IsTrue(qdouble.Abs(highVectors[1].Norm - 1d) < 1e-60d);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void NearlyTriangularEigenpairsHaveSmallResidualsWithSubnormalCoupling(bool transpose) {
            const int couplingExponent = -540;
            ddouble smallest = double.Epsilon;
            Matrix matrix = new ddouble[,] { { ddouble.One + smallest, double.ScaleB(1d, couplingExponent) }, { smallest, 1d } };
            if (transpose) {
                matrix = matrix.T;
            }
            MatrixHP high = matrix;

            (ddouble[] values, Vector[] vectors) = Matrix.EigenValueVectors(matrix);
            (qdouble[] highValues, VectorHP[] highVectors) = MatrixHP.EigenValueVectorHPs(high);

            for (int i = 0; i < values.Length; i++) {
                Assert.IsTrue(ddouble.Abs(values[i] - 1d) < 1e-29d);
                Assert.IsTrue(qdouble.Abs(highValues[i] - 1d) < 1e-60d);
                Assert.IsTrue(ddouble.Abs(vectors[i].Norm - 1d) < 1e-29d);
                Assert.IsTrue(qdouble.Abs(highVectors[i].Norm - 1d) < 1e-60d);
                Assert.IsTrue(Vector.ScaleB(matrix * vectors[i] - values[i] * vectors[i], -couplingExponent).Norm < 1e-29d);
                Assert.IsTrue(VectorHP.ScaleB(high * highVectors[i] - highValues[i] * highVectors[i], -couplingExponent).Norm < 1e-60d);
            }
        }

        [TestMethod]
        [DataRow(-600, -600)]
        [DataRow(900, -900)]
        [DataRow(-900, 900)]
        public void TwoByTwoEigenpairsRetainSmallOrUnbalancedCouplings(int upperExponent, int lowerExponent) {
            double upper = double.ScaleB(1d, upperExponent), lower = double.ScaleB(1d, lowerExponent);
            double coupling = double.ScaleB(1d, (upperExponent + lowerExponent) / 2);
            Matrix matrix = new double[,] { { 1, upper }, { lower, 1 } };
            (ddouble[] values, Vector[] vectors) = Matrix.EigenValueVectors(matrix);
            (qdouble[] highValues, VectorHP[] highVectors) = MatrixHP.EigenValueVectorHPs(matrix);

            CollectionAssert.AreEqual(new ddouble[] { ddouble.One + coupling, ddouble.One - coupling }, values);
            CollectionAssert.AreEqual(new qdouble[] { qdouble.One + coupling, qdouble.One - coupling }, highValues);
            for (int i = 0; i < values.Length; i++) {
                ddouble expectedRatio = i == 0 ? coupling / (ddouble)upper : -coupling / (ddouble)upper;
                ddouble ratio = upperExponent >= lowerExponent ? vectors[i][1] / vectors[i][0] : vectors[i][0] / vectors[i][1];
                qdouble highRatio = upperExponent >= lowerExponent ? highVectors[i][1] / highVectors[i][0] : highVectors[i][0] / highVectors[i][1];
                if (upperExponent < lowerExponent) {
                    expectedRatio = (i == 0 ? coupling : -coupling) / (ddouble)lower;
                }
                Assert.IsTrue(ddouble.Abs(ratio / expectedRatio - 1d) < 1e-29d);
                Assert.IsTrue(qdouble.Abs(highRatio / expectedRatio - 1d) < 1e-60d);
            }
        }

        [TestMethod]
        [DataRow(-600)]
        [DataRow(600)]
        public void EigenvaluesOfScaled2x2MatrixAgreeAcrossPrecisions(int exponent) {
            Matrix matrix = Matrix.ScaleB(new double[,] { { 2, 1 }, { 1, 2 } }, exponent);
            ddouble[] values = Matrix.EigenValues(matrix);
            qdouble[] valuesHP = MatrixHP.EigenValues(matrix);

            Assert.AreEqual((ddouble)3, ddouble.Ldexp(values[0], -exponent));
            Assert.AreEqual(ddouble.One, ddouble.Ldexp(values[1], -exponent));
            Assert.AreEqual((qdouble)3, qdouble.Ldexp(valuesHP[0], -exponent));
            Assert.AreEqual(qdouble.One, qdouble.Ldexp(valuesHP[1], -exponent));
        }

        [TestMethod()]
        public void EigenValuesTest() {
            Matrix matrix = new double[,] { { 1, 2 }, { 4, 5 } };
            ddouble[] eigen_values = Matrix.EigenValues(matrix);

            Assert.IsTrue(ddouble.Abs(eigen_values[0] - (3 + 2 * ddouble.Sqrt(3))) < 1e-29);
            Assert.IsTrue(ddouble.Abs(eigen_values[1] - (3 - 2 * ddouble.Sqrt(3))) < 1e-29);
        }

        [TestMethod()]
        public void EigenValuesEyeTest() {
            Matrix matrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 1, 0 } };
            ddouble[] eigen_values = Matrix.EigenValues(matrix);

            Assert.IsTrue(ddouble.Abs(eigen_values[0] - 1) < 1e-29);
            Assert.IsTrue(ddouble.Abs(eigen_values[1] - 1) < 1e-29);
        }

        [TestMethod()]
        public void EigenValuesEyeEpsTest() {
            Matrix matrix = new double[,] { { 1, 1e-30, 0 }, { 1e-30, 1, 2e-30 }, { 0, 1, 1e-30 } };
            ddouble[] eigen_values = Matrix.EigenValues(matrix);

            Assert.IsTrue(ddouble.Abs(eigen_values[0] - 1) < 1e-29);
            Assert.IsTrue(ddouble.Abs(eigen_values[1] - 1) < 1e-29);
        }

        [TestMethod()]
        public void EigenVectorTest() {
            Matrix.EigenValueVectors(new Matrix(new double[,] { { 32, -4, 3 }, { 0, 16, 2 }, { -1, 1, 26 } }));

            foreach (Matrix matrix in MatrixTestCases.N2Matrixs) {
                Console.WriteLine($"test: {matrix}");

                Matrix matrix_scaled = Matrix.ScaleB(matrix, -matrix.MaxExponent);

                (ddouble[] eigen_values, Vector[] eigen_vectors) = Matrix.EigenValueVectors(matrix_scaled);
                Vector eigen_values_expected = Matrix.EigenValues(matrix_scaled);

                Assert.IsTrue((eigen_values - eigen_values_expected).Norm < 1e-25);

                for (int i = 0; i < matrix_scaled.Size; i++) {
                    ddouble eigen_value = eigen_values[i];
                    Vector eigen_vector = eigen_vectors[i];

                    Assert.IsTrue((matrix_scaled * eigen_vector - eigen_value * eigen_vector).Norm < 1e-28);
                }
            }

            foreach (Matrix matrix in MatrixTestCases.PositiveMatrixs) {
                Console.WriteLine($"test: {matrix}");

                Matrix matrix_scaled = Matrix.ScaleB(matrix, -matrix.MaxExponent);

                (ddouble[] eigen_values, Vector[] eigen_vectors) = Matrix.EigenValueVectors(matrix_scaled);
                Vector eigen_values_expected = Matrix.EigenValues(matrix_scaled);

                Assert.IsTrue((eigen_values - eigen_values_expected).Norm < 1e-25);

                for (int i = 0; i < matrix_scaled.Size; i++) {
                    ddouble eigen_value = eigen_values[i];
                    Vector eigen_vector = eigen_vectors[i];

                    Assert.IsTrue((matrix_scaled * eigen_vector - eigen_value * eigen_vector).Norm < 1e-28);
                }
            }

            foreach (Matrix matrix in MatrixTestCases.SingularMatrixs[..14]) {
                Console.WriteLine($"test: {matrix}");

                Matrix matrix_scaled = Matrix.ScaleB(matrix, -matrix.MaxExponent);

                (ddouble[] eigen_values, Vector[] eigen_vectors) = Matrix.EigenValueVectors(matrix_scaled);
                Vector eigen_values_expected = Matrix.EigenValues(matrix_scaled);

                Assert.IsTrue((eigen_values - eigen_values_expected).Norm < 1e-25);

                for (int i = 0; i < matrix_scaled.Size; i++) {
                    ddouble eigen_value = eigen_values[i];
                    Vector eigen_vector = eigen_vectors[i];

                    Assert.IsTrue((matrix_scaled * eigen_vector - eigen_value * eigen_vector).Norm < 1e-10);
                }
            }
        }

        [TestMethod()]
        public void EigenVectorEyeTest() {
            Matrix matrix = new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };

            (ddouble[] eigen_values, Vector[] eigen_vectors) = Matrix.EigenValueVectors(matrix);

            Assert.AreEqual(new Matrix(new double[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }), matrix);

            for (int i = 0; i < matrix.Size; i++) {
                ddouble eigen_value = eigen_values[i];
                Vector eigen_vector = eigen_vectors[i];

                Assert.IsTrue((matrix * eigen_vector - eigen_value * eigen_vector).Norm < 1e-15);
            }
        }

        [TestMethod()]
        public void EigenVectorEyeEpsTest() {
            Matrix matrix = new double[,] { { 1, 1e-30, 0 }, { 1e-30, 1, 2e-30 }, { 0, 1e-30, 1 } };

            (ddouble[] eigen_values, Vector[] eigen_vectors) = Matrix.EigenValueVectors(matrix);

            Assert.AreEqual(new double[,] { { 1, 1e-30, 0 }, { 1e-30, 1, 2e-30 }, { 0, 1e-30, 1 } }, matrix);

            for (int i = 0; i < matrix.Size; i++) {
                ddouble eigen_value = eigen_values[i];
                Vector eigen_vector = eigen_vectors[i];

                Assert.IsTrue((matrix * eigen_vector - eigen_value * eigen_vector).Norm < 1e-15);
            }
        }
    }
}
