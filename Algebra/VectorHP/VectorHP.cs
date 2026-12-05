using DoubleDouble;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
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
            ArgumentNullException.ThrowIfNull(v);
            this.v = cloning ? (qdouble[])v.Clone() : v;

            for (int i = 0; i < this.v.Length; i++) {
                this.v[i] ??= qdouble.Zero;
            }
        }

        /// <summary>Initializes a new instance.</summary>
        protected VectorHP(int size) {
            this.v = new qdouble[size];
            Array.Fill(this.v, qdouble.Zero);
        }

        /// <summary>Initializes a new instance.</summary>
        public VectorHP(params qdouble[] v) : this(v, cloning: true) { }

        /// <summary>Copies the double-double elements into a high-precision vector.</summary>
        public VectorHP(params ddouble[] v) {
            ArgumentNullException.ThrowIfNull(v);
            this.v = Array.ConvertAll(v, static value => (qdouble)value);
        }

        /// <summary>Initializes a new instance.</summary>
        public VectorHP(params double[] v) : this(v.Length) {
            for (int i = 0; i < v.Length; i++) {
                this.v[i] = v[i];
            }
        }

        /// <summary>Initializes a new instance.</summary>
        public VectorHP(IEnumerable<qdouble> v) : this(v.ToArray(), cloning: false) { }

        /// <summary>Initializes a new instance.</summary>
        public VectorHP(IReadOnlyCollection<qdouble> v) : this(v.ToArray(), cloning: false) { }

        /// <summary>Copies the double-double elements into a high-precision vector.</summary>
        public VectorHP(IEnumerable<ddouble> v) {
            ArgumentNullException.ThrowIfNull(v);
            this.v = v.Select(static value => (qdouble)value).ToArray();
        }

        /// <summary>Initializes a new instance.</summary>
        public VectorHP(IEnumerable<double> v) : this(v.ToArray()) { }

        /// <summary>Initializes a new instance.</summary>
        public VectorHP(IReadOnlyCollection<double> v) : this(v.ToArray()) { }

        /// <summary>The X component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble X {
            get => v[0];
            set => this[0] = value;
        }

        /// <summary>The Y component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Y {
            get => v[1];
            set => this[1] = value;
        }

        /// <summary>The Z component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Z {
            get => v[2];
            set => this[2] = value;
        }

        /// <summary>The W component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble W {
            get => v[3];
            set => this[3] = value;
        }

        /// <summary>The dimension of the vector.</summary>
        public int Dim => v.Length;

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator qdouble[](VectorHP vector) {
            return (qdouble[])vector.v.Clone();
        }

        /// <summary>Copies the elements into an array, rounding them to double-double precision.</summary>
        public static explicit operator ddouble[](VectorHP vector) {
            ArgumentNullException.ThrowIfNull(vector);
            return Array.ConvertAll(vector.v, static value => (ddouble)value);
        }

        /// <summary>Converts between an array and this type.</summary>
        public static explicit operator double[](VectorHP vector) {
            qdouble[] v = vector.v;
            double[] ret = new double[v.Length];

            for (int i = 0; i < v.Length; i++) {
                ret[i] = (double)v[i];
            }

            return ret;
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator VectorHP(qdouble[] arr) {
            return new VectorHP(arr);
        }

        /// <summary>Creates a high-precision vector from a double-double array.</summary>
        public static implicit operator VectorHP(ddouble[] arr) {
            return new VectorHP(arr);
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator VectorHP(double[] arr) {
            return new VectorHP(arr);
        }

        /// <summary>Creates a high-precision copy of a double-double vector.</summary>
        public static implicit operator VectorHP(Vector vector) {
            ArgumentNullException.ThrowIfNull(vector);
            return new VectorHP(vector.v);
        }

        /// <summary>The row vector.</summary>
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

        /// <summary>The column vector.</summary>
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

        /// <summary>The vector scaled to unit length.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public VectorHP Normal {
            get {
                if (!IsFinite(this) || IsZero(this)) {
                    return this / Norm;
                }

                VectorHP scaled = ScaleB(this, -MaxExponent);
                return scaled / qdouble.Sqrt(scaled.SquareNorm);
            }
        }

        /// <summary>Computes the distance between two vectors.</summary>
        public static qdouble Distance(VectorHP vector1, VectorHP vector2) {
            return (vector1 - vector2).Norm;
        }

        /// <summary>Computes the squared distance between two vectors.</summary>
        public static qdouble SquareDistance(VectorHP vector1, VectorHP vector2) {
            return (vector1 - vector2).SquareNorm;
        }

        /// <summary>The norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Norm =>
            IsFinite(this)
            ? (IsZero(this) ? 0d : qdouble.Ldexp(qdouble.Sqrt(ScaleB(this, -MaxExponent).SquareNorm), MaxExponent))
            : !IsValid(this) ? qdouble.NaN : qdouble.PositiveInfinity;

        /// <summary>The squared norm.</summary>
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

        /// <summary>The sum of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Sum {
            get {
                qdouble sum = qdouble.Zero;
                foreach (qdouble value in v) {
                    sum += value;
                }
                return sum;
            }
        }

        /// <summary>The arithmetic mean of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Mean => Sum / Dim;

        /// <summary>The minimum element.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Min {
            get {
                qdouble min = qdouble.NaN;
                foreach (qdouble value in v) {
                    min = min <= value ? min : value;
                }
                return min;
            }
        }

        /// <summary>The maximum element.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Max {
            get {
                qdouble max = qdouble.NaN;
                foreach (qdouble value in v) {
                    max = max >= value ? max : value;
                }
                return max;
            }
        }

        /// <summary>The largest base-two exponent among finite elements.</summary>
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

        /// <summary>Scales each element by a power of two.</summary>
        public static VectorHP ScaleB(VectorHP vector, int n) {
            VectorHP ret = vector.Copy();

            for (int i = 0; i < ret.Dim; i++) {
                ret.v[i] = qdouble.Ldexp(ret.v[i], n);
            }

            return ret;
        }

        /// <summary>Creates a zero vector.</summary>
        public static VectorHP Zero(int size) {
            return new VectorHP(size);
        }

        /// <summary>Creates a vector filled with the specified value.</summary>
        public static VectorHP Fill(int size, qdouble value) {
            qdouble[] v = new qdouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = value;
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>Creates a vector of consecutive integers.</summary>
        public static VectorHP Arange(int size) {
            qdouble[] v = new qdouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = i;
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>Creates a vector of consecutive integers.</summary>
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

        /// <summary>Creates a vector filled with NaN.</summary>
        public static VectorHP Invalid(int size) {
            return Fill(size, value: qdouble.NaN);
        }

        /// <summary>Determines whether the vector is zero.</summary>
        public static bool IsZero(VectorHP vector) {
            for (int i = 0; i < vector.Dim; i++) {
                if (vector.v[i] != 0d) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Determines whether all vector elements are finite.</summary>
        public static bool IsFinite(VectorHP vector) {
            for (int i = 0; i < vector.Dim; i++) {
                if (!qdouble.IsFinite(vector.v[i])) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Determines whether the vector contains an infinite element.</summary>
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

        /// <summary>Determines whether the vector is nonempty and contains no NaN elements.</summary>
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

        /// <summary>Determines whether the specified object is equal to this instance.</summary>
        public override bool Equals(object obj) {
            return (obj is not null) && obj is VectorHP vector && vector == this;
        }

        /// <summary>Returns a hash code.</summary>
        public override int GetHashCode() {
            return Dim > 0 ? v[0].GetHashCode() : 0;
        }

        /// <summary>Creates a clone.</summary>
        public object Clone() {
            return new VectorHP(v);
        }

        /// <summary>Creates a copy.</summary>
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
