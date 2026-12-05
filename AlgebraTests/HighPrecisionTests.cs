using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    [TestClass]
    public class HighPrecisionTests {
        [TestMethod]
        [DataRow("op_Addition")]
        [DataRow("op_Subtraction")]
        [DataRow("op_Multiply")]
        [DataRow("op_Division")]
        public void MixedScalarOverloadsHaveExactParameterTypes(string operation) {
            foreach (Type type in new[] { typeof(VectorHP), typeof(MatrixHP) }) {
                foreach (Type scalar in new[] { typeof(ddouble), typeof(double) }) {
                    Assert.AreEqual(type, type.GetMethod(operation, [type, scalar])?.ReturnType);
                    Assert.AreEqual(type, type.GetMethod(operation, [scalar, type])?.ReturnType);
                }
            }
        }

        [TestMethod]
        [DataRow(1.1d)]
        [DataRow(-3.75d)]
        public void DoubleScalarArithmeticPreservesLowBitsInBothOperandOrders(double scalar) {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            qdouble high = scalar + delta;
            VectorHP vector = (high, -high);
            MatrixHP matrix = new qdouble[,] { { high, -high } };

            VectorHP sum = (high + scalar, -delta);
            VectorHP difference = (delta, -high - scalar);
            VectorHP product = (high * scalar, -high * scalar);
            VectorHP quotient = (high / scalar, -high / scalar);
            VectorHP scalarQuotient = (scalar / high, scalar / -high);

            Assert.AreEqual(sum, vector + scalar);
            Assert.AreEqual(sum, scalar + vector);
            Assert.AreEqual(difference, vector - scalar);
            Assert.AreEqual(-difference, scalar - vector);
            Assert.AreEqual(product, vector * scalar);
            Assert.AreEqual(product, scalar * vector);
            Assert.AreEqual(quotient, vector / scalar);
            Assert.AreEqual(scalarQuotient, scalar / vector);

            Assert.AreEqual(sum, (matrix + scalar)[0, ..]);
            Assert.AreEqual(sum, (scalar + matrix)[0, ..]);
            Assert.AreEqual(difference, (matrix - scalar)[0, ..]);
            Assert.AreEqual(-difference, (scalar - matrix)[0, ..]);
            Assert.AreEqual(product, (matrix * scalar)[0, ..]);
            Assert.AreEqual(product, (scalar * matrix)[0, ..]);
            Assert.AreEqual(quotient, (matrix / scalar)[0, ..]);
            Assert.AreEqual(scalarQuotient, (scalar / matrix)[0, ..]);
        }

        [TestMethod]
        public void DoubleScalarDivisionHandlesSubnormalOperands() {
            double small = double.ScaleB(1d, -1050);
            VectorHP vector = (small, 2d * small);
            MatrixHP matrix = new qdouble[,] { { small, 2d * small } };

            Assert.AreEqual((VectorHP)(1, 2), vector / small);
            Assert.AreEqual((VectorHP)(1, 0.5d), small / vector);
            Assert.AreEqual((VectorHP)(1, 2), (matrix / small)[0, ..]);
            Assert.AreEqual((VectorHP)(1, 0.5d), (small / matrix)[0, ..]);
        }

        [TestMethod]
        public void IntegerScalarArithmeticPreservesAllSixtyFourBits() {
            const long signed = long.MinValue + 1;
            const ulong unsigned = ulong.MaxValue;
            ddouble exactSigned = signed, exactUnsigned = unsigned;
            VectorHP vector = (2, -4);
            MatrixHP matrix = new qdouble[,] { { 2, -4 } };

            Assert.AreEqual(vector + exactSigned, vector + signed);
            Assert.AreEqual(exactSigned - vector, signed - vector);
            Assert.AreEqual(vector * exactSigned, vector * signed);
            Assert.AreEqual(exactSigned / vector, signed / vector);
            Assert.AreEqual(exactUnsigned + vector, unsigned + vector);
            Assert.AreEqual(vector - exactUnsigned, vector - unsigned);
            Assert.AreEqual(exactUnsigned * vector, unsigned * vector);
            Assert.AreEqual(vector / exactUnsigned, vector / unsigned);

            Assert.AreEqual(exactSigned + matrix, signed + matrix);
            Assert.AreEqual(matrix - exactSigned, matrix - signed);
            Assert.AreEqual(exactSigned * matrix, signed * matrix);
            Assert.AreEqual(matrix / exactSigned, matrix / signed);
            Assert.AreEqual(matrix + exactUnsigned, matrix + unsigned);
            Assert.AreEqual(exactUnsigned - matrix, unsigned - matrix);
            Assert.AreEqual(matrix * exactUnsigned, matrix * unsigned);
            Assert.AreEqual(exactUnsigned / matrix, unsigned / matrix);
        }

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

        [TestMethod]
        public void CrossProductChecksBothDimensions() {
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Cross((1, 2, 3), (1, 2)));
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Cross((1, 2, 3), (1, 2, 3, 4)));
        }
    }
}
