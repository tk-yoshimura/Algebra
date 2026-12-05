using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class VectorHPTests {
        [TestMethod]
        public void FixtureColumnSlicesPreserveIndexOrderAndDuplicates() {
            Matrix[] fixtures = [.. MatrixTestCases.RegularMatrixs, .. MatrixTestCases.LargeMatrixs];
            for (int i = 0; i < fixtures.Length; i++) {
                Vector column = fixtures[i].Vertical(0);
                VectorHP high = column;
                int last = column.Dim - 1;
                VectorHP selection = high[new[] { last, 0, last }];

                Assert.AreEqual((VectorHP)((qdouble)column[last], (qdouble)column[0], (qdouble)column[last]), selection, $"Fixture {i} selection.");
                selection[0] += 1d;
                Assert.AreEqual((qdouble)column[last], high[last], $"Fixture {i} source copy.");
            }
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
    }
}
