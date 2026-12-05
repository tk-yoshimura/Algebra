using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class MatrixTests {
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
