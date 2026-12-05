using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Linq;

namespace AlgebraTests {
    [TestClass]
    public partial class MatrixHPTests {
        [TestMethod]
        public void DoubleDoubleArrayConversionPreservesRectangularShapeAndCopiesStorage() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);
            qdouble highValue = widenedValue + qdouble.Ldexp(qdouble.One, -160);
            ddouble[,] input = { { standardValue, -2, 3 }, { 4, 5, 6 } };
            MatrixHP matrix = input;

            Assert.AreEqual(new MatrixHP(new qdouble[,] { { widenedValue, -2, 3 }, { 4, 5, 6 } }), matrix);
            Assert.AreEqual(matrix, new MatrixHP(input));
            input[0, 0] = 0;
            Assert.AreEqual(widenedValue, matrix[0, 0]);

            matrix[0, 0] = highValue;
            ddouble[,] output = (ddouble[,])matrix;
            Assert.AreEqual((2, 3), (output.GetLength(0), output.GetLength(1)));
            Assert.AreEqual(standardValue, output[0, 0]);
            Assert.AreEqual((ddouble)6, output[1, 2]);
            output[0, 0] = 0;
            Assert.AreEqual(highValue, matrix[0, 0]);
        }

        [TestMethod]
        public void CastsBetweenMatrixAndMatrixHPPreservePrecisionAndCopyStorage() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);
            qdouble highValue = widenedValue + qdouble.Ldexp(qdouble.One, -160);
            Matrix standard = new ddouble[,] { { standardValue, -2, 3 }, { 4, 5, 6 } };

            MatrixHP high = standard;
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { widenedValue, -2, 3 }, { 4, 5, 6 } }), high);
            standard[0, 0] = 0;
            Assert.AreEqual(widenedValue, high[0, 0]);

            high[0, 0] = highValue;
            Matrix narrowed = (Matrix)high;
            Assert.AreEqual(new Matrix(new ddouble[,] { { standardValue, -2, 3 }, { 4, 5, 6 } }), narrowed);
            narrowed[0, 0] = 0;
            Assert.AreEqual(highValue, high[0, 0]);
        }

        [TestMethod]
        public void MatrixCastsPreserveNonFiniteValuesAndSignedZero() {
            Matrix standard = new ddouble[,] { { ddouble.NaN, ddouble.PositiveInfinity, ddouble.NegativeInfinity, -0d } };

            MatrixHP high = standard;
            Assert.IsTrue(qdouble.IsNaN(high[0, 0]));
            Assert.IsTrue(qdouble.IsPositiveInfinity(high[0, 1]));
            Assert.IsTrue(qdouble.IsNegativeInfinity(high[0, 2]));
            Assert.IsTrue(qdouble.IsMinusZero(high[0, 3]));

            Matrix narrowed = (Matrix)high;
            Assert.IsTrue(ddouble.IsNaN(narrowed[0, 0]));
            Assert.IsTrue(ddouble.IsPositiveInfinity(narrowed[0, 1]));
            Assert.IsTrue(ddouble.IsNegativeInfinity(narrowed[0, 2]));
            Assert.IsTrue(ddouble.IsMinusZero(narrowed[0, 3]));
        }

        [TestMethod]
        public void MatrixCastsPreserveEmptySliceShape() {
            Matrix standard = Matrix.Identity(3)[..0, ..];

            MatrixHP high = standard;
            Assert.AreEqual((0, 3), high.Shape);
            Assert.AreEqual((0, 3), ((Matrix)high).Shape);
        }

        [TestMethod]
        public void MatrixCastsRejectNullOperands() {
            Matrix standard = null;
            MatrixHP high = null;

            Assert.ThrowsExactly<ArgumentNullException>(() => _ = (MatrixHP)standard);
            Assert.ThrowsExactly<ArgumentNullException>(() => _ = (Matrix)high);
        }

        [TestMethod]
        public void ArrayConversionAndCopiesPreservePrecisionAndStorageIndependence() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            qdouble[,] input = { { precise, 2 }, { 3, 4 } };
            MatrixHP matrix = input;
            qdouble[,] output = matrix;
            MatrixHP copy = matrix.Copy(), clone = (MatrixHP)matrix.Clone();

            Assert.AreEqual(precise, output[0, 0]);
            Assert.AreEqual(matrix, copy);
            Assert.AreEqual(matrix, clone);
            input[0, 0] = 0;
            output[0, 0] = 0;
            copy[0, 0] = 0;
            clone[0, 0] = 0;

            Assert.AreEqual(precise, matrix[0, 0]);
            Assert.AreEqual(1d, ((double[,])matrix)[0, 0]);
        }

        [TestMethod]
        public void TransposeAndEnumerationPreserveRowAndColumnOrder() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            MatrixHP matrix = new qdouble[,] { { precise, 2, 3 }, { 4, 5, 6 } };

            Assert.AreEqual((2, 3), matrix.Shape);
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { precise, 4 }, { 2, 5 }, { 3, 6 } }), matrix.T);
            CollectionAssert.AreEqual(new VectorHP[] { (precise, 2, 3), (4, 5, 6) }, matrix.Horizontals);
            CollectionAssert.AreEqual(new VectorHP[] { (precise, 4), (2, 5), (3, 6) }, matrix.Verticals);
            Assert.AreEqual(new VectorHP(precise, 2, 3, 4, 5, 6), MatrixHP.Flatten(matrix));
            CollectionAssert.AreEqual(
                new (int, int, qdouble)[] { (0, 0, precise), (0, 1, 2), (0, 2, 3), (1, 0, 4), (1, 1, 5), (1, 2, 6) },
                matrix.ToArray());
        }

        [TestMethod]
        public void AggregateAndDiagonalOperationsRetainLowBits() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            MatrixHP matrix = new qdouble[,] { { 1 + delta, 1 }, { -1, -1 } };

            Assert.AreEqual(delta, matrix.Trace);
            Assert.AreEqual(delta, matrix.Sum);
            Assert.AreEqual(qdouble.Ldexp(delta, -2), matrix.Mean);
            CollectionAssert.AreEqual(new qdouble[] { 1 + delta, -1 }, matrix.Diagonals);
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { 2 + delta, 1 }, { -1, 0 } }), MatrixHP.DiagonalAdd(matrix, 1));
            Assert.AreEqual(-delta, matrix.Det);
        }

        [TestMethod]
        public void FormattingPreservesMatrixLayoutAndHandlesInvalidMatrices() {
            Matrix matrix = new double[,] { { 1, 2 }, { 3, 4 } };
            MatrixHP matrixHP = matrix;
            Matrix invalid = Matrix.Invalid(2);
            MatrixHP invalidHP = invalid;
            CultureInfo culture = CultureInfo.InvariantCulture;
            string expected = $"[ [ {(qdouble)1:e2}, {(qdouble)2:e2} ], [ {(qdouble)3:e2}, {(qdouble)4:e2} ] ]";

            Assert.AreEqual("[ [ 1, 2 ], [ 3, 4 ] ]", matrixHP.ToString());
            Assert.AreEqual(expected, matrixHP.ToString("e2"));
            Assert.AreEqual(expected, matrixHP.ToString("e2", culture));
            Assert.AreEqual("invalid", invalidHP.ToString());
            Assert.AreEqual("invalid", invalidHP.ToString("e2"));
            Assert.AreEqual("invalid", invalidHP.ToString("e2", culture));
            Assert.AreEqual("invalid", invalid.ToString("e2"));
            Assert.AreEqual("invalid", invalid.ToString("e2", culture));
            Assert.AreEqual(4d, ((double[,])matrix)[1, 1]);
        }
    }
}
