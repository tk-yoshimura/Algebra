using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace AlgebraTests {
    [TestClass]
    public class VectorHPTests {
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
        public void DoubleDoubleArrayAndSequenceConversionsPreservePrecisionAndCopyStorage() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);
            qdouble highValue = widenedValue + qdouble.Ldexp(qdouble.One, -160);
            ddouble[] input = [standardValue, -2, 3];
            VectorHP vector = input;
            VectorHP fromEnumerable = new(input.Where(value => value > 0));

            Assert.AreEqual((VectorHP)(widenedValue, -2, 3), vector);
            Assert.AreEqual((VectorHP)(widenedValue, 3), fromEnumerable);
            Assert.AreEqual(vector, new VectorHP(standardValue, -2, 3));
            Assert.AreEqual((VectorHP)(1, 2), new VectorHP(1, 2));
            input[0] = 0;
            Assert.AreEqual(widenedValue, vector[0]);

            vector[0] = highValue;
            ddouble[] output = (ddouble[])vector;
            CollectionAssert.AreEqual(new ddouble[] { standardValue, -2, 3 }, output);
            output[0] = 0;
            Assert.AreEqual(highValue, vector[0]);
        }

        [TestMethod]
        public void ConcatAcceptsBoxedDoubleDoubleWithoutRoundingToDouble() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);

            Assert.AreEqual((VectorHP)(widenedValue, 2, 3), VectorHP.Concat(standardValue, (VectorHP)(2, 3)));
        }

        [TestMethod]
        public void CastsBetweenVectorAndVectorHPPreservePrecisionAndCopyStorage() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);
            qdouble highValue = widenedValue + qdouble.Ldexp(qdouble.One, -160);
            Vector standard = (standardValue, -2, 3);

            VectorHP high = standard;
            Assert.AreEqual((VectorHP)(widenedValue, -2, 3), high);
            standard[0] = 0;
            Assert.AreEqual(widenedValue, high[0]);

            high[0] = highValue;
            Vector narrowed = (Vector)high;
            Assert.AreEqual((Vector)(standardValue, -2, 3), narrowed);
            narrowed[0] = 0;
            Assert.AreEqual(highValue, high[0]);
        }

        [TestMethod]
        public void VectorCastsPreserveNonFiniteValuesAndSignedZero() {
            Vector standard = (ddouble.NaN, ddouble.PositiveInfinity, ddouble.NegativeInfinity, -0d);

            VectorHP high = standard;
            Assert.IsTrue(qdouble.IsNaN(high[0]));
            Assert.IsTrue(qdouble.IsPositiveInfinity(high[1]));
            Assert.IsTrue(qdouble.IsNegativeInfinity(high[2]));
            Assert.IsTrue(qdouble.IsMinusZero(high[3]));

            Vector narrowed = (Vector)high;
            Assert.IsTrue(ddouble.IsNaN(narrowed[0]));
            Assert.IsTrue(ddouble.IsPositiveInfinity(narrowed[1]));
            Assert.IsTrue(ddouble.IsNegativeInfinity(narrowed[2]));
            Assert.IsTrue(ddouble.IsMinusZero(narrowed[3]));
        }

        [TestMethod]
        public void VectorCastsPreserveEmptyVectorDimension() {
            VectorHP high = Vector.Zero(0);

            Assert.AreEqual(0, high.Dim);
            Assert.AreEqual(0, ((Vector)high).Dim);
        }

        [TestMethod]
        public void VectorCastsRejectNullOperands() {
            Vector standard = null;
            VectorHP high = null;

            Assert.ThrowsExactly<ArgumentNullException>(() => _ = (VectorHP)standard);
            Assert.ThrowsExactly<ArgumentNullException>(() => _ = (Vector)high);
        }

        [TestMethod]
        public void ArrayConversionAndCopiesPreservePrecisionAndStorageIndependence() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            qdouble[] input = [precise, -2, 3];
            VectorHP vector = input;
            qdouble[] output = vector;
            VectorHP copy = vector.Copy(), clone = (VectorHP)vector.Clone();
            VectorHP fromEnumerable = new(input.Where(x => x > 0));

            CollectionAssert.AreEqual(input, output);
            Assert.AreEqual(vector, copy);
            Assert.AreEqual(vector, clone);
            Assert.AreEqual((VectorHP)(precise, 3), fromEnumerable);

            input[0] = 0;
            output[0] = 0;
            copy[0] = 0;
            clone[0] = 0;

            Assert.AreEqual(precise, vector[0]);
            Assert.AreEqual(precise, fromEnumerable[0]);
            CollectionAssert.AreEqual(new double[] { 1, -2, 3 }, (double[])vector);
        }

        [TestMethod]
        public void TupleRoundTripPreservesComponentOrderAndPrecision() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            VectorHP vector = (precise, 2, 3, 4, 5, 6, 7, -precise);
            (qdouble first, qdouble second, qdouble third, qdouble fourth, qdouble fifth, qdouble sixth, qdouble seventh, qdouble eighth) = vector;

            Assert.AreEqual((precise, (qdouble)2, (qdouble)3, (qdouble)4, (qdouble)5, (qdouble)6, (qdouble)7, -precise),
                (first, second, third, fourth, fifth, sixth, seventh, eighth));
            Assert.AreEqual(precise, vector.X);
            Assert.AreEqual((qdouble)4, vector.W);
            Assert.ThrowsExactly<InvalidOperationException>(() => vector.Deconstruct(out _, out _));
        }

        [TestMethod]
        public void RangeAndIndexListAccessPreserveOrderAndStorageIndependence() {
            VectorHP vector = (1, 2, 3, 4, 5);
            VectorHP slice = vector[1..^1];
            Assert.AreEqual((VectorHP)(2, 3, 4), slice);
            slice[0] = 0;
            Assert.AreEqual((qdouble)2, vector[1]);

            vector[1..^1] = (6, 7, 8);
            int[] indices = [4, 0, 2];
            Assert.AreEqual((VectorHP)(5, 1, 7), vector[indices]);
            vector[indices] = (9, 10, 11);

            Assert.AreEqual((qdouble)9, vector[^1]);
            Assert.AreEqual((VectorHP)(10, 6, 11, 8, 9), vector);
        }

        [TestMethod]
        public void EnumerationReportsIndicesInComponentOrder() {
            VectorHP vector = (8, -3, 5);

            CollectionAssert.AreEqual(new (int, qdouble)[] { (0, 8), (1, -3), (2, 5) }, vector.ToArray());
            Assert.AreEqual(0, vector[..0].Dim);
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
        public void DistanceAndScalingFollowTheEuclideanNorm() {
            VectorHP a = (1, 3), b = (4, 7);
            VectorHP scaled = VectorHP.ScaleB(b - a, 500);

            Assert.AreEqual((qdouble)25, VectorHP.SquareDistance(a, b));
            Assert.IsTrue(qdouble.Abs(VectorHP.Distance(a, b) - 5) < 1e-58);
            Assert.AreEqual(502, scaled.MaxExponent);
            Assert.IsTrue(qdouble.Abs(qdouble.Ldexp(scaled.Norm, -500) - 5) < 1e-58);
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
        public void ConcatAcceptsVectorsAndSupportedScalarsInOrder() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            VectorHP sequence = VectorHP.Arange(-1, 2);

            Assert.AreEqual((VectorHP)(-1, 0, 1, precise, 2, 3), VectorHP.Concat(sequence, precise, "2", 3d));
            Assert.AreEqual((VectorHP)(-1, 0, 1, precise, 2), VectorHP.Concat(sequence, (VectorHP)(precise, 2)));
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Concat(sequence, true));
        }

        [TestMethod]
        public void ConcatCopiesDoubleDoubleVectorsAlongsideHighPrecisionInputs() {
            ddouble standardValue = 1d + ddouble.ScaleB(ddouble.One, -80);
            qdouble highValue = 2d + qdouble.ScaleB(qdouble.One, -160);
            Vector standard = (standardValue, -3);
            VectorHP high = (highValue, 5);

            VectorHP mixed = VectorHP.Concat(high, standard, 7d);
            VectorHP standardOnly = VectorHP.Concat(new Vector[] { standard, Vector.Zero(0), standard });

            standard[0] = 0d;
            high[0] = 0d;
            Assert.AreEqual((VectorHP)(highValue, 5, (qdouble)standardValue, -3, 7), mixed);
            Assert.AreEqual((VectorHP)((qdouble)standardValue, -3, (qdouble)standardValue, -3), standardOnly);
        }

        [TestMethod]
        public void MappingAndPredicatesUseQuadrupleDoubleValues() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            VectorHP values = (1 - delta, 1, 1 + delta), ones = (1, 1, 1);
            VectorHP mapped = ((x, y) => x - y, (values, ones));

            Assert.AreEqual((VectorHP)(-delta, 0, delta), mapped);
            Assert.AreEqual((VectorHP)(delta, 0, -delta), VectorHP.Func(x => -x, mapped));
            Assert.IsTrue(VectorHP.Any(values, x => x > 1));
            Assert.IsFalse(VectorHP.All(values, x => x >= 1));
            Assert.AreEqual(1L, VectorHP.Count(values, x => x == 1));
        }

        [TestMethod]
        public void MeshGridVariesTheFirstAxisFastest() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            VectorHP x = (precise, 2), y = (3, 4), z = (5, 6);
            (VectorHP x2, VectorHP y2) = VectorHP.MeshGrid(x, y);
            (VectorHP x3, VectorHP y3, VectorHP z3) = VectorHP.MeshGrid(x, y, z);

            Assert.AreEqual((VectorHP)(precise, 2, precise, 2), x2);
            Assert.AreEqual((VectorHP)(3, 3, 4, 4), y2);
            Assert.AreEqual((VectorHP)(precise, 2, precise, 2, precise, 2, precise, 2), x3);
            Assert.AreEqual((VectorHP)(3, 3, 4, 4, 3, 3, 4, 4), y3);
            Assert.AreEqual((VectorHP)(5, 5, 5, 5, 6, 6, 6, 6), z3);
        }

        [TestMethod]
        public void FourDimensionalMeshGridVariesTheLastAxisSlowest() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            (VectorHP x, VectorHP y, VectorHP z, VectorHP w) = VectorHP.MeshGrid((precise, 2), new VectorHP(3d), (4, 5), (6, 7));

            Assert.AreEqual((VectorHP)(precise, 2, precise, 2, precise, 2, precise, 2), x);
            Assert.AreEqual(VectorHP.Fill(8, 3), y);
            Assert.AreEqual((VectorHP)(4, 4, 5, 5, 4, 4, 5, 5), z);
            Assert.AreEqual((VectorHP)(6, 6, 6, 6, 7, 7, 7, 7), w);
        }

        [TestMethod]
        public void MeshGridWithAnEmptyAxisHasNoPoints() {
            (VectorHP x, VectorHP y, VectorHP z, VectorHP w) = VectorHP.MeshGrid((1, 2), (3, 4), VectorHP.Zero(0), (5, 6));

            Assert.AreEqual(0, x.Dim);
            Assert.AreEqual(0, y.Dim);
            Assert.AreEqual(0, z.Dim);
            Assert.AreEqual(0, w.Dim);
        }

        [TestMethod]
        public void NonFiniteNormsDistinguishInfinityFromNaN() {
            VectorHP infinity = (1, qdouble.NegativeInfinity);
            VectorHP invalid = (qdouble.PositiveInfinity, qdouble.NaN);

            Assert.IsTrue(VectorHP.IsValid(infinity));
            Assert.IsTrue(VectorHP.IsInfinity(infinity));
            Assert.IsFalse(VectorHP.IsFinite(infinity));
            Assert.IsTrue(qdouble.IsPositiveInfinity(infinity.Norm));

            Assert.IsFalse(VectorHP.IsValid(invalid));
            Assert.IsFalse(VectorHP.IsFinite(invalid));
            Assert.IsTrue(qdouble.IsNaN(invalid.Norm));
        }

        [TestMethod]
        public void IncompatibleDimensionsAreRejected() {
            VectorHP a = (1, 2), b = (1, 2, 3);

            Assert.ThrowsExactly<ArgumentException>(() => _ = a + b);
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Dot(a, b));
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Func((x, y) => x + y, a, b));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => a[..] = b);
        }
    }
}
