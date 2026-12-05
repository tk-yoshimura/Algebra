using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class VectorHPTests {
        [TestMethod]
        public void FixtureRowsAndColumnsGiveExactElementwiseAndDotProducts() {
            Matrix[] fixtures = [.. MatrixTestCases.RegularMatrixs, .. MatrixTestCases.LargeMatrixs];
            qdouble delta = qdouble.ScaleB(qdouble.One, -160);
            for (int i = 0; i < fixtures.Length; i++) {
                Matrix fixture = fixtures[i];
                Vector row = fixture.Horizontal(0), column = fixture.Vertical(fixture.Columns - 1);
                VectorHP highRow = row, highColumn = column;
                ddouble dot = Vector.Dot(row, column);

                Assert.AreEqual((VectorHP)(row + column), highRow + highColumn, $"Fixture {i} sum.");
                Assert.AreEqual((VectorHP)(row - column), highRow - highColumn, $"Fixture {i} difference.");
                Assert.AreEqual((VectorHP)(row * column), highRow * highColumn, $"Fixture {i} elementwise product.");
                Assert.AreEqual((qdouble)dot, VectorHP.Dot(highRow, highColumn), $"Fixture {i} dot product.");

                highRow[0] += delta;
                Assert.AreEqual(dot + delta * column[0], VectorHP.Dot(highRow, highColumn), $"Fixture {i} dot product with low bits.");
            }
        }

        [TestMethod]
        public void QuadDoubleScalarOperatorsPreserveLowBitsAndOperandOrder() {
            qdouble delta = qdouble.ScaleB(qdouble.One, -160);
            qdouble scalar = 4d + delta;
            VectorHP vector = (4d, -2d, 8d);

            VectorHP sum = scalar + vector, product = scalar * vector;
            VectorHP leftDifference = scalar - vector, rightDifference = vector - scalar;
            VectorHP leftQuotient = scalar / vector, rightQuotient = vector / scalar;

            Assert.AreEqual(delta, leftDifference[0]);
            Assert.AreEqual(-delta, rightDifference[0]);
            Assert.AreEqual(sum, vector + scalar);
            Assert.AreEqual(product, vector * scalar);
            for (int i = 0; i < vector.Dim; i++) {
                qdouble value = vector[i];
                Assert.AreEqual(scalar + value, sum[i]);
                Assert.AreEqual(scalar * value, product[i]);
                Assert.AreEqual(scalar - value, leftDifference[i]);
                Assert.AreEqual(value - scalar, rightDifference[i]);
                Assert.AreEqual(scalar / value, leftQuotient[i]);
                Assert.AreEqual(value / scalar, rightQuotient[i]);
            }
        }

        [TestMethod]
        public void DoubleDoubleArithmeticPreservesPrecisionInBothOperandOrders() {
            ddouble scalar = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widened = scalar;
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            qdouble high = widened + delta;
            VectorHP vector = (high, 2);

            VectorHP sum = (high + widened, 2 + widened);
            VectorHP product = (high * widened, 2 * widened);

            Assert.AreEqual(sum, vector + scalar);
            Assert.AreEqual(sum, scalar + vector);
            Assert.AreEqual((VectorHP)(delta, 2 - widened), vector - scalar);
            Assert.AreEqual((VectorHP)(-delta, widened - 2), scalar - vector);
            Assert.AreEqual(product, vector * scalar);
            Assert.AreEqual(product, scalar * vector);
            Assert.AreEqual((VectorHP)(high / widened, 2 / widened), vector / scalar);
            Assert.AreEqual((VectorHP)(widened / high, widened / 2), scalar / vector);
        }

        [TestMethod]
        public void ElementwiseAndScalarOperatorsKeepOperandOrder() {
            VectorHP a = (2, 4, -8), b = (8, 2, 4);

            Assert.AreEqual((VectorHP)(10, 6, -4), a + b);
            Assert.AreEqual((VectorHP)(-6, 2, -12), a - b);
            Assert.AreEqual((VectorHP)(16, 8, -32), a * b);
            Assert.AreEqual((VectorHP)(0.25, 2, -2), a / b);
            Assert.AreEqual((VectorHP)(0, -2, 10), 2 - a);
            Assert.AreEqual((VectorHP)(0, 2, -10), a - 2);
            Assert.AreEqual((VectorHP)(2, 1, -0.5), 4 / a);
            Assert.AreEqual((VectorHP)(0.5, 1, -2), a / 4);
        }

        [TestMethod]
        public void DotAndCrossProductsRetainLowBitsAfterCancellation() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            VectorHP a = (1 + delta, 0, 1), b = (1, 0, 1);

            Assert.AreEqual(delta, VectorHP.Dot(a, (1, 0, -1)));
            Assert.AreEqual((VectorHP)(0, -delta, 0), VectorHP.Cross(a, b));
        }

        [TestMethod]
        public void PolynomialEvaluationWithScalarAndVectorInputsRetainsLowBits() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            VectorHP coefficients = (1 + delta, -2, 1);
            VectorHP points = (-1, 1, 2);

            Assert.AreEqual(delta, VectorHP.Polynomial(qdouble.One, coefficients));
            Assert.AreEqual((VectorHP)(4 + delta, delta, 1 + delta), VectorHP.Polynomial(points, coefficients));
            Assert.AreEqual(VectorHP.Zero(3), VectorHP.Polynomial(points, VectorHP.Zero(0)));
        }

        [TestMethod]
        public void ScalarDivisionAndNormalizationAtSmallExponents() {
            qdouble small = qdouble.Ldexp(qdouble.One, -1050);
            VectorHP vector = new(small, small);
            Assert.AreEqual(new VectorHP(1d, 1d), vector / small);
            Assert.IsTrue(qdouble.Abs(vector.Normal.Norm - 1) < 1e-58);
        }

        [TestMethod]
        public void CrossProductChecksBothDimensions() {
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Cross((1, 2, 3), (1, 2)));
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Cross((1, 2, 3), (1, 2, 3, 4)));
        }
    }
}
