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
    public partial class MatrixHP :
        ICloneable, IFormattable,
        IEnumerable<(int row_index, int column_index, qdouble val)>,
        IAdditionOperators<MatrixHP, MatrixHP, MatrixHP>,
        ISubtractionOperators<MatrixHP, MatrixHP, MatrixHP>,
        IMultiplyOperators<MatrixHP, MatrixHP, MatrixHP>,
        IUnaryPlusOperators<MatrixHP, MatrixHP>,
        IUnaryNegationOperators<MatrixHP, MatrixHP> {

        internal readonly qdouble[,] e;

        /// <summary>Initializes a new instance.</summary>
        /// <param name="m">The array of matrix elements.</param>
        protected MatrixHP(qdouble[,] m, bool cloning) {
            ArgumentNullException.ThrowIfNull(m);
            this.e = cloning ? (qdouble[,])m.Clone() : m;

            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    e[i, j] ??= qdouble.Zero;
                }
            }
        }

        /// <summary>Initializes a new instance.</summary>
        /// <param name="rows">The number of rows.</param>
        /// <param name="columns">The number of columns.</param>
        protected MatrixHP(int rows, int columns) {
            if (rows <= 0 || columns <= 0) {
                throw new ArgumentOutOfRangeException($"{nameof(rows)},{nameof(columns)}");
            }

            this.e = new qdouble[rows, columns];

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    e[i, j] = qdouble.Zero;
                }
            }
        }

        /// <summary>Initializes a new instance.</summary>
        /// <param name="m">The array of matrix elements.</param>
        public MatrixHP(double[,] m) : this((m ?? throw new ArgumentNullException(nameof(m))).GetLength(0), m.GetLength(1)) {

            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    e[i, j] = m[i, j];
                }
            }
        }

        /// <summary>Initializes a new instance.</summary>
        /// <param name="m">The array of matrix elements.</param>
        public MatrixHP(qdouble[,] m) : this(m, cloning: true) { }

        /// <summary>Copies the double-double elements into a high-precision matrix.</summary>
        public MatrixHP(ddouble[,] m) {
            ArgumentNullException.ThrowIfNull(m);

            int rows = m.GetLength(0), columns = m.GetLength(1);
            this.e = new qdouble[rows, columns];
            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    e[i, j] = m[i, j];
                }
            }
        }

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
        public static implicit operator qdouble[,](MatrixHP matrix) {
            return (qdouble[,])matrix.e.Clone();
        }

        /// <summary>Copies the elements into an array, rounding them to double-double precision.</summary>
        public static explicit operator ddouble[,](MatrixHP matrix) {
            ArgumentNullException.ThrowIfNull(matrix);

            int rows = matrix.Rows, columns = matrix.Columns;
            ddouble[,] elements = new ddouble[rows, columns];
            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    elements[i, j] = (ddouble)matrix.e[i, j];
                }
            }
            return elements;
        }

        /// <summary>Converts between an array and this type.</summary>
        public static explicit operator double[,](MatrixHP matrix) {
            qdouble[,] e = matrix.e;
            double[,] ret = new double[e.GetLength(0), e.GetLength(1)];

            for (int i = 0; i < e.GetLength(0); i++) {
                for (int j = 0; j < e.GetLength(1); j++) {
                    ret[i, j] = (double)e[i, j];
                }
            }

            return ret;
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator MatrixHP(qdouble[,] arr) {
            return new MatrixHP(arr);
        }

        /// <summary>Creates a high-precision matrix from a double-double array.</summary>
        public static implicit operator MatrixHP(ddouble[,] arr) {
            return new MatrixHP(arr);
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator MatrixHP(double[,] arr) {
            return new MatrixHP(arr);
        }

        /// <summary>Creates a high-precision copy of a double-double matrix.</summary>
        public static implicit operator MatrixHP(Matrix matrix) {
            ArgumentNullException.ThrowIfNull(matrix);
            return new MatrixHP(matrix.e);
        }

        /// <summary>The transpose of the matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public MatrixHP T => Transpose(this);

        /// <summary>The transpose of the matrix.</summary>
        public static MatrixHP Transpose(MatrixHP m) {
            MatrixHP ret = new(m.Columns, m.Rows);

            for (int i = 0; i < m.Rows; i++) {
                for (int j = 0; j < m.Columns; j++) {
                    ret.e[j, i] = m.e[i, j];
                }
            }

            return ret;
        }

        /// <summary>The inverse matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public MatrixHP Inverse => Invert(this);

        /// <summary>The inverse matrix.</summary>
        public static MatrixHP Invert(MatrixHP m) {
            if (IsZero(m) || !IsFinite(m)) {
                return Invalid(m.Columns, m.Rows);
            }
            if (m.Rows == m.Columns) {
                if (m.Rows == 1) {
                    return new MatrixHP(new qdouble[,] { { 1d / m.e[0, 0] } }, cloning: false);
                }
                if (m.Rows == 2) {
                    return Invert2x2(m);
                }
                if (m.Rows == 3) {
                    return Invert3x3(m);
                }

                return GaussianEliminate(m);
            }

            int exponent = m.MaxExponent;
            MatrixHP scaled = ScaleB(m, -exponent), transposed = scaled.T;
            MatrixHP inverse = m.Rows < m.Columns
                ? transposed * InversePositiveSymmetric(scaled * transposed, enable_check_symmetric: false)
                : InversePositiveSymmetric(transposed * scaled, enable_check_symmetric: false) * transposed;
            return ScaleB(inverse, -exponent);
        }

        /// <summary>The norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Norm =>
            IsFinite(this) ? (IsZero(this) ? 0d : qdouble.Ldexp(qdouble.Sqrt(ScaleB(this, -MaxExponent).SquareNorm), MaxExponent))
            : !IsValid(this) ? qdouble.NaN : qdouble.PositiveInfinity;

        /// <summary>The squared norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble SquareNorm {
            get {
                qdouble sum_sq = 0d;

                for (int i = 0; i < Rows; i++) {
                    for (int j = 0; j < Columns; j++) {
                        sum_sq += qdouble.Square(e[i, j]);
                    }
                }

                return sum_sq;
            }
        }

        /// <summary>The sum of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Sum => EnumerateElements().Sum();

        /// <summary>The arithmetic mean of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Mean => EnumerateElements().Average();

        private IEnumerable<qdouble> EnumerateElements() {
            int rows = Rows, columns = Columns;
            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    yield return e[i, j];
                }
            }
        }

        /// <summary>The largest base-two exponent among finite elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int MaxExponent {
            get {
                int max_exponent = int.MinValue + 1; // abs(int.minvalue) throw arithmetic exception

                for (int i = 0; i < Rows; i++) {
                    for (int j = 0; j < Columns; j++) {
                        if (qdouble.IsFinite(e[i, j])) {
                            max_exponent = int.Max(qdouble.ILogB(e[i, j]), max_exponent);
                        }
                    }
                }

                return max_exponent;
            }
        }

        /// <summary>Scales each element by a power of two.</summary>
        public static MatrixHP ScaleB(MatrixHP matrix, int n) {
            MatrixHP ret = matrix.Copy();

            for (int i = 0; i < ret.Rows; i++) {
                for (int j = 0; j < ret.Columns; j++) {
                    ret.e[i, j] = qdouble.Ldexp(ret.e[i, j], n);
                }
            }

            return ret;
        }

        /// <summary>The row vector.</summary>
        /// <param name="row_index">The row index.</param>
        public VectorHP Horizontal(int row_index) {
            VectorHP ret = VectorHP.Zero(Columns);

            for (int i = 0; i < Columns; i++) {
                ret.v[i] = e[row_index, i];
            }

            return ret;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public VectorHP[] Horizontals => [.. (new VectorHP[Rows]).Select((_, idx) => Horizontal(idx))];

        /// <summary>The column vector.</summary>
        /// <param name="column_index">The column index.</param>
        public VectorHP Vertical(int column_index) {
            VectorHP ret = VectorHP.Zero(Rows);

            for (int i = 0; i < Rows; i++) {
                ret.v[i] = e[i, column_index];
            }

            return ret;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public VectorHP[] Verticals => [.. (new VectorHP[Columns]).Select((_, idx) => Vertical(idx))];

        /// <summary>The diagonal elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble[] Diagonals {
            get {
                if (!IsSquare(this)) {
                    throw new ArithmeticException("not square matrix");
                }

                qdouble[] diagonals = new qdouble[Size];

                for (int i = 0; i < Size; i++) {
                    diagonals[i] = e[i, i];
                }

                return diagonals;
            }
        }


        public static MatrixHP FromDiagonals(qdouble[] vs) {
            qdouble[,] v = new qdouble[vs.Length, vs.Length];

            for (int i = 0; i < vs.Length; i++) {
                v[i, i] = vs[i];
            }

            return new MatrixHP(v, cloning: false);
        }

        public static VectorHP Flatten(MatrixHP matrix) {
            qdouble[] v = new qdouble[matrix.Rows * matrix.Columns];

            for (int i = 0, idx = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++, idx++) {
                    v[idx] = matrix.e[i, j];
                }
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>Creates a zero matrix.</summary>
        /// <param name="rows">The number of rows.</param>
        /// <param name="columns">The number of columns.</param>
        public static MatrixHP Zero(int rows, int columns) {
            return new MatrixHP(rows, columns);
        }

        /// <summary>Creates a zero matrix.</summary>
        /// <param name="size">The size of the square matrix.</param>
        public static MatrixHP Zero(int size) {
            return new MatrixHP(size, size);
        }

        /// <summary>Creates a matrix filled with the specified value.</summary>
        public static MatrixHP Fill(int rows, int columns, qdouble value) {
            qdouble[,] v = new qdouble[rows, columns];

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    v[i, j] = value;
                }
            }

            return new MatrixHP(v, cloning: false);
        }

        /// <summary>Creates a matrix filled with the specified value.</summary>
        public static MatrixHP Fill(int size, qdouble value) {
            return Fill(size, size, value);
        }

        /// <summary>Creates an identity matrix.</summary>
        /// <param name="size">The size of the square matrix.</param>
        public static MatrixHP Identity(int size) {
            MatrixHP ret = new(size, size);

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
        public static MatrixHP Invalid(int rows, int columns) {
            return Fill(rows, columns, value: qdouble.NaN);
        }

        /// <summary>Creates a matrix filled with NaN.</summary>
        /// <param name="size">The size of the square matrix.</param>
        public static MatrixHP Invalid(int size) {
            return Fill(size, value: qdouble.NaN);
        }

        /// <summary>Determines whether the matrix is square.</summary>
        public static bool IsSquare(MatrixHP matrix) {
            return matrix.Rows == matrix.Columns;
        }

        /// <summary>Determines whether the matrix is diagonal.</summary>
        public static bool IsDiagonal(MatrixHP matrix) {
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
        public static bool IsZero(MatrixHP matrix) {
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
        public static bool IsIdentity(MatrixHP matrix) {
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
        public static bool IsSymmetric(MatrixHP matrix) {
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
        public static bool IsFinite(MatrixHP matrix) {
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (!qdouble.IsFinite(matrix.e[i, j])) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether the matrix contains an infinite element.</summary>
        public static bool IsInfinity(MatrixHP matrix) {
            if (!IsValid(matrix)) {
                return false;
            }

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (qdouble.IsInfinity(matrix.e[i, j])) {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>Determines whether the matrix is nonempty and contains no NaN elements.</summary>
        public static bool IsValid(MatrixHP matrix) {
            if (matrix.Rows < 1 || matrix.Columns < 1) {
                return false;
            }

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (qdouble.IsNaN(matrix.e[i, j])) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether the matrix is invertible.</summary>
        public static bool IsRegular(MatrixHP matrix) {
            return IsFinite(Invert(matrix));
        }

        /// <summary>Determines whether the specified object is equal to this instance.</summary>
        public override bool Equals(object obj) {
            return (obj is not null) && obj is MatrixHP matrix && matrix == this;
        }

        /// <summary>Returns a hash code.</summary>
        public override int GetHashCode() {
            return e[0, 0].GetHashCode();
        }

        /// <summary>Creates a clone.</summary>
        public object Clone() {
            return new MatrixHP(e);
        }

        /// <summary>Creates a deep copy.</summary>
        public MatrixHP Copy() {
            return new MatrixHP(e);
        }

        public IEnumerator<(int row_index, int column_index, qdouble val)> GetEnumerator() {
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    yield return (i, j, e[i, j]);
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
