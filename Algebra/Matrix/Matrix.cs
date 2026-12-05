using DoubleDouble;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    [DebuggerDisplay("{ToString(),nq}")]
    public partial class Matrix :
        ICloneable, IFormattable,
        IEnumerable<(int row_index, int column_index, ddouble val)>,
        IAdditionOperators<Matrix, Matrix, Matrix>,
        ISubtractionOperators<Matrix, Matrix, Matrix>,
        IMultiplyOperators<Matrix, Matrix, Matrix>,
        IUnaryPlusOperators<Matrix, Matrix>,
        IUnaryNegationOperators<Matrix, Matrix> {

        internal readonly ddouble[,] e;

        /// <summary>Initializes a new instance.</summary>
        /// <param name="m">The array of matrix elements.</param>
        protected Matrix(ddouble[,] m, bool cloning) {
            this.e = cloning ? (ddouble[,])m.Clone() : m;
        }

        /// <summary>Initializes a new instance.</summary>
        /// <param name="rows">The number of rows.</param>
        /// <param name="columns">The number of columns.</param>
        protected Matrix(int rows, int columns) {
            if (rows <= 0 || columns <= 0) {
                throw new ArgumentOutOfRangeException($"{nameof(rows)},{nameof(columns)}");
            }

            this.e = new ddouble[rows, columns];
        }

        /// <summary>Initializes a new instance.</summary>
        /// <param name="m">The array of matrix elements.</param>
        public Matrix(double[,] m) : this(m.GetLength(0), m.GetLength(1)) {
            ArgumentNullException.ThrowIfNull(m, nameof(m));

            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    e[i, j] = m[i, j];
                }
            }
        }

        /// <summary>Initializes a new instance.</summary>
        /// <param name="m">The array of matrix elements.</param>
        public Matrix(ddouble[,] m) : this(m, cloning: true) { }

        /// <summary>The number of rows.</summary>
        public int Rows => e.GetLength(0);

        /// <summary>The number of columns.</summary>
        public int Columns => e.GetLength(1);

        /// <summary>The shape as a pair of row and column counts.</summary>
        public (int rows, int columns) Shape => (e.GetLength(0), e.GetLength(1));

        /// <summary>The size of a square matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int Size {
            get {
                if (!IsSquare(this)) {
                    throw new ArithmeticException("not square matrix");
                }

                return Rows;
            }
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator ddouble[,](Matrix matrix) {
            return (ddouble[,])matrix.e.Clone();
        }

        /// <summary>Converts between an array and this type.</summary>
        public static explicit operator double[,](Matrix matrix) {
            ddouble[,] e = matrix.e;
            double[,] ret = new double[e.GetLength(0), e.GetLength(1)];

            for (int i = 0; i < e.GetLength(0); i++) {
                for (int j = 0; j < e.GetLength(1); j++) {
                    ret[i, j] = (double)e[i, j];
                }
            }

            return ret;
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator Matrix(ddouble[,] arr) {
            return new Matrix(arr);
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator Matrix(double[,] arr) {
            return new Matrix(arr);
        }

        /// <summary>Copies a high-precision matrix with its elements rounded to double-double precision.</summary>
        public static explicit operator Matrix(MatrixHP matrix) {
            ArgumentNullException.ThrowIfNull(matrix);

            int rows = matrix.Rows, columns = matrix.Columns;
            ddouble[,] elements = new ddouble[rows, columns];
            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    elements[i, j] = (ddouble)matrix.e[i, j];
                }
            }
            return new Matrix(elements, cloning: false);
        }

        /// <summary>The transpose of the matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix T => Transpose(this);

        /// <summary>The transpose of the matrix.</summary>
        public static Matrix Transpose(Matrix m) {
            Matrix ret = new(m.Columns, m.Rows);

            for (int i = 0; i < m.Rows; i++) {
                for (int j = 0; j < m.Columns; j++) {
                    ret.e[j, i] = m.e[i, j];
                }
            }

            return ret;
        }

        /// <summary>The inverse matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix Inverse => Invert(this);

        /// <summary>The inverse matrix.</summary>
        public static Matrix Invert(Matrix m) {
            if (IsZero(m) || !IsFinite(m)) {
                return Invalid(m.Columns, m.Rows);
            }
            if (m.Rows == m.Columns) {
                if (m.Rows == 1) {
                    return new Matrix(new ddouble[,] { { 1d / m.e[0, 0] } }, cloning: false);
                }
                if (m.Rows == 2) {
                    return Invert2x2(m);
                }
                if (m.Rows == 3) {
                    return Invert3x3(m);
                }

                return GaussianEliminate(m);
            }

            // Computing the Gram matrix squares the condition number. Keep
            // additional precision through the intermediate products.
            return (Matrix)MatrixHP.Invert(m);
        }

        /// <summary>The norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Norm =>
            IsFinite(this) ? (IsZero(this) ? 0d : ddouble.Ldexp(ddouble.Sqrt(ScaleB(this, -MaxExponent).SquareNorm), MaxExponent))
            : !IsValid(this) ? ddouble.NaN : ddouble.PositiveInfinity;

        /// <summary>The squared norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble SquareNorm {
            get {
                ddouble sum_sq = 0d;

                for (int i = 0; i < Rows; i++) {
                    for (int j = 0; j < Columns; j++) {
                        sum_sq += e[i, j] * e[i, j];
                    }
                }

                return sum_sq;
            }
        }

        /// <summary>The sum of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Sum {
            get {
                ddouble sum = 0d;

                for (int i = 0; i < Rows; i++) {
                    for (int j = 0; j < Columns; j++) {
                        sum += e[i, j];
                    }
                }

                return sum;
            }
        }

        /// <summary>The arithmetic mean of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Mean => Sum / checked(Rows * Columns);

        /// <summary>The largest base-two exponent among finite elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int MaxExponent {
            get {
                int max_exponent = int.MinValue + 1; // abs(int.minvalue) throw arithmetic exception

                for (int i = 0; i < Rows; i++) {
                    for (int j = 0; j < Columns; j++) {
                        if (ddouble.IsFinite(e[i, j])) {
                            max_exponent = int.Max(ddouble.ILogB(e[i, j]), max_exponent);
                        }
                    }
                }

                return max_exponent;
            }
        }

        /// <summary>Scales each element by a power of two.</summary>
        public static Matrix ScaleB(Matrix matrix, int n) {
            Matrix ret = matrix.Copy();

            for (int i = 0; i < ret.Rows; i++) {
                for (int j = 0; j < ret.Columns; j++) {
                    ret.e[i, j] = ddouble.Ldexp(ret.e[i, j], n);
                }
            }

            return ret;
        }

        /// <summary>The row vector.</summary>
        /// <param name="row_index">The row index.</param>
        public Vector Horizontal(int row_index) {
            Vector ret = Vector.Zero(Columns);

            for (int i = 0; i < Columns; i++) {
                ret.v[i] = e[row_index, i];
            }

            return ret;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Vector[] Horizontals => [.. (new Vector[Rows]).Select((_, idx) => Horizontal(idx))];

        /// <summary>The column vector.</summary>
        /// <param name="column_index">The column index.</param>
        public Vector Vertical(int column_index) {
            Vector ret = Vector.Zero(Rows);

            for (int i = 0; i < Rows; i++) {
                ret.v[i] = e[i, column_index];
            }

            return ret;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Vector[] Verticals => [.. (new Vector[Columns]).Select((_, idx) => Vertical(idx))];

        /// <summary>The diagonal elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble[] Diagonals {
            get {
                if (!IsSquare(this)) {
                    throw new ArithmeticException("not square matrix");
                }

                ddouble[] diagonals = new ddouble[Size];

                for (int i = 0; i < Size; i++) {
                    diagonals[i] = e[i, i];
                }

                return diagonals;
            }
        }


        public static Matrix FromDiagonals(ddouble[] vs) {
            ddouble[,] v = new ddouble[vs.Length, vs.Length];

            for (int i = 0; i < vs.Length; i++) {
                v[i, i] = vs[i];
            }

            return new Matrix(v, cloning: false);
        }

        public static Vector Flatten(Matrix matrix) {
            ddouble[] v = new ddouble[matrix.Rows * matrix.Columns];

            for (int i = 0, idx = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++, idx++) {
                    v[idx] = matrix.e[i, j];
                }
            }

            return new Vector(v, cloning: false);
        }

        /// <summary>Creates a zero matrix.</summary>
        /// <param name="rows">The number of rows.</param>
        /// <param name="columns">The number of columns.</param>
        public static Matrix Zero(int rows, int columns) {
            return new Matrix(rows, columns);
        }

        /// <summary>Creates a zero matrix.</summary>
        /// <param name="size">The size of the square matrix.</param>
        public static Matrix Zero(int size) {
            return new Matrix(size, size);
        }

        /// <summary>Creates a matrix filled with the specified value.</summary>
        public static Matrix Fill(int rows, int columns, ddouble value) {
            ddouble[,] v = new ddouble[rows, columns];

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    v[i, j] = value;
                }
            }

            return new Matrix(v, cloning: false);
        }

        /// <summary>Creates a matrix filled with the specified value.</summary>
        public static Matrix Fill(int size, ddouble value) {
            return Fill(size, size, value);
        }

        /// <summary>Creates an identity matrix.</summary>
        /// <param name="size">The size of the square matrix.</param>
        public static Matrix Identity(int size) {
            Matrix ret = new(size, size);

            for (int i = 0; i < size; i++) {
                for (int j = 0; j < size; j++) {
                    ret.e[i, j] = (i == j) ? 1 : 0;
                }
            }

            return ret;
        }

        /// <summary>Creates a matrix filled with NaN.</summary>
        /// <param name="rows">The number of rows.</param>
        /// <param name="columns">The number of columns.</param>
        public static Matrix Invalid(int rows, int columns) {
            return Fill(rows, columns, value: ddouble.NaN);
        }

        /// <summary>Creates a matrix filled with NaN.</summary>
        /// <param name="size">The size of the square matrix.</param>
        public static Matrix Invalid(int size) {
            return Fill(size, value: ddouble.NaN);
        }

        /// <summary>Determines whether the matrix is square.</summary>
        public static bool IsSquare(Matrix matrix) {
            return matrix.Rows == matrix.Columns;
        }

        /// <summary>Determines whether the matrix is diagonal.</summary>
        public static bool IsDiagonal(Matrix matrix) {
            if (!IsSquare(matrix)) {
                return false;
            }

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (i != j && matrix.e[i, j] != 0) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether the matrix is zero.</summary>
        public static bool IsZero(Matrix matrix) {
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (matrix.e[i, j] != 0d) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether the matrix is an identity matrix.</summary>
        public static bool IsIdentity(Matrix matrix) {
            if (!IsSquare(matrix)) {
                return false;
            }

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (i == j) {
                        if (matrix.e[i, j] != 1d) {
                            return false;
                        }
                    }
                    else {
                        if (matrix.e[i, j] != 0d) {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether the matrix is symmetric.</summary>
        public static bool IsSymmetric(Matrix matrix) {
            if (!IsSquare(matrix)) {
                return false;
            }

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = i + 1; j < matrix.Columns; j++) {
                    if (matrix.e[i, j] != matrix.e[j, i]) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether all matrix elements are finite.</summary>
        public static bool IsFinite(Matrix matrix) {
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (!ddouble.IsFinite(matrix.e[i, j])) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether the matrix contains an infinite element.</summary>
        public static bool IsInfinity(Matrix matrix) {
            if (!IsValid(matrix)) {
                return false;
            }

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (ddouble.IsInfinity(matrix.e[i, j])) {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>Determines whether the matrix is nonempty and contains no NaN elements.</summary>
        public static bool IsValid(Matrix matrix) {
            if (matrix.Rows < 1 || matrix.Columns < 1) {
                return false;
            }

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (ddouble.IsNaN(matrix.e[i, j])) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether the matrix is invertible.</summary>
        public static bool IsRegular(Matrix matrix) {
            return IsFinite(Invert(matrix));
        }

        /// <summary>Determines whether the specified object is equal to this instance.</summary>
        public override bool Equals(object obj) {
            return (obj is not null) && obj is Matrix matrix && matrix == this;
        }

        /// <summary>Returns a hash code.</summary>
        public override int GetHashCode() {
            return e[0, 0].GetHashCode();
        }

        /// <summary>Creates a clone.</summary>
        public object Clone() {
            return new Matrix(e);
        }

        /// <summary>Creates a deep copy.</summary>
        public Matrix Copy() {
            return new Matrix(e);
        }

        public IEnumerator<(int row_index, int column_index, ddouble val)> GetEnumerator() {
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    yield return (i, j, e[i, j]);
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
