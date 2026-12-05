using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace AlgebraTests {
    public partial class MatrixHPTests {
        [TestMethod]
        public void MixedRangeAndIndexListSlicesReadAndWriteInRequestedOrder() {
            MatrixHP matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            IEnumerable<int> reversed = new List<int> { 2, 0 };

            Assert.AreEqual((VectorHP)(8, 9), matrix[^1, 1..]);
            Assert.AreEqual(new MatrixHP(new double[,] { { 8, 9 }, { 2, 3 } }), matrix[reversed, 1..]);
            Assert.AreEqual(new MatrixHP(new double[,] { { 6, 4 }, { 9, 7 } }), matrix[1.., reversed]);

            matrix[reversed, 1..] = new double[,] { { 10, 11 }, { 12, 13 } };
            matrix[1.., reversed] = new double[,] { { 14, 15 }, { 16, 17 } };
            Assert.AreEqual(new MatrixHP(new double[,] { { 1, 12, 13 }, { 15, 5, 14 }, { 17, 10, 16 } }), matrix);

            matrix[^1, ^1] = null;
            Assert.AreEqual(qdouble.Zero, matrix[2, 2]);
        }

        [TestMethod]
        [DataRow(2, 3)]
        [DataRow(3, 2)]
        public void SliceAssignmentsRejectIncorrectShapesAlongEitherAxis(int rows, int columns) {
            Matrix matrix = Matrix.Identity(3), wrong = Matrix.Zero(rows, columns);
            MatrixHP matrixHP = matrix, wrongHP = wrong;
            int[] indices = [0, 2];

            Assert.ThrowsExactly<ArgumentException>(() => matrix[indices, indices] = wrong);
            Assert.ThrowsExactly<ArgumentException>(() => matrix[indices, ..2] = wrong);
            Assert.ThrowsExactly<ArgumentException>(() => matrix[..2, indices] = wrong);
            Assert.ThrowsExactly<ArgumentException>(() => matrixHP[indices, indices] = wrongHP);
            Assert.ThrowsExactly<ArgumentException>(() => matrixHP[indices, ..2] = wrongHP);
            Assert.ThrowsExactly<ArgumentException>(() => matrixHP[..2, indices] = wrongHP);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrixHP[..2, ..2] = wrongHP);

            Assert.IsTrue(Matrix.IsIdentity(matrix));
            Assert.IsTrue(MatrixHP.IsIdentity(matrixHP));
        }

        [TestMethod]
        public void RowAndColumnAssignmentsRequireTheMatchingVectorLength() {
            Matrix matrix = Matrix.Identity(3);
            MatrixHP matrixHP = matrix;
            Vector wrong = (1, 2);
            VectorHP wrongHP = wrong;

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrix[1, ..] = wrong);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrix[.., 1] = wrong);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrixHP[1, ..] = wrongHP);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => matrixHP[.., 1] = wrongHP);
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

        [TestMethod]
        public void FormattingPreservesMatrixLayoutAndHandlesInvalidMatrices() {
            Matrix matrix = new double[,] { { 1, 2 }, { 3, 4 } };
            MatrixHP matrixHP = matrix;
            Matrix invalid = Matrix.Invalid(2);
            MatrixHP invalidHP = invalid;
            CultureInfo culture = CultureInfo.InvariantCulture;
            string expected = $"[ [ {(qdouble)1:e2}, {(qdouble)2:e2} ], [ {(qdouble)3:e2}, {(qdouble)4:e2} ] ]";

            Assert.AreEqual("[ [ 1, 2 ], [ 3, 4 ] ]", matrixHP.ToString());
            Assert.AreEqual(expected, matrixHP.ToString("e2"));
            Assert.AreEqual(expected, matrixHP.ToString("e2", culture));
            Assert.AreEqual("invalid", invalidHP.ToString());
            Assert.AreEqual("invalid", invalidHP.ToString("e2"));
            Assert.AreEqual("invalid", invalidHP.ToString("e2", culture));
            Assert.AreEqual("invalid", invalid.ToString("e2"));
            Assert.AreEqual("invalid", invalid.ToString("e2", culture));
            Assert.AreEqual(4d, ((double[,])matrix)[1, 1]);
        }

        [TestMethod]
        public void MatrixEqualityHandlesAliasesNullsAndDifferentElements() {
            Matrix value = Matrix.Identity(2), alias = value;
            MatrixHP valueHP = value, aliasHP = valueHP;

            Assert.IsTrue(value == alias);
            Assert.IsFalse(null == value);
            Assert.IsFalse(value == null);
            Assert.IsTrue(valueHP == aliasHP);
            Assert.IsFalse(null == valueHP);
            Assert.IsFalse(valueHP == null);
            Assert.IsFalse(valueHP == MatrixHP.Zero(2));
            Assert.IsFalse(valueHP.Equals(null));
            Assert.IsFalse(valueHP.Equals(new object()));
            Assert.ThrowsExactly<ArgumentNullException>(() => new MatrixHP((double[,])null));
        }
    }
}
