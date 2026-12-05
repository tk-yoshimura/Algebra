using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AlgebraTests {
    public partial class VectorHPTests {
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
    }
}
