using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void EigenpairsSatisfyTheEigenvalueEquationForSharedFixtures() {
            Matrix[] fixtures = [.. MatrixTestCases.N2Matrixs, .. MatrixTestCases.PositiveMatrixs];
            for (int i = 0; i < fixtures.Length; i++) {
                MatrixHP matrix = fixtures[i];
                (qdouble[] values, VectorHP[] vectors) = MatrixHP.EigenValueVectorHPs(matrix, precision_level: 16 * matrix.Size);
                qdouble norm = qdouble.Max(matrix.Norm, qdouble.One);

                Assert.HasCount(matrix.Size, values, $"Fixture {i} eigenvalue count.");
                Assert.HasCount(matrix.Size, vectors, $"Fixture {i} eigenvector count.");
                qdouble trace = qdouble.Zero;
                for (int j = 0; j < values.Length; j++) {
                    trace += values[j];
                    Assert.IsTrue(qdouble.Abs(vectors[j].Norm - 1d) < 1e-56d, $"Fixture {i}, vector {j} norm.");
                    Assert.IsTrue((matrix * vectors[j] - values[j] * vectors[j]).Norm < 1e-56d * norm,
                        $"Fixture {i}, eigenpair {j} residual.");
                }
                Assert.IsTrue(qdouble.Abs(trace - matrix.Trace) < 1e-56d * norm, $"Fixture {i} trace.");
            }
        }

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
        public void EigenvalueIterationPreservesAnAlreadyDecoupledRow() {
            MatrixHP matrix = new double[,] { { 0, 0, 1 }, { 1, 0, 0 }, { 0, 0, 1 } };
            (qdouble[] eigenvalues, VectorHP[] vectors) = MatrixHP.EigenValueVectorHPs(matrix);
            CollectionAssert.AreEqual(new qdouble[] { 1, 0, 0 }, eigenvalues);
            CollectionAssert.AreEqual(eigenvalues, MatrixHP.EigenValues(matrix));
            for (int i = 0; i < eigenvalues.Length; i++) {
                Assert.IsTrue((matrix * vectors[i] - eigenvalues[i] * vectors[i]).Norm < 1e-10);
            }
        }
    }
}
