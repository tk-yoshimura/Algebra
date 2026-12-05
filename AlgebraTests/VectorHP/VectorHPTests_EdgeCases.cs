using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class VectorHPTests {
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
