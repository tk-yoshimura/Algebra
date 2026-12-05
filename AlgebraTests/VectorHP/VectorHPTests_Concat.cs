using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class VectorHPTests {
        [TestMethod]
        public void ConcatAcceptsBoxedDoubleDoubleWithoutRoundingToDouble() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);

            Assert.AreEqual((VectorHP)(widenedValue, 2, 3), VectorHP.Concat(standardValue, (VectorHP)(2, 3)));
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
    }
}
