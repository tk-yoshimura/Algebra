using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace AlgebraTests {
    [TestClass]
    public partial class MatrixHPTests {
        [TestMethod]
        public void QuadDoubleScalarOperatorsPreserveLowBitsAndOperandOrder() {
            qdouble delta = qdouble.ScaleB(qdouble.One, -160);
            qdouble scalar = 4d + delta;
            MatrixHP matrix = new double[,] { { 4d, -2d, 8d }, { 1d, -4d, 2d } };

            MatrixHP sum = scalar + matrix, product = scalar * matrix;
            MatrixHP leftDifference = scalar - matrix, rightDifference = matrix - scalar;
            MatrixHP leftQuotient = scalar / matrix, rightQuotient = matrix / scalar;

            Assert.AreEqual(delta, leftDifference[0, 0]);
            Assert.AreEqual(-delta, rightDifference[0, 0]);
            Assert.AreEqual(sum, matrix + scalar);
            Assert.AreEqual(product, matrix * scalar);
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    qdouble value = matrix[i, j];
                    Assert.AreEqual(scalar + value, sum[i, j]);
                    Assert.AreEqual(scalar * value, product[i, j]);
                    Assert.AreEqual(scalar - value, leftDifference[i, j]);
                    Assert.AreEqual(value - scalar, rightDifference[i, j]);
                    Assert.AreEqual(scalar / value, leftQuotient[i, j]);
                    Assert.AreEqual(value / scalar, rightQuotient[i, j]);
                }
            }
        }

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
        public void ConcatAcceptsBoxedDoubleDoubleWithoutRoundingToDouble() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);

            MatrixHP matrix = MatrixHP.Concat(new object[,] { { standardValue, MatrixHP.Fill(1, 2) } });
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { widenedValue, 2 } }), matrix);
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
        public void RangesAndFromEndIndicesReadAndWriteTheRequestedSlice() {
            MatrixHP matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            MatrixHP slice = matrix[1.., 1..];
            Assert.AreEqual(new MatrixHP(new double[,] { { 5, 6 }, { 8, 9 } }), slice);
            slice[0, 0] = 0;
            Assert.AreEqual((qdouble)5, matrix[1, 1]);

            matrix[1.., ..2] = new double[,] { { 10, 11 }, { 12, 13 } };
            matrix[.., ^1] = (20, 21, 22);

            Assert.AreEqual((qdouble)13, matrix[^1, ^2]);
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 2, 20 }, { 10, 11, 21 }, { 12, 13, 22 } }), matrix);
        }

        [TestMethod]
        public void IndexListsPreserveTheRequestedOrderWhenReadingAndWriting() {
            MatrixHP matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int[] rows = [2, 0], columns = [1, 0];

            Assert.AreEqual(new MatrixHP(new double[,] { { 8, 7 }, { 2, 1 } }), matrix[rows, columns]);
            matrix[rows, columns] = new double[,] { { 10, 11 }, { 12, 13 } };

            Assert.AreEqual(new MatrixHP(new double[,] { { 13, 12, 3 }, { 4, 5, 6 }, { 11, 10, 9 } }), matrix);
        }

        [TestMethod]
        public void MatrixAndVectorProductsUseTheExpectedOrientation() {
            MatrixHP left = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
            MatrixHP right = new double[,] { { 2, 1 }, { 0, 3 }, { -1, 4 } };
            VectorHP column = (1, -2, 3), row = (2, -1);

            Assert.AreEqual(new MatrixHP(new double[,] { { -1, 19 }, { 2, 43 } }), left * right);
            Assert.AreEqual((VectorHP)(6, 12), left * column);
            Assert.AreEqual((VectorHP)(-2, -1, 0), row * left);
        }

        [TestMethod]
        public void DoubleDoubleArithmeticPreservesPrecisionInBothOperandOrders() {
            ddouble scalar = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widened = scalar;
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            qdouble high = widened + delta;
            MatrixHP matrix = new qdouble[,] { { high, 2 }, { -4, 8 } };

            MatrixHP sum = new qdouble[,] { { high + widened, 2 + widened }, { -4 + widened, 8 + widened } };
            MatrixHP product = new qdouble[,] { { high * widened, 2 * widened }, { -4 * widened, 8 * widened } };
            MatrixHP difference = new qdouble[,] { { delta, 2 - widened }, { -4 - widened, 8 - widened } };
            MatrixHP quotient = new qdouble[,] { { high / widened, 2 / widened }, { -4 / widened, 8 / widened } };
            MatrixHP scalarQuotient = new qdouble[,] { { widened / high, widened / 2 }, { widened / -4, widened / 8 } };

            Assert.AreEqual(sum, matrix + scalar);
            Assert.AreEqual(sum, scalar + matrix);
            Assert.AreEqual(difference, matrix - scalar);
            Assert.AreEqual(-difference, scalar - matrix);
            Assert.AreEqual(product, matrix * scalar);
            Assert.AreEqual(product, scalar * matrix);
            Assert.AreEqual(quotient, matrix / scalar);
            Assert.AreEqual(scalarQuotient, scalar / matrix);
        }

        [TestMethod]
        public void ScalarAndElementwiseOperatorsRetainLowBits() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            MatrixHP matrix = new qdouble[,] { { 1 + delta, 2 }, { 4, 8 } };
            MatrixHP whole = new double[,] { { 1, 2 }, { 4, 8 } };
            MatrixHP factor = new double[,] { { 2, 4 }, { 8, 16 } };
            MatrixHP increment = new double[,] { { 0, 1 }, { 1, 1 } };
            MatrixHP expectedQuotient = new qdouble[,] {
                { 0.5 + qdouble.Ldexp(delta, -1), 0.5 },
                { 0.5, 0.5 },
            };

            Assert.AreEqual(new MatrixHP(new qdouble[,] { { delta, 0 }, { 0, 0 } }), matrix - whole);
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { 1 + delta, 3 }, { 5, 9 } }), matrix + increment);
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { 2 + 2 * delta, 8 }, { 32, 128 } }), MatrixHP.ElementwiseMul(matrix, factor));
            Assert.AreEqual(expectedQuotient, MatrixHP.ElementwiseDiv(matrix, factor));
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { 4 + 4 * delta, 8 }, { 16, 32 } }), matrix * 4);
            Assert.AreEqual(new MatrixHP(new double[,] { { 8, 4 }, { 2, 1 } }), 8 / whole);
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
        public void ConcatCombinesMixedAndTypedBlocks() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            MatrixHP upperLeft = new double[,] { { 1, 2 }, { 3, 4 } };
            MatrixHP lowerLeft = new double[,] { { 7, 8 } };
            VectorHP column = (5, 6);
            MatrixHP expected = new qdouble[,] { { 1, 2, 5 }, { 3, 4, 6 }, { 7, 8, precise } };

            Assert.AreEqual(expected, MatrixHP.Concat(new object[,] { { upperLeft, column }, { lowerLeft, precise } }));
            Assert.AreEqual(expected, MatrixHP.Concat(new MatrixHP[,] {
                { upperLeft, column.Vertical },
                { lowerLeft, MatrixHP.Fill(1, precise) },
            }));
        }

        [TestMethod]
        public void ConcatCopiesDoubleDoubleBlocksAlongsideHighPrecisionInputs() {
            ddouble standardValue = 1d + ddouble.ScaleB(ddouble.One, -80);
            qdouble highValue = 2d + qdouble.ScaleB(qdouble.One, -160);
            Matrix standardMatrix = new ddouble[,] { { 10d, standardValue } };
            Vector standardVector = (standardValue, 8);
            MatrixHP highMatrix = new double[,] { { 3d, 4d }, { 5d, 6d } };
            VectorHP highVector = (highValue, 2);

            MatrixHP mixed = MatrixHP.Concat(new object[,] {
                { highVector, highMatrix, standardVector },
                { 9d, standardMatrix, 12d },
            });
            MatrixHP standardOnly = MatrixHP.Concat(new Matrix[,] { { standardMatrix, standardMatrix } });

            standardVector[0] = 0d;
            standardMatrix[0, 1] = 0d;
            Assert.AreEqual((MatrixHP)new qdouble[,] {
                { highValue, 3d, 4d, standardValue }, { 2d, 5d, 6d, 8d }, { 9d, 10d, standardValue, 12d },
            }, mixed);
            Assert.AreEqual((MatrixHP)new qdouble[,] { { 10d, standardValue, 10d, standardValue } }, standardOnly);
        }

        [TestMethod]
        public void ConcatRejectsDoubleDoubleBlocksWithIncompatibleDimensions() {
            Matrix standardMatrix = Matrix.Identity(2);
            Vector standardVector = (1, 2);

            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[,] { { standardMatrix, 1d } }));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[,] { { standardVector }, { MatrixHP.Identity(2) } }));
        }

        [TestMethod]
        public void HorizontalAndVerticalConcatPreserveInputOrder() {
            VectorHP first = (1, 2), second = (3, 4);

            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 2 }, { 3, 4 } }), MatrixHP.VConcat(first, second));
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 3 }, { 2, 4 } }), MatrixHP.HConcat(first, second));
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 2 }, { 3, 4 } }), MatrixHP.VConcat(first.Horizontal, second.Horizontal));
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 3 }, { 2, 4 } }), MatrixHP.HConcat(first.Vertical, second.Vertical));
        }

        [TestMethod]
        public void MappingAndPredicatesUseQuadrupleDoubleValues() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            MatrixHP matrix = new qdouble[,] { { 1 + delta, 1 }, { 1, 1 - delta } };
            MatrixHP expected = new qdouble[,] { { delta, 0 }, { 0, -delta } };

            Assert.AreEqual(expected, MatrixHP.Func((x, y) => x - y, matrix, MatrixHP.Fill(2, 1)));
            Assert.IsTrue(MatrixHP.Any(matrix, x => x > 1));
            Assert.IsFalse(MatrixHP.All(matrix, x => x >= 1));
            Assert.AreEqual(2L, MatrixHP.Count(matrix, x => x == 1));

            MatrixHP grid = MatrixHP.Map((x, y) => x + y, (delta, -delta), (1, 2, 3));
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { 1 + delta, 2 + delta, 3 + delta }, { 1 - delta, 2 - delta, 3 - delta } }), grid);
        }

        [TestMethod]
        public void IncompatibleShapesAreRejected() {
            MatrixHP wide = MatrixHP.Zero(2, 3), square = MatrixHP.Identity(2);

            Assert.ThrowsExactly<ArithmeticException>(() => _ = wide.Size);
            Assert.ThrowsExactly<ArgumentException>(() => _ = wide * square);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => wide[.., ..] = square);
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.VConcat(wide, square));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Func((x, y) => x + y, wide, square));
        }
    }
}
