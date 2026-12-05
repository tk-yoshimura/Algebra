using DoubleDouble;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace Algebra {
    ///<summary>ベクトルクラス</summary>
    [DebuggerDisplay("{ToString(),nq}")]
    public partial class VectorHP :
        ICloneable, IFormattable,
        IEnumerable<(int index, qdouble val)>,
        IAdditionOperators<VectorHP, VectorHP, VectorHP>,
        ISubtractionOperators<VectorHP, VectorHP, VectorHP>,
        IMultiplyOperators<VectorHP, VectorHP, VectorHP>,
        IDivisionOperators<VectorHP, VectorHP, VectorHP>,
        IUnaryPlusOperators<VectorHP, VectorHP>,
        IUnaryNegationOperators<VectorHP, VectorHP> {

        internal readonly qdouble[] v;
        internal VectorHP(qdouble[] v, bool cloning) {
            this.v = cloning ? (qdouble[])v.Clone() : v;
        }

        /// <summary>コンストラクタ</summary>
        protected VectorHP(int size) {
            this.v = new qdouble[size];
        }

        /// <summary>コンストラクタ</summary>
        public VectorHP(params qdouble[] v) : this(v, cloning: true) { }

        /// <summary>コンストラクタ</summary>
        public VectorHP(params double[] v) : this(v.Length) {
            for (int i = 0; i < v.Length; i++) {
                this.v[i] = v[i];
            }
        }

        /// <summary>コンストラクタ</summary>
        public VectorHP(IEnumerable<qdouble> v) {
            this.v = [.. v];
        }

        /// <summary>コンストラクタ</summary>
        public VectorHP(IReadOnlyCollection<qdouble> v) {
            this.v = [.. v];
        }

        /// <summary>コンストラクタ</summary>
        public VectorHP(IEnumerable<double> v) : this(v.ToArray()) { }

        /// <summary>コンストラクタ</summary>
        public VectorHP(IReadOnlyCollection<double> v) : this(v.ToArray()) { }

        /// <summary>X成分</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble X {
            get => v[0];
            set => v[0] = value;
        }

        /// <summary>Y成分</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Y {
            get => v[1];
            set => v[1] = value;
        }

        /// <summary>Z成分</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Z {
            get => v[2];
            set => v[2] = value;
        }

        /// <summary>W成分</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble W {
            get => v[3];
            set => v[3] = value;
        }

        /// <summary>次元数</summary>
        public int Dim => v.Length;

        /// <summary>キャスト</summary>
        public static implicit operator qdouble[](VectorHP vector) {
            return (qdouble[])vector.v.Clone();
        }

        /// <summary>キャスト</summary>
        public static explicit operator double[](VectorHP vector) {
            qdouble[] v = vector.v;
            double[] ret = new double[v.Length];

            for (int i = 0; i < v.Length; i++) {
                ret[i] = (double)v[i];
            }

            return ret;
        }

        /// <summary>キャスト</summary>
        public static implicit operator VectorHP(qdouble[] arr) {
            return new VectorHP(arr);
        }

        /// <summary>キャスト</summary>
        public static implicit operator VectorHP(double[] arr) {
            return new VectorHP(arr);
        }

        /// <summary>行ベクトル</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public MatrixHP Horizontal {
            get {
                MatrixHP ret = MatrixHP.Zero(1, Dim);

                for (int i = 0; i < Dim; i++) {
                    ret.e[0, i] = v[i];
                }

                return ret;
            }
        }

        /// <summary>列ベクトル</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public MatrixHP Vertical {
            get {
                MatrixHP ret = MatrixHP.Zero(Dim, 1);

                for (int i = 0; i < Dim; i++) {
                    ret.e[i, 0] = v[i];
                }

                return ret;
            }
        }

        /// <summary>正規化</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public VectorHP Normal => this / Norm;

        /// <summary>ベクトル間距離</summary>
        public static qdouble Distance(VectorHP vector1, VectorHP vector2) {
            return (vector1 - vector2).Norm;
        }

        /// <summary>ベクトル間距離2乗</summary>
        public static qdouble SquareDistance(VectorHP vector1, VectorHP vector2) {
            return (vector1 - vector2).SquareNorm;
        }

        /// <summary>ノルム</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Norm =>
            IsFinite(this)
            ? (IsZero(this) ? 0d : qdouble.Ldexp(qdouble.Sqrt(ScaleB(this, -MaxExponent).SquareNorm), MaxExponent))
            : !IsValid(this) ? qdouble.NaN : qdouble.PositiveInfinity;

        /// <summary>ノルム2乗</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble SquareNorm {
            get {
                qdouble sum_sq = 0d;

                foreach (var vi in v) {
                    sum_sq += vi * vi;
                }

                return sum_sq;
            }
        }

        /// <summary>合計</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Sum => v.Sum();

        /// <summary>平均</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Mean => v.Average();

        /// <summary>最小</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Min => v.Min();

        /// <summary>最大</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Max => v.Max();

        /// <summary>最大指数</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int MaxExponent {
            get {
                int max_exponent = int.MinValue + 1; // abs(int.minvalue) throw arithmetic exception

                for (int i = 0; i < Dim; i++) {
                    if (qdouble.IsFinite(v[i])) {
                        max_exponent = int.Max(qdouble.ILogB(v[i]), max_exponent);
                    }
                }

                return max_exponent;
            }
        }

        /// <summary>2べき乗スケーリング</summary>
        public static VectorHP ScaleB(VectorHP vector, int n) {
            VectorHP ret = vector.Copy();

            for (int i = 0; i < ret.Dim; i++) {
                ret.v[i] = qdouble.Ldexp(ret.v[i], n);
            }

            return ret;
        }

        /// <summary>ゼロベクトル</summary>
        public static VectorHP Zero(int size) {
            return new VectorHP(size);
        }

        /// <summary>定数ベクトル</summary>
        public static VectorHP Fill(int size, qdouble value) {
            qdouble[] v = new qdouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = value;
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>連番ベクトル</summary>
        public static VectorHP Arange(int size) {
            qdouble[] v = new qdouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = i;
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>連番ベクトル</summary>
        public static VectorHP Arange(int start, int stop) {
            if (unchecked(stop - start) < 0) {
                throw new ArgumentException("invalid index", $"{nameof(start)}, {nameof(stop)}");
            }

            int size = stop - start;

            qdouble[] v = new qdouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = i + start;
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>不正なベクトル</summary>
        public static VectorHP Invalid(int size) {
            return Fill(size, value: qdouble.NaN);
        }

        /// <summary>ゼロベクトルか判定</summary>
        public static bool IsZero(VectorHP vector) {
            for (int i = 0; i < vector.Dim; i++) {
                if (vector.v[i] != 0d) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>有限ベクトルか判定</summary>
        public static bool IsFinite(VectorHP vector) {
            for (int i = 0; i < vector.Dim; i++) {
                if (!qdouble.IsFinite(vector.v[i])) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>無限要素を含むベクトルか判定</summary>
        public static bool IsInfinity(VectorHP vector) {
            if (!IsValid(vector)) {
                return false;
            }

            for (int i = 0; i < vector.Dim; i++) {
                if (qdouble.IsInfinity(vector.v[i])) {
                    return true;
                }
            }

            return false;
        }

        /// <summary>有効なベクトルか判定</summary>
        public static bool IsValid(VectorHP vector) {
            if (vector.Dim < 1) {
                return false;
            }

            for (int i = 0; i < vector.Dim; i++) {
                if (qdouble.IsNaN(vector.v[i])) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>等しいか判定</summary>
        public override bool Equals(object obj) {
            return (obj is not null) && obj is VectorHP vector && vector == this;
        }

        /// <summary>ハッシュ値</summary>
        public override int GetHashCode() {
            return Dim > 0 ? v[0].GetHashCode() : 0;
        }

        /// <summary>クローン</summary>
        public object Clone() {
            return new VectorHP(v);
        }

        /// <summary>コピー</summary>
        public VectorHP Copy() {
            return new VectorHP(v);
        }

        public IEnumerator<(int index, qdouble val)> GetEnumerator() {
            for (int i = 0; i < Dim; i++) {
                yield return (i, v[i]);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
