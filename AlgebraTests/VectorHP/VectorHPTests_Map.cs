using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class VectorHPTests {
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
    }
}
