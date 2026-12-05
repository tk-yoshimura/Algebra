using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void ConcatAcceptsBoxedDoubleDoubleWithoutRoundingToDouble() {
            ddouble standardValue = 1 + ddouble.Ldexp(ddouble.One, -80);
            qdouble widenedValue = 1 + qdouble.Ldexp(qdouble.One, -80);

            MatrixHP matrix = MatrixHP.Concat(new object[,] { { standardValue, MatrixHP.Fill(1, 2) } });
            Assert.AreEqual(new MatrixHP(new qdouble[,] { { widenedValue, 2 } }), matrix);
        }

        [TestMethod]
        public void ConcatCombinesMixedAndTypedBlocks() {
            qdouble precise = 1 + qdouble.Ldexp(qdouble.One, -160);
            MatrixHP upperLeft = new double[,] { { 1, 2 }, { 3, 4 } };
            MatrixHP lowerLeft = new double[,] { { 7, 8 } };
            VectorHP column = (5, 6);
            MatrixHP expected = new qdouble[,] { { 1, 2, 5 }, { 3, 4, 6 }, { 7, 8, precise } };

            Assert.AreEqual(expected, MatrixHP.Concat(new object[,] { { upperLeft, column }, { lowerLeft, precise } }));
            Assert.AreEqual(expected, MatrixHP.Concat(new MatrixHP[,] {
                { upperLeft, column.Vertical },
                { lowerLeft, MatrixHP.Fill(1, precise) },
            }));
        }

        [TestMethod]
        public void ConcatCopiesDoubleDoubleBlocksAlongsideHighPrecisionInputs() {
            ddouble standardValue = 1d + ddouble.ScaleB(ddouble.One, -80);
            qdouble highValue = 2d + qdouble.ScaleB(qdouble.One, -160);
            Matrix standardMatrix = new ddouble[,] { { 10d, standardValue } };
            Vector standardVector = (standardValue, 8);
            MatrixHP highMatrix = new double[,] { { 3d, 4d }, { 5d, 6d } };
            VectorHP highVector = (highValue, 2);

            MatrixHP mixed = MatrixHP.Concat(new object[,] {
                { highVector, highMatrix, standardVector },
                { 9d, standardMatrix, 12d },
            });
            MatrixHP standardOnly = MatrixHP.Concat(new Matrix[,] { { standardMatrix, standardMatrix } });

            standardVector[0] = 0d;
            standardMatrix[0, 1] = 0d;
            Assert.AreEqual((MatrixHP)new qdouble[,] {
                { highValue, 3d, 4d, standardValue }, { 2d, 5d, 6d, 8d }, { 9d, 10d, standardValue, 12d },
            }, mixed);
            Assert.AreEqual((MatrixHP)new qdouble[,] { { 10d, standardValue, 10d, standardValue } }, standardOnly);
        }

        [TestMethod]
        public void ConcatRejectsDoubleDoubleBlocksWithIncompatibleDimensions() {
            Matrix standardMatrix = Matrix.Identity(2);
            Vector standardVector = (1, 2);

            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[,] { { standardMatrix, 1d } }));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[,] { { standardVector }, { MatrixHP.Identity(2) } }));
        }

        [TestMethod]
        public void HorizontalAndVerticalConcatPreserveInputOrder() {
            VectorHP first = (1, 2), second = (3, 4);

            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 2 }, { 3, 4 } }), MatrixHP.VConcat(first, second));
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 3 }, { 2, 4 } }), MatrixHP.HConcat(first, second));
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 2 }, { 3, 4 } }), MatrixHP.VConcat(first.Horizontal, second.Horizontal));
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 3 }, { 2, 4 } }), MatrixHP.HConcat(first.Vertical, second.Vertical));
        }

        [TestMethod]
        public void ConcatConvertsEachSupportedBoxedScalarType() {
            MatrixHP matrix = MatrixHP.Concat(new object[,] { { 1.5d, 2, 3L, 4.5f, "5", (qdouble)6 } });

            Assert.AreEqual(new MatrixHP(new double[,] { { 1.5, 2, 3, 4.5, 5, 6 } }), matrix);
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[,] { { true } }));
        }

        [TestMethod]
        [DataRow(0, 1)]
        [DataRow(1, 0)]
        public void BlockConcatRejectsAnEmptyGridAlongEitherAxis(int rows, int columns) {
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.Concat(new object[rows, columns]));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.Concat(new Matrix[rows, columns]));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[rows, columns]));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new MatrixHP[rows, columns]));
        }

        [TestMethod]
        public void BlockConcatRejectsMismatchedHeightsAndWidths() {
            Matrix scalar = Matrix.Identity(1), tall = Matrix.Zero(2, 1), wide = Matrix.Zero(1, 2);
            MatrixHP scalarHP = scalar, tallHP = tall, wideHP = wide;

            Assert.ThrowsExactly<ArgumentException>(() => Matrix.Concat(new Matrix[,] { { tall, scalar } }));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.Concat(new Matrix[,] { { wide }, { scalar } }));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new MatrixHP[,] { { tallHP, scalarHP } }));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new MatrixHP[,] { { wideHP }, { scalarHP } }));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[,] { { tallHP, 1 } }));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Concat(new object[,] { { wideHP }, { 1 } }));
        }

        [TestMethod]
        public void HorizontalAndVerticalConcatRequireInputs() {
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.HConcat(Array.Empty<Matrix>()));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.VConcat(Array.Empty<Matrix>()));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.HConcat(Array.Empty<Vector>()));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.VConcat(Array.Empty<Vector>()));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.HConcat(Array.Empty<MatrixHP>()));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.VConcat(Array.Empty<MatrixHP>()));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.HConcat(Array.Empty<VectorHP>()));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.VConcat(Array.Empty<VectorHP>()));
        }

        [TestMethod]
        public void HorizontalAndVerticalConcatRejectMismatchedInputs() {
            Vector shortVector = (1, 2), longVector = (1, 2, 3);
            Matrix uneven = Matrix.Zero(3, 2), square = Matrix.Identity(2), wide = Matrix.Zero(2, 3);
            VectorHP shortHP = shortVector, longHP = longVector;
            MatrixHP unevenHP = uneven, squareHP = square;

            Assert.ThrowsExactly<ArgumentException>(() => Matrix.HConcat(shortVector, longVector));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.VConcat(shortVector, longVector));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.HConcat(uneven, square));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.VConcat(wide, square));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.HConcat(shortHP, longHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.VConcat(shortHP, longHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.HConcat(unevenHP, squareHP));
        }
    }
}
