using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace AlgebraTests {
    [TestClass]
    public partial class VectorHPTests {
        [TestMethod]
        public void FixtureVectorsReportExactSquaredNormsAndNormalizeNonzeroInputs() {
            Matrix[] fixtures = [.. MatrixTestCases.RegularMatrixs, .. MatrixTestCases.LargeMatrixs, .. MatrixTestCases.SingularMatrixs];
            for (int i = 0; i < fixtures.Length; i++) {
                Vector row = fixtures[i].Horizontal(0);
                VectorHP vector = row;
                qdouble expectedSquareNorm = Vector.Dot(row, row);

                Assert.AreEqual(expectedSquareNorm, vector.SquareNorm, $"Fixture {i} squared norm.");
                if (qdouble.IsZero(expectedSquareNorm)) {
                    Assert.AreEqual(qdouble.Zero, vector.Norm, $"Fixture {i} zero norm.");
                }
                else {
                    Assert.IsTrue(qdouble.Abs(vector.Normal.Norm - 1d) < 1e-58d, $"Fixture {i} normalized vector.");
                    Assert.IsTrue((vector.Norm * vector.Normal - vector).Norm < 1e-58d * vector.Norm, $"Fixture {i} reconstruction.");
                }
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
        public void EnumerationReportsIndicesInComponentOrder() {
            VectorHP vector = (8, -3, 5);

            CollectionAssert.AreEqual(new (int, qdouble)[] { (0, 8), (1, -3), (2, 5) }, vector.ToArray());
            Assert.AreEqual(0, vector[..0].Dim);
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
        public void AggregatesKeepQuadrupleDoublePrecision() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            VectorHP vector = new(1 + delta, -qdouble.One);
            Assert.AreEqual(delta, vector.Sum);
            Assert.AreEqual(qdouble.Ldexp(delta, -1), vector.Mean);
            Assert.AreEqual(-qdouble.One, vector.Min);
            Assert.AreEqual(1 + delta, vector.Max);
        }
    }
}
