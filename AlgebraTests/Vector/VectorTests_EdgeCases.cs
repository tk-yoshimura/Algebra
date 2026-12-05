using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace AlgebraTests {
    public partial class VectorTests {
        [TestMethod]
        public void VectorPredicatesCoverMatchesAndCompleteScans() {
            Vector vector = (1, -2, 3);
            VectorHP vectorHP = vector;

            Assert.IsTrue(Vector.Any(vector, x => x < 0));
            Assert.IsFalse(Vector.Any(vector, x => x == 0));
            Assert.IsTrue(Vector.All(vector, x => x != 0));
            Assert.IsFalse(Vector.All(vector, x => x > 0));
            Assert.AreEqual(2L, Vector.Count(vector, x => x > 0));

            Assert.IsFalse(VectorHP.Any(vectorHP, x => x == 0));
            Assert.IsTrue(VectorHP.All(vectorHP, x => x != 0));
            Assert.IsFalse(VectorHP.All(vectorHP, x => x > 0));
        }

        [TestMethod]
        public void VectorNormAndInfinityDetectionDistinguishZeroFiniteAndInvalidInputs() {
            Vector finite = (2, 1, 3);
            Vector infinity = (1, ddouble.NegativeInfinity);
            Vector invalid = (ddouble.NaN, ddouble.PositiveInfinity);
            VectorHP finiteHP = finite, infinityHP = infinity, invalidHP = invalid;

            Assert.AreEqual(ddouble.Zero, Vector.Zero(2).Norm);
            Assert.IsTrue(ddouble.IsPositiveInfinity(infinity.Norm));
            Assert.IsTrue(ddouble.IsNaN(invalid.Norm));
            Assert.IsFalse(Vector.IsFinite(invalid));
            Assert.IsFalse(Vector.IsInfinity(finite));
            Assert.IsTrue(Vector.IsInfinity(infinity));
            Assert.IsFalse(Vector.IsInfinity(invalid));
            Assert.IsFalse(VectorHP.IsInfinity(finiteHP));
            Assert.IsFalse(VectorHP.IsInfinity(invalidHP));
            Assert.IsFalse(VectorHP.IsValid(VectorHP.Zero(0)));
            Assert.AreEqual(qdouble.One, finiteHP.Min);
            Assert.AreEqual(qdouble.Zero, infinityHP.Normal[0]);
            Assert.IsTrue(qdouble.IsNaN(infinityHP.Normal[1]));
            Assert.IsFalse(VectorHP.IsValid(VectorHP.Zero(2).Normal));
        }

        [TestMethod]
        public void VectorOperatorsRejectMismatchedDimensions() {
            Vector a = (1, 2), b = (1, 2, 3);
            VectorHP aHP = a, bHP = b;

            Assert.ThrowsExactly<ArgumentException>(() => _ = a + b);
            Assert.ThrowsExactly<ArgumentException>(() => _ = a - b);
            Assert.ThrowsExactly<ArgumentException>(() => _ = a * b);
            Assert.ThrowsExactly<ArgumentException>(() => _ = a / b);
            Assert.ThrowsExactly<ArgumentException>(() => Vector.Dot(a, b));
            Assert.ThrowsExactly<ArgumentException>(() => Vector.Cross(a, b));
            Assert.ThrowsExactly<ArgumentException>(() => _ = aHP - bHP);
            Assert.ThrowsExactly<ArgumentException>(() => _ = aHP * bHP);
            Assert.ThrowsExactly<ArgumentException>(() => _ = aHP / bHP);
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Cross(aHP, bHP));
            Assert.ThrowsExactly<ArgumentException>(() => a[new[] { 0 }] = b);
            Assert.ThrowsExactly<ArgumentException>(() => aHP[new[] { 0 }] = bHP);
        }

        [TestMethod]
        public void VectorEqualityHandlesAliasesNullsAndBoxedValues() {
            Vector vector = (1, 2), alias = vector;
            VectorHP vectorHP = vector, aliasHP = vectorHP;

            Assert.IsTrue(vector == alias);
            Assert.IsFalse(null == vector);
            Assert.IsFalse(vector == null);
            Assert.IsTrue(vectorHP == aliasHP);
            Assert.IsFalse(null == vectorHP);
            Assert.IsFalse(vectorHP == null);
            Assert.IsFalse(vectorHP.Equals(null));
            Assert.IsFalse(vectorHP.Equals(42));
            Assert.AreEqual(vector.GetHashCode(), vector.Copy().GetHashCode());
            Assert.AreEqual(vectorHP.GetHashCode(), vectorHP.Copy().GetHashCode());
            Assert.AreEqual(0, Vector.Zero(0).GetHashCode());
            Assert.AreEqual(0, VectorHP.Zero(0).GetHashCode());
        }

        [TestMethod]
        public void VectorFormattingPreservesComponentOrderAndHandlesInvalidInputs() {
            Vector vector = (1, -2, 3);
            VectorHP vectorHP = vector;
            Vector invalid = Vector.Invalid(2);
            VectorHP invalidHP = invalid;
            CultureInfo culture = CultureInfo.InvariantCulture;
            string expected = $"[ {(qdouble)1:e2}, {(qdouble)(-2):e2}, {(qdouble)3:e2} ]";

            Assert.AreEqual("[ 1, -2, 3 ]", vectorHP.ToString());
            Assert.AreEqual(expected, vectorHP.ToString("e2"));
            Assert.AreEqual(expected, vectorHP.ToString("e2", culture));
            Assert.AreEqual("invalid", invalidHP.ToString());
            Assert.AreEqual("invalid", invalidHP.ToString("e2"));
            Assert.AreEqual("invalid", invalidHP.ToString("e2", culture));
            Assert.AreEqual("invalid", invalid.ToString("e2"));
            Assert.AreEqual("invalid", invalid.ToString("e2", culture));
            CollectionAssert.AreEqual(new double[] { 1, -2, 3 }, (double[])vector);
        }

        [TestMethod]
        public void VectorHPGeneratesRangesAndHandlesEmptyPolynomialCoefficients() {
            VectorHP range = VectorHP.Arange(4);

            Assert.AreEqual((VectorHP)(0, 1, 2, 3), range);
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Arange(2, 1));
            Assert.AreEqual((VectorHP)(0, -1, -2, -3), -range);
            Assert.AreEqual(qdouble.Zero, VectorHP.Polynomial(qdouble.One, VectorHP.Zero(0)));
            Assert.AreEqual((VectorHP)(1, 2, 3, 4, 5), VectorHP.Concat(1, 2L, 3f, "4", (VectorHP)new double[] { 5 }));
        }

        [TestMethod]
        public void VectorHPMapsThreeAndFourInputsInOrder() {
            VectorHP sample = (1, 2, 3);
            VectorHP a = (2, 3, 4), b = (3, 4, 5), c = (4, 5, 6);
            VectorHP ternary = ((x, y, z) => x + 2 * y - z, (sample, a, b));
            VectorHP quaternary = ((w, x, y, z) => w + 2 * x - 3 * y + 4 * z, (sample, a, b, c));

            Assert.AreEqual((VectorHP)(2, 4, 6), ternary);
            Assert.AreEqual((VectorHP)(12, 16, 20), quaternary);
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        public void VectorHPMappingChecksEachInputDimension(int index) {
            VectorHP vector = (1, 2);
            VectorHP[] others = [vector, vector, vector];
            others[index] = (1, 2, 3);

            if (index < 2) {
                Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Func((x, y, z) => x + y + z, vector, others[0], others[1]));
            }
            Assert.ThrowsExactly<ArgumentException>(() => VectorHP.Func((w, x, y, z) => w + x + y + z, vector, others[0], others[1], others[2]));
        }

        [TestMethod]
        public void VectorHPDeconstructsEachIntermediateTupleArity() {
            VectorHP pair = (1, 2), triple = (1, 2, 3), quadruple = (1, 2, 3, 4);
            VectorHP five = (1, 2, 3, 4, 5), six = (1, 2, 3, 4, 5, 6), seven = (1, 2, 3, 4, 5, 6, 7);

            pair.Deconstruct(out qdouble x, out qdouble y);
            triple.Deconstruct(out _, out _, out qdouble z);
            quadruple.Deconstruct(out _, out _, out _, out qdouble w);
            five.Deconstruct(out _, out _, out _, out _, out qdouble fifth);
            six.Deconstruct(out _, out _, out _, out _, out _, out qdouble sixth);
            seven.Deconstruct(out _, out _, out _, out _, out _, out _, out qdouble seventh);

            CollectionAssert.AreEqual(new qdouble[] { 1, 2, 3, 4, 5, 6, 7 }, new[] { x, y, z, w, fifth, sixth, seventh });
        }

        [TestMethod]
        public void VectorDeconstructionRejectsTheWrongDimension() {
            Vector vector = (1, 2, 3);
            VectorHP pair = (1, 2);

            Assert.ThrowsExactly<InvalidOperationException>(() => vector.Deconstruct(out _, out _));
            Assert.ThrowsExactly<InvalidOperationException>(() => pair.Deconstruct(out _, out _, out _));
            Assert.ThrowsExactly<InvalidOperationException>(() => pair.Deconstruct(out _, out _, out _, out _));
            Assert.ThrowsExactly<InvalidOperationException>(() => pair.Deconstruct(out _, out _, out _, out _, out _));
            Assert.ThrowsExactly<InvalidOperationException>(() => pair.Deconstruct(out _, out _, out _, out _, out _, out _));
            Assert.ThrowsExactly<InvalidOperationException>(() => pair.Deconstruct(out _, out _, out _, out _, out _, out _, out _));
            Assert.ThrowsExactly<InvalidOperationException>(() => pair.Deconstruct(out _, out _, out _, out _, out _, out _, out _, out _));
        }
    }
}
