using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void MappingAndPredicatesUseQuadrupleDoubleValues() {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            MatrixHP matrix = new qdouble[,] { { 1 + delta, 1 }, { 1, 1 - delta } };
            MatrixHP expected = new qdouble[,] { { delta, 0 }, { 0, -delta } };

            Assert.AreEqual(expected, MatrixHP.Func((x, y) => x - y, matrix, MatrixHP.Fill(2, 1)));
            Assert.IsTrue(MatrixHP.Any(matrix, x => x > 1));
            Assert.IsFalse(MatrixHP.All(matrix, x => x >= 1));
            Assert.AreEqual(2L, MatrixHP.Count(matrix, x => x == 1));

            MatrixHP grid = MatrixHP.Map((x, y) => x + y, (delta, -delta), (1, 2, 3));
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { 1 + delta, 2 + delta, 3 + delta }, { 1 - delta, 2 - delta, 3 - delta } }), grid);
        }

        [TestMethod]
        public void MappingWithOneThreeAndFourInputsUsesTheCorrespondingElements() {
            MatrixHP target = new double[,] { { 1, 2 }, { 3, 4 } };
            MatrixHP a = MatrixHP.Fill(2, 2), b = MatrixHP.Fill(2, 3), c = MatrixHP.Fill(2, 4);

            MatrixHP unary = (x => x + 1, target);
            MatrixHP ternary = ((x, y, z) => x + 2 * y - z, (target, a, b));
            MatrixHP quaternary = ((w, x, y, z) => w + 2 * x - 3 * y + 4 * z, (target, a, b, c));

            Assert.AreEqual(new MatrixHP(new double[,] { { 2, 3 }, { 4, 5 } }), unary);
            Assert.AreEqual(new MatrixHP(new double[,] { { 2, 3 }, { 4, 5 } }), ternary);
            Assert.AreEqual(new MatrixHP(new double[,] { { 12, 13 }, { 14, 15 } }), quaternary);
        }

        [TestMethod]
        [DataRow(0, 2, 3)]
        [DataRow(0, 3, 2)]
        [DataRow(1, 2, 3)]
        [DataRow(1, 3, 2)]
        [DataRow(2, 2, 3)]
        [DataRow(2, 3, 2)]
        public void MappingRejectsMismatchesInEachInputAndAxis(int index, int rows, int columns) {
            MatrixHP value = MatrixHP.Identity(2);
            MatrixHP[] others = [value, value, value];
            others[index] = MatrixHP.Zero(rows, columns);

            if (index == 0) {
                Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Func((x, y) => x + y, value, others[0]));
            }
            if (index < 2) {
                Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Func((x, y, z) => x + y + z, value, others[0], others[1]));
            }
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Func((w, x, y, z) => w + x + y + z, value, others[0], others[1], others[2]));
        }
    }
}
