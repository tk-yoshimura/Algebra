using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void ProductsMatchExactResultsForSharedMatrixFixtures() {
            Matrix[] fixtures = [.. MatrixTestCases.RegularMatrixs, .. MatrixTestCases.LargeMatrixs];
            for (int i = 0; i < fixtures.Length; i++) {
                Matrix fixture = fixtures[i];
                MatrixHP matrix = fixture;
                Vector row = fixture.Horizontal(0), column = fixture.Vertical(0);
                VectorHP highRow = row, highColumn = column;

                Assert.AreEqual((MatrixHP)(fixture * fixture.T), matrix * matrix.T, $"Fixture {i} matrix product.");
                Assert.AreEqual((VectorHP)(fixture * row), matrix * highRow, $"Fixture {i} column product.");
                Assert.AreEqual((VectorHP)(column * fixture), highColumn * matrix, $"Fixture {i} row product.");
            }
        }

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
        public void MatrixEqualityHandlesAliasesNullsAndDifferentElements() {
            Matrix value = Matrix.Identity(2), alias = value;
            MatrixHP valueHP = value, aliasHP = valueHP;

            Assert.IsTrue(value == alias);
            Assert.IsFalse(null == value);
            Assert.IsFalse(value == null);
            Assert.IsTrue(valueHP == aliasHP);
            Assert.IsFalse(null == valueHP);
            Assert.IsFalse(valueHP == null);
            Assert.IsFalse(valueHP == MatrixHP.Zero(2));
            Assert.IsFalse(valueHP.Equals(null));
            Assert.IsFalse(valueHP.Equals(new object()));
            Assert.ThrowsExactly<ArgumentNullException>(() => new MatrixHP((double[,])null));
        }
    }
}
