using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    public partial class MatrixTests {
        [TestMethod]
        [DataRow(0, 2)]
        [DataRow(2, 0)]
        public void EmptyMatrixShapesAreInvalidAndInvalidFactorySizesThrow(int rows, int columns) {
            Matrix empty = new ddouble[rows, columns];
            MatrixHP emptyHP = new qdouble[rows, columns];

            Assert.IsFalse(Matrix.IsValid(empty));
            Assert.IsFalse(MatrixHP.IsValid(emptyHP));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Matrix.Zero(rows, columns));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MatrixHP.Zero(rows, columns));
        }

        [TestMethod]
        public void MatrixPredicatesRejectRectangularAndNonidentityInputs() {
            Matrix wide = Matrix.Zero(2, 3), wrongDiagonal = Matrix.Fill(2, 2);
            Matrix offDiagonal = new double[,] { { 1, 1 }, { 0, 1 } };
            MatrixHP wideHP = wide, wrongDiagonalHP = wrongDiagonal, offDiagonalHP = offDiagonal;

            Assert.IsFalse(Matrix.IsDiagonal(wide));
            Assert.IsFalse(Matrix.IsSymmetric(wide));
            Assert.IsFalse(Matrix.IsIdentity(wide));
            Assert.IsFalse(Matrix.IsIdentity(wrongDiagonal));
            Assert.IsFalse(Matrix.IsIdentity(offDiagonal));
            Assert.IsFalse(Matrix.IsSymmetric(offDiagonal));
            Assert.ThrowsExactly<ArithmeticException>(() => _ = wide.Diagonals);

            Assert.IsFalse(MatrixHP.IsDiagonal(wideHP));
            Assert.IsFalse(MatrixHP.IsSymmetric(wideHP));
            Assert.IsFalse(MatrixHP.IsIdentity(wideHP));
            Assert.IsFalse(MatrixHP.IsIdentity(wrongDiagonalHP));
            Assert.IsFalse(MatrixHP.IsIdentity(offDiagonalHP));
            Assert.IsFalse(MatrixHP.IsSymmetric(offDiagonalHP));
            Assert.ThrowsExactly<ArithmeticException>(() => _ = wideHP.Diagonals);
        }

        [TestMethod]
        public void MatrixNormAndInfinityDetectionDistinguishZeroFiniteAndInvalidValues() {
            Matrix zero = Matrix.Zero(2);
            Matrix finite = new double[,] { { 1, 2 }, { 3, 4 } };
            Matrix infinity = new double[,] { { 1, 2 }, { 3, double.NegativeInfinity } };
            Matrix invalid = new double[,] { { double.NaN, 2 }, { 3, double.PositiveInfinity } };
            MatrixHP zeroHP = zero, finiteHP = finite, infinityHP = infinity, invalidHP = invalid;

            Assert.AreEqual(ddouble.Zero, zero.Norm);
            Assert.IsFalse(Matrix.IsInfinity(finite));
            Assert.IsTrue(Matrix.IsInfinity(infinity));
            Assert.IsFalse(Matrix.IsInfinity(invalid));
            Assert.IsTrue(ddouble.IsPositiveInfinity(infinity.Norm));
            Assert.IsTrue(ddouble.IsNaN(invalid.Norm));

            Assert.AreEqual(qdouble.Zero, zeroHP.Norm);
            Assert.IsFalse(MatrixHP.IsInfinity(finiteHP));
            Assert.IsTrue(MatrixHP.IsInfinity(infinityHP));
            Assert.IsFalse(MatrixHP.IsInfinity(invalidHP));
            Assert.IsTrue(qdouble.IsPositiveInfinity(infinityHP.Norm));
            Assert.IsTrue(qdouble.IsNaN(invalidHP.Norm));
        }

        [TestMethod]
        [DataRow(2, 3)]
        [DataRow(3, 2)]
        public void ElementwiseOperatorsRejectMismatchesAlongEitherAxis(int rows, int columns) {
            Matrix a = Matrix.Identity(2), b = Matrix.Zero(rows, columns);
            MatrixHP aHP = a, bHP = b;

            Assert.ThrowsExactly<ArgumentException>(() => _ = a + b);
            Assert.ThrowsExactly<ArgumentException>(() => _ = a - b);
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.ElementwiseMul(a, b));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.ElementwiseDiv(a, b));
            Assert.ThrowsExactly<ArgumentException>(() => _ = aHP + bHP);
            Assert.ThrowsExactly<ArgumentException>(() => _ = aHP - bHP);
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.ElementwiseMul(aHP, bHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.ElementwiseDiv(aHP, bHP));
            Assert.AreNotEqual(a, b);
            Assert.AreNotEqual(aHP, bHP);
        }

        [TestMethod]
        public void MatrixProductsRejectIncompatibleInnerDimensions() {
            Matrix matrix = Matrix.Identity(2);
            MatrixHP matrixHP = matrix;
            Vector vector = (1, 2, 3);
            VectorHP vectorHP = vector;

            Assert.ThrowsExactly<ArgumentException>(() => _ = matrix * Matrix.Zero(3, 2));
            Assert.ThrowsExactly<ArgumentException>(() => _ = matrix * vector);
            Assert.ThrowsExactly<ArgumentException>(() => _ = vector * matrix);
            Assert.ThrowsExactly<ArgumentException>(() => _ = matrixHP * vectorHP);
            Assert.ThrowsExactly<ArgumentException>(() => _ = vectorHP * matrixHP);
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void DiagonalAdditionTouchesOnlyTheExistingDiagonalOfARectangularMatrix(bool transpose) {
            Matrix matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
            Matrix expected = new double[,] { { 11, 2, 3 }, { 4, 15, 6 } };
            if (transpose) {
                matrix = matrix.T;
                expected = expected.T;
            }

            Assert.AreEqual(expected, Matrix.DiagonalAdd(matrix, 10));
            Assert.AreEqual(1d, (double)matrix[0, 0]);
        }

        [TestMethod]
        public void MatrixPredicatesCoverMatchesAndCompleteScans() {
            Matrix matrix = new double[,] { { 1, -2 }, { 3, -4 } };
            MatrixHP matrixHP = matrix;

            Assert.IsTrue(Matrix.Any(matrix, x => x < 0));
            Assert.IsFalse(Matrix.Any(matrix, x => x == 0));
            Assert.IsTrue(Matrix.All(matrix, x => x != 0));
            Assert.IsFalse(Matrix.All(matrix, x => x > 0));
            Assert.AreEqual(2L, Matrix.Count(matrix, x => x > 0));

            Assert.IsFalse(MatrixHP.Any(matrixHP, x => x == 0));
            Assert.IsTrue(MatrixHP.All(matrixHP, x => x != 0));
        }

        [TestMethod]
        public void DecompositionsAndSolversRejectInvalidDimensions() {
            Matrix wide = Matrix.Zero(2, 3), square = Matrix.Identity(2);
            MatrixHP wideHP = wide, squareHP = square;
            Vector rhs = (1, 2, 3);
            VectorHP rhsHP = rhs;

            Assert.ThrowsExactly<ArgumentException>(() => Matrix.QR(wide));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.LU(wide));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.Cholesky(wide));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.EigenValues(wide));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.EigenValues(new ddouble[0, 0]));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.Solve(wide, rhs));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.Solve(square, rhs));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.SolvePositiveSymmetric(wide, rhs));
            Assert.ThrowsExactly<ArgumentException>(() => Matrix.SolvePositiveSymmetric(square, rhs));

            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.QR(wideHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.LU(wideHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Cholesky(wideHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.EigenValues(wideHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.EigenValues(new qdouble[0, 0]));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Solve(wideHP, rhsHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.Solve(squareHP, rhsHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.SolvePositiveSymmetric(wideHP, rhsHP));
            Assert.ThrowsExactly<ArgumentException>(() => MatrixHP.SolvePositiveSymmetric(squareHP, rhsHP));
        }

        [TestMethod]
        public void ZeroMatrixReconstructsAndHasZeroSingularValues() {
            Matrix zero = Matrix.Zero(2);
            MatrixHP zeroHP = zero;
            (Matrix q, Matrix r) = Matrix.QR(zero);
            (Matrix u, Vector s, Matrix v) = Matrix.SVD(zero);
            (MatrixHP uHP, VectorHP sHP, MatrixHP vHP) = MatrixHP.SVD(zeroHP);
            (MatrixHP pHP, MatrixHP lHP, MatrixHP rHP) = MatrixHP.LU(zeroHP);

            Assert.IsTrue(Matrix.IsZero(q * r));
            Assert.AreEqual(Matrix.Identity(2), u);
            Assert.IsTrue(Vector.IsZero(s));
            Assert.AreEqual(Matrix.Identity(2), v);
            Assert.AreEqual(MatrixHP.Identity(2), uHP);
            Assert.IsTrue(VectorHP.IsZero(sHP));
            Assert.AreEqual(MatrixHP.Identity(2), vHP);
            Assert.AreEqual(MatrixHP.Identity(2), pHP);
            Assert.IsFalse(MatrixHP.IsValid(lHP));
            Assert.IsTrue(MatrixHP.IsZero(rHP));
            Assert.IsTrue(Matrix.IsZero(Matrix.Cholesky(zero)));
            Assert.IsTrue(MatrixHP.IsZero(MatrixHP.Cholesky(zeroHP)));
            Assert.IsFalse(MatrixHP.IsValid(zeroHP.Inverse));
        }

        [TestMethod]
        public void LuOfANonzeroSingularMatrixReturnsIdentityPermutationAndInvalidLowerFactor() {
            MatrixHP matrix = new double[,] { { 1, 2 }, { 2, 4 } };
            (MatrixHP permutation, MatrixHP lower, MatrixHP upper) = MatrixHP.LU(matrix);

            Assert.IsTrue(MatrixHP.IsIdentity(permutation));
            Assert.IsFalse(MatrixHP.IsValid(lower));
            Assert.IsTrue(MatrixHP.IsZero(upper));
        }

        [TestMethod]
        public void NonFiniteCoefficientMatricesReturnInvalidResults() {
            Matrix invalid = new double[,] { { 1, double.PositiveInfinity }, { 2, 3 } };
            MatrixHP invalidHP = invalid;
            Vector rhs = (1, 2);
            VectorHP rhsHP = rhs;

            (Matrix q, Matrix r) = Matrix.QR(invalid);
            (Matrix u, Vector s, Matrix v) = Matrix.SVD(invalid);
            (_, Matrix lower, Matrix upper) = Matrix.LU(invalid);
            (_, MatrixHP lowerHP, MatrixHP upperHP) = MatrixHP.LU(invalidHP);

            Assert.IsFalse(Matrix.IsValid(q));
            Assert.IsFalse(Matrix.IsValid(r));
            Assert.IsFalse(Matrix.IsValid(u));
            Assert.IsFalse(Vector.IsValid(s));
            Assert.IsFalse(Matrix.IsValid(v));
            Assert.IsFalse(Matrix.IsValid(lower));
            Assert.IsFalse(Matrix.IsValid(upper));
            Assert.IsFalse(MatrixHP.IsValid(lowerHP));
            Assert.IsFalse(MatrixHP.IsValid(upperHP));
            Assert.IsFalse(Vector.IsValid(Matrix.Solve(invalid, rhs)));
            Assert.IsFalse(VectorHP.IsValid(MatrixHP.Solve(invalidHP, rhsHP)));
            Assert.IsFalse(MatrixHP.IsValid(invalidHP.Inverse));
        }

        [TestMethod]
        public void CholeskyHonorsTheSymmetryCheckAndRejectsIndefiniteAndNonFiniteInputs() {
            Matrix asymmetric = new double[,] { { 4, 0 }, { 2, 5 } };
            Matrix indefinite = new double[,] { { 1, 2 }, { 2, 1 } };
            Matrix nonFinite = Matrix.Fill(2, ddouble.PositiveInfinity);
            Matrix expected = new double[,] { { 2, 0 }, { 1, 2 } };

            Assert.IsFalse(Matrix.IsValid(Matrix.Cholesky(asymmetric)));
            Assert.IsFalse(MatrixHP.IsValid(MatrixHP.Cholesky(asymmetric)));
            Assert.AreEqual(expected, Matrix.Cholesky(asymmetric, enable_check_symmetric: false));
            Assert.AreEqual((MatrixHP)expected, MatrixHP.Cholesky(asymmetric, enable_check_symmetric: false));
            Assert.IsFalse(Matrix.IsValid(Matrix.Cholesky(nonFinite)));
            Assert.IsFalse(MatrixHP.IsValid(MatrixHP.Cholesky(nonFinite)));
            Assert.IsFalse(Matrix.IsValid(Matrix.InversePositiveSymmetric(indefinite)));
            Assert.IsFalse(Vector.IsValid(Matrix.SolvePositiveSymmetric(indefinite, (1, 2))));
        }

        [TestMethod]
        public void DifferentEigenvectorPathsReturnOrderedOrInvalidResults() {
            Matrix diagonal = Matrix.FromDiagonals([-2, 3, 1]);
            Matrix invalid = new double[,] { { 1, double.NaN }, { 2, 3 } };
            ddouble[] expected = [3, -2, 1];
            qdouble[] expectedHP = [3, -2, 1];

            CollectionAssert.AreEqual(expected, Matrix.EigenValues(diagonal));
            CollectionAssert.AreEqual(expectedHP, MatrixHP.EigenValues(diagonal));
            var (values, vectors) = MatrixHP.EigenValueVectorHPs(diagonal);
            CollectionAssert.AreEqual(expectedHP, values);
            CollectionAssert.AreEqual(new VectorHP[] { (0, 1, 0), (1, 0, 0), (0, 0, 1) }, vectors);

            Assert.IsTrue(Array.TrueForAll(Matrix.EigenValues(invalid), ddouble.IsNaN));
            Assert.IsTrue(Array.TrueForAll(Matrix.EigenValueVectors(invalid).eigen_vectors, x => !Vector.IsValid(x)));
            Assert.IsTrue(Array.TrueForAll(MatrixHP.EigenValues(invalid), qdouble.IsNaN));
            Assert.IsTrue(Array.TrueForAll(MatrixHP.EigenValueVectorHPs(invalid).eigen_vectors, x => !VectorHP.IsValid(x)));
        }

        [TestMethod]
        public void EigenIterationsRespectAnExplicitBudgetWhenTheShiftIsNotReal() {
            Matrix matrix = new double[,] { { 0, 1, 0 }, { 0, 0, -1 }, { 1, 1, 0 } };
            ddouble[] values = Matrix.EigenValues(matrix, precision_level: 0);
            qdouble[] valuesHP = MatrixHP.EigenValues(matrix, precision_level: 0);

            Assert.HasCount(3, values);
            Assert.HasCount(3, valuesHP);
            Assert.IsTrue(Array.TrueForAll(values, ddouble.IsFinite));
            Assert.IsTrue(Array.TrueForAll(valuesHP, qdouble.IsFinite));
            Assert.IsTrue(ddouble.Abs(((Vector)values).Sum - matrix.Trace) < 1e-28);
            Assert.IsTrue(qdouble.Abs(((VectorHP)valuesHP).Sum - ((MatrixHP)matrix).Trace) < 1e-58);
        }

        [TestMethod]
        public void QrSkipsAZeroColumnAndReconstructsTheRemainingColumns() {
            Matrix matrix = new double[,] { { 0, 1, 2 }, { 0, 3, 4 }, { 0, 0, 1 } };
            MatrixHP matrixHP = matrix;
            (Matrix q, Matrix r) = Matrix.QR(matrix);
            (MatrixHP qHP, MatrixHP rHP) = MatrixHP.QR(matrixHP);

            Assert.IsTrue((matrix - q * r).Norm < 1e-28);
            Assert.IsTrue((matrixHP - qHP * rHP).Norm < 1e-58);
            Assert.IsTrue(Vector.IsZero(r[.., 0]));
            Assert.IsTrue(VectorHP.IsZero(rHP[.., 0]));
        }
    }
}
