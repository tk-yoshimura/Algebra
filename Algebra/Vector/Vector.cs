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
    public partial class Vector :
        ICloneable, IFormattable,
        IEnumerable<(int index, ddouble val)>,
        IAdditionOperators<Vector, Vector, Vector>,
        ISubtractionOperators<Vector, Vector, Vector>,
        IMultiplyOperators<Vector, Vector, Vector>,
        IDivisionOperators<Vector, Vector, Vector>,
        IUnaryPlusOperators<Vector, Vector>,
        IUnaryNegationOperators<Vector, Vector> {

        internal readonly ddouble[] v;
        internal Vector(ddouble[] v, bool cloning) {
            this.v = cloning ? (ddouble[])v.Clone() : v;
        }

        /// <summary>Initializes a new instance.</summary>
        protected Vector(int size) {
            this.v = new ddouble[size];
        }

        /// <summary>Initializes a new instance.</summary>
        public Vector(params ddouble[] v) : this(v, cloning: true) { }

        /// <summary>Initializes a new instance.</summary>
        public Vector(params double[] v) : this(v.Length) {
            for (int i = 0; i < v.Length; i++) {
                this.v[i] = v[i];
            }
        }

        /// <summary>Initializes a new instance.</summary>
        public Vector(IEnumerable<ddouble> v) {
            this.v = [.. v];
        }

        /// <summary>Initializes a new instance.</summary>
        public Vector(IReadOnlyCollection<ddouble> v) {
            this.v = [.. v];
        }

        /// <summary>Initializes a new instance.</summary>
        public Vector(IEnumerable<double> v) : this(v.ToArray()) { }

        /// <summary>Initializes a new instance.</summary>
        public Vector(IReadOnlyCollection<double> v) : this(v.ToArray()) { }

        /// <summary>The X component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble X {
            get => v[0];
            set => v[0] = value;
        }

        /// <summary>The Y component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Y {
            get => v[1];
            set => v[1] = value;
        }

        /// <summary>The Z component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Z {
            get => v[2];
            set => v[2] = value;
        }

        /// <summary>The W component.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble W {
            get => v[3];
            set => v[3] = value;
        }

        /// <summary>The dimension of the vector.</summary>
        public int Dim => v.Length;

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator ddouble[](Vector vector) {
            return (ddouble[])vector.v.Clone();
        }

        /// <summary>Converts between an array and this type.</summary>
        public static explicit operator double[](Vector vector) {
            ddouble[] v = vector.v;
            double[] ret = new double[v.Length];

            for (int i = 0; i < v.Length; i++) {
                ret[i] = (double)v[i];
            }

            return ret;
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator Vector(ddouble[] arr) {
            return new Vector(arr);
        }

        /// <summary>Converts between an array and this type.</summary>
        public static implicit operator Vector(double[] arr) {
            return new Vector(arr);
        }

        /// <summary>Copies a high-precision vector with its elements rounded to double-double precision.</summary>
        public static explicit operator Vector(VectorHP vector) {
            ArgumentNullException.ThrowIfNull(vector);

            ddouble[] elements = new ddouble[vector.Dim];
            for (int i = 0; i < elements.Length; i++) {
                elements[i] = (ddouble)vector.v[i];
            }
            return new Vector(elements, cloning: false);
        }

        /// <summary>The row vector.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix Horizontal {
            get {
                Matrix ret = Matrix.Zero(1, Dim);

                for (int i = 0; i < Dim; i++) {
                    ret.e[0, i] = v[i];
                }

                return ret;
            }
        }

        /// <summary>The column vector.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Matrix Vertical {
            get {
                Matrix ret = Matrix.Zero(Dim, 1);

                for (int i = 0; i < Dim; i++) {
                    ret.e[i, 0] = v[i];
                }

                return ret;
            }
        }

        /// <summary>The vector scaled to unit length.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public Vector Normal => this / Norm;

        /// <summary>Computes the distance between two vectors.</summary>
        public static ddouble Distance(Vector vector1, Vector vector2) {
            return (vector1 - vector2).Norm;
        }

        /// <summary>Computes the squared distance between two vectors.</summary>
        public static ddouble SquareDistance(Vector vector1, Vector vector2) {
            return (vector1 - vector2).SquareNorm;
        }

        /// <summary>The norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Norm =>
            IsFinite(this)
            ? (IsZero(this) ? 0d : ddouble.Ldexp(ddouble.Sqrt(ScaleB(this, -MaxExponent).SquareNorm), MaxExponent))
            : !IsValid(this) ? ddouble.NaN : ddouble.PositiveInfinity;

        /// <summary>The squared norm.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble SquareNorm {
            get {
                ddouble sum_sq = 0d;

                foreach (var vi in v) {
                    sum_sq += vi * vi;
                }

                return sum_sq;
            }
        }

        /// <summary>The sum of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Sum => v.Sum();

        /// <summary>The arithmetic mean of the elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Mean => v.Average();

        /// <summary>The minimum element.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Min => v.Min();

        /// <summary>The maximum element.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Max => v.Max();

        /// <summary>The largest base-two exponent among finite elements.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public int MaxExponent {
            get {
                int max_exponent = int.MinValue + 1; // abs(int.minvalue) throw arithmetic exception

                for (int i = 0; i < Dim; i++) {
                    if (ddouble.IsFinite(v[i])) {
                        max_exponent = int.Max(ddouble.ILogB(v[i]), max_exponent);
                    }
                }

                return max_exponent;
            }
        }

        /// <summary>Scales each element by a power of two.</summary>
        public static Vector ScaleB(Vector vector, int n) {
            Vector ret = vector.Copy();

            for (int i = 0; i < ret.Dim; i++) {
                ret.v[i] = ddouble.Ldexp(ret.v[i], n);
            }

            return ret;
        }

        /// <summary>Creates a zero vector.</summary>
        public static Vector Zero(int size) {
            return new Vector(size);
        }

        /// <summary>Creates a vector filled with the specified value.</summary>
        public static Vector Fill(int size, ddouble value) {
            ddouble[] v = new ddouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = value;
            }

            return new Vector(v, cloning: false);
        }

        /// <summary>Creates a vector of consecutive integers.</summary>
        public static Vector Arange(int size) {
            ddouble[] v = new ddouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = i;
            }

            return new Vector(v, cloning: false);
        }

        /// <summary>Creates a vector of consecutive integers.</summary>
        public static Vector Arange(int start, int stop) {
            if (unchecked(stop - start) < 0) {
                throw new ArgumentException("invalid index", $"{nameof(start)}, {nameof(stop)}");
            }

            int size = stop - start;

            ddouble[] v = new ddouble[size];

            for (int i = 0; i < v.Length; i++) {
                v[i] = i + start;
            }

            return new Vector(v, cloning: false);
        }

        /// <summary>Creates a vector filled with NaN.</summary>
        public static Vector Invalid(int size) {
            return Fill(size, value: ddouble.NaN);
        }

        /// <summary>Determines whether the vector is zero.</summary>
        public static bool IsZero(Vector vector) {
            for (int i = 0; i < vector.Dim; i++) {
                if (vector.v[i] != 0d) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Determines whether all vector elements are finite.</summary>
        public static bool IsFinite(Vector vector) {
            for (int i = 0; i < vector.Dim; i++) {
                if (!ddouble.IsFinite(vector.v[i])) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Determines whether the vector contains an infinite element.</summary>
        public static bool IsInfinity(Vector vector) {
            if (!IsValid(vector)) {
                return false;
            }

            for (int i = 0; i < vector.Dim; i++) {
                if (ddouble.IsInfinity(vector.v[i])) {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Determines whether the vector is nonempty and contains no NaN elements.</summary>
        public static bool IsValid(Vector vector) {
            if (vector.Dim < 1) {
                return false;
            }

            for (int i = 0; i < vector.Dim; i++) {
                if (ddouble.IsNaN(vector.v[i])) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Determines whether the specified object is equal to this instance.</summary>
        public override bool Equals(object obj) {
            return (obj is not null) && obj is Vector vector && vector == this;
        }

        /// <summary>Returns a hash code.</summary>
        public override int GetHashCode() {
            return Dim > 0 ? v[0].GetHashCode() : 0;
        }

        /// <summary>Creates a clone.</summary>
        public object Clone() {
            return new Vector(v);
        }

        /// <summary>Creates a copy.</summary>
        public Vector Copy() {
            return new Vector(v);
        }

        public IEnumerator<(int index, ddouble val)> GetEnumerator() {
            for (int i = 0; i < Dim; i++) {
                yield return (i, v[i]);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
