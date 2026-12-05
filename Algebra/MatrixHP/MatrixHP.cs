using DoubleDouble;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace Algebra {
    /// <summary>行列クラス</summary>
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

        /// <summary>コンストラクタ</summary>
        /// <param name="m">行列要素配列</param>
        protected MatrixHP(qdouble[,] m, bool cloning) {
            this.e = cloning ? (qdouble[,])m.Clone() : m;
        }

        /// <summary>コンストラクタ </summary>
        /// <param name="rows">行数</param>
        /// <param name="columns">列数</param>
        protected MatrixHP(int rows, int columns) {
            if (rows <= 0 || columns <= 0) {
                throw new ArgumentOutOfRangeException($"{nameof(rows)},{nameof(columns)}");
            }

            this.e = new qdouble[rows, columns];
        }

        /// <summary>コンストラクタ</summary>
        /// <param name="m">行列要素配列</param>
        public MatrixHP(double[,] m) : this(m.GetLength(0), m.GetLength(1)) {
            ArgumentNullException.ThrowIfNull(m, nameof(m));

            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    e[i, j] = m[i, j];
                }
            }
        }

        /// <summary>コンストラクタ</summary>
        /// <param name="m">行列要素配列</param>
        public MatrixHP(qdouble[,] m) : this(m, cloning: true) { }

        /// <summary>行数</summary>
        public int Rows => e.GetLength(0);

        /// <summary>列数</summary>
        public int Columns => e.GetLength(1);

        /// <summary>形状</summary>
        public (int rows, int columns) Shape => (e.GetLength(0), e.GetLength(1));

        /// <summary>サイズ(正方行列のときのみ有効)</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int Size {
            get {
                if (!IsSquare(this)) {
                    throw new ArithmeticException("not square matrix");
                }

                return Rows;
            }
        }

        /// <summary>キャスト</summary>
        public static implicit operator qdouble[,](MatrixHP matrix) {
            return (qdouble[,])matrix.e.Clone();
        }

        /// <summary>キャスト</summary>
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

        /// <summary>キャスト</summary>
        public static implicit operator MatrixHP(qdouble[,] arr) {
            return new MatrixHP(arr);
        }

        /// <summary>キャスト</summary>
        public static implicit operator MatrixHP(double[,] arr) {
            return new MatrixHP(arr);
        }

        /// <summary>転置</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public MatrixHP T => Transpose(this);

        /// <summary>転置</summary>
        public static MatrixHP Transpose(MatrixHP m) {
            MatrixHP ret = new(m.Columns, m.Rows);

            for (int i = 0; i < m.Rows; i++) {
                for (int j = 0; j < m.Columns; j++) {
                    ret.e[j, i] = m.e[i, j];
                }
            }

            return ret;
        }

        /// <summary>逆行列</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public MatrixHP Inverse => Invert(this);

        /// <summary>逆行列</summary>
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
            else if (m.Rows < m.Columns) {
                MatrixHP mt = m.T, mr = m * mt;
                return mt * InversePositiveSymmetric(mr, enable_check_symmetric: false);
            }
            else {
                MatrixHP mt = m.T, mr = mt * m;
                return InversePositiveSymmetric(mr, enable_check_symmetric: false) * mt;
            }
        }

        /// <summary>ノルム</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Norm =>
            IsFinite(this) ? (IsZero(this) ? 0d : qdouble.Ldexp(qdouble.Sqrt(ScaleB(this, -MaxExponent).SquareNorm), MaxExponent))
            : !IsValid(this) ? qdouble.NaN : qdouble.PositiveInfinity;

        /// <summary>ノルム2乗</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble SquareNorm {
            get {
                qdouble sum_sq = 0d;

                for (int i = 0; i < Rows; i++) {
                    for (int j = 0; j < Columns; j++) {
                        sum_sq += e[i, j] * e[i, j];
                    }
                }

                return sum_sq;
            }
        }

        /// <summary>合計</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Sum {
            get {
                qdouble sum = 0d;

                for (int i = 0; i < Rows; i++) {
                    for (int j = 0; j < Columns; j++) {
                        sum += e[i, j];
                    }
                }

                return sum;
            }
        }

        /// <summary>平均</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Mean => Sum / checked(Rows * Columns);

        /// <summary>最大指数</summary>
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

        /// <summary>2べき乗スケーリング</summary>
        public static MatrixHP ScaleB(MatrixHP matrix, int n) {
            MatrixHP ret = matrix.Copy();

            for (int i = 0; i < ret.Rows; i++) {
                for (int j = 0; j < ret.Columns; j++) {
                    ret.e[i, j] = qdouble.Ldexp(ret.e[i, j], n);
                }
            }

            return ret;
        }

        /// <summary>行ベクトル</summary>
        /// <param name="row_index">行</param>
        public VectorHP Horizontal(int row_index) {
            VectorHP ret = VectorHP.Zero(Columns);

            for (int i = 0; i < Columns; i++) {
                ret.v[i] = e[row_index, i];
            }

            return ret;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public VectorHP[] Horizontals => [.. (new VectorHP[Rows]).Select((_, idx) => Horizontal(idx))];

        /// <summary>列ベクトル</summary>
        /// <param name="column_index">列</param>
        public VectorHP Vertical(int column_index) {
            VectorHP ret = VectorHP.Zero(Rows);

            for (int i = 0; i < Rows; i++) {
                ret.v[i] = e[i, column_index];
            }

            return ret;
        }

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public VectorHP[] Verticals => [.. (new VectorHP[Columns]).Select((_, idx) => Vertical(idx))];

        /// <summary>対角成分</summary>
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

        /// <summary>ゼロ行列</summary>
        /// <param name="rows">行数</param>
        /// <param name="columns">列数</param>
        public static MatrixHP Zero(int rows, int columns) {
            return new MatrixHP(rows, columns);
        }

        /// <summary>ゼロ行列</summary>
        /// <param name="size"行列サイズ</param>
        public static MatrixHP Zero(int size) {
            return new MatrixHP(size, size);
        }

        /// <summary>定数行列</summary>
        public static MatrixHP Fill(int rows, int columns, qdouble value) {
            qdouble[,] v = new qdouble[rows, columns];

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    v[i, j] = value;
                }
            }

            return new MatrixHP(v, cloning: false);
        }

        /// <summary>定数行列</summary>
        public static MatrixHP Fill(int size, qdouble value) {
            return Fill(size, size, value);
        }

        /// <summary>単位行列</summary>
        /// <param name="size">行列サイズ</param>
        public static MatrixHP Identity(int size) {
            MatrixHP ret = new(size, size);

            for (int i = 0; i < size; i++) {
                for (int j = 0; j < size; j++) {
                    ret.e[i, j] = (i == j) ? 1 : 0;
                }
            }

            return ret;
        }

        /// <summary>不正な行列</summary>
        /// <param name="rows">行数</param>
        /// <param name="columns">列数</param>
        public static MatrixHP Invalid(int rows, int columns) {
            return Fill(rows, columns, value: qdouble.NaN);
        }

        /// <summary>不正な行列</summary>
        /// <param name="size">行列サイズ</param>
        public static MatrixHP Invalid(int size) {
            return Fill(size, value: qdouble.NaN);
        }

        /// <summary>正方行列か判定</summary>
        public static bool IsSquare(MatrixHP matrix) {
            return matrix.Rows == matrix.Columns;
        }

        /// <summary>対角行列か判定</summary>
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

        /// <summary>ゼロ行列か判定</summary>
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

        /// <summary>単位行列か判定</summary>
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

        /// <summary>対称行列か判定</summary>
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

        /// <summary>有限行列か判定</summary>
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

        /// <summary>無限要素を含む行列か判定</summary>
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

        /// <summary>有効な行列か判定</summary>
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

        /// <summary>正則行列か判定</summary>
        public static bool IsRegular(MatrixHP matrix) {
            return IsFinite(Invert(matrix));
        }

        /// <summary>等しいか判定</summary>
        public override bool Equals(object obj) {
            return (obj is not null) && obj is MatrixHP matrix && matrix == this;
        }

        /// <summary>ハッシュ値</summary>
        public override int GetHashCode() {
            return e[0, 0].GetHashCode();
        }

        /// <summary>クローン</summary>
        public object Clone() {
            return new MatrixHP(e);
        }

        /// <summary>ディープコピー</summary>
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
