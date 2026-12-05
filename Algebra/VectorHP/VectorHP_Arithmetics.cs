using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
    public partial class VectorHP {
        /// <summary>Applies unary plus.</summary>
        public static VectorHP operator +(VectorHP vector) {
            return (VectorHP)vector.Clone();
        }

        /// <summary>Negates each element.</summary>
        public static VectorHP operator -(VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = -v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Adds two vectors.</summary>
        public static VectorHP operator +(VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            qdouble[] ret = new qdouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] + v2[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Subtracts one vector from another.</summary>
        public static VectorHP operator -(VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            qdouble[] ret = new qdouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] - v2[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Multiplies two vectors element by element.</summary>
        public static VectorHP operator *(VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            qdouble[] ret = new qdouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] * v2[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Divides two vectors element by element.</summary>
        public static VectorHP operator /(VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            qdouble[] ret = new qdouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] / v2[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each vector element.</summary>
        public static VectorHP operator +(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r + v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each vector element.</summary>
        public static VectorHP operator +(VectorHP vector, qdouble r) {
            return r + vector;
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r - v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(VectorHP vector, qdouble r) {
            return (-r) + vector;
        }

        /// <summary>Multiplies each vector element by a scalar.</summary>
        public static VectorHP operator *(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r * v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Multiplies each vector element by a scalar.</summary>
        public static VectorHP operator *(VectorHP vector, qdouble r) {
            return r * vector;
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r / v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(VectorHP vector, qdouble r) {
            qdouble[] ret = new qdouble[vector.Dim];
            for (int i = 0; i < vector.Dim; i++) {
                ret[i] = vector.v[i] / r;
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(ddouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r + v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(VectorHP vector, ddouble r) => r + vector;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(ddouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r - v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(VectorHP vector, ddouble r) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v[i] - r;
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(ddouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r * v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(VectorHP vector, ddouble r) => r * vector;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(ddouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r / v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(VectorHP vector, ddouble r) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v[i] / r;
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(double r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r + v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(VectorHP vector, double r) => r + vector;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(double r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r - v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(VectorHP vector, double r) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v[i] - r;
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(double r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r * v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(VectorHP vector, double r) => r * vector;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(double r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r / v[i];
            }
            return new VectorHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(VectorHP vector, double r) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v[i] / r;
            }
            return new VectorHP(ret, cloning: false);
        }

        // Route 64-bit integers through an exact conversion, including values beyond the precision of double.
        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(long r, VectorHP vector) => (ddouble)r + vector;

        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(VectorHP vector, long r) => vector + (ddouble)r;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(long r, VectorHP vector) => (ddouble)r - vector;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(VectorHP vector, long r) => vector - (ddouble)r;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(long r, VectorHP vector) => (ddouble)r * vector;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(VectorHP vector, long r) => vector * (ddouble)r;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(long r, VectorHP vector) => (ddouble)r / vector;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(VectorHP vector, long r) => vector / (ddouble)r;

        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(ulong r, VectorHP vector) => (ddouble)r + vector;

        /// <summary>Adds a scalar to each element.</summary>
        public static VectorHP operator +(VectorHP vector, ulong r) => vector + (ddouble)r;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(ulong r, VectorHP vector) => (ddouble)r - vector;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static VectorHP operator -(VectorHP vector, ulong r) => vector - (ddouble)r;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(ulong r, VectorHP vector) => (ddouble)r * vector;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static VectorHP operator *(VectorHP vector, ulong r) => vector * (ddouble)r;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(ulong r, VectorHP vector) => (ddouble)r / vector;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static VectorHP operator /(VectorHP vector, ulong r) => vector / (ddouble)r;

        /// <summary>Computes the dot product.</summary>
        public static qdouble Dot(VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            qdouble sum = 0d;

            for (int i = 0, dim = vector1.Dim; i < dim; i++) {
                sum += vector1.v[i] * vector2.v[i];
            }

            return sum;
        }

        /// <summary>Computes the cross product.</summary>
        public static VectorHP Cross(VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != 3 || vector2.Dim != 3) {
                throw new ArgumentException("invalid size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            qdouble x1 = vector1.X, x2 = vector2.X, y1 = vector1.Y, y2 = vector2.Y, z1 = vector1.Z, z2 = vector2.Z;

            qdouble[] v = [
                y1 * z2 - z1 * y2,
                z1 * x2 - x1 * z2,
                x1 * y2 - y1 * x2,
            ];

            return new VectorHP(v, cloning: false);
        }

        /// <summary>Evaluates a polynomial.</summary>
        public static qdouble Polynomial(qdouble x, VectorHP coef) {
            if (coef.Dim < 1) {
                return 0d;
            }

            qdouble y = coef[^1];

            for (int i = coef.Dim - 2; i >= 0; i--) {
                y = coef[i] + x * y;
            }

            return y;
        }

        /// <summary>Evaluates a polynomial.</summary>
        public static VectorHP Polynomial(VectorHP x, VectorHP coef) {
            if (coef.Dim < 1) {
                return Zero(x.Dim);
            }

            VectorHP y = Fill(x.Dim, coef[^1]);

            for (int i = coef.Dim - 2; i >= 0; i--) {
                qdouble c = coef[i];

                for (int j = 0, n = x.Dim; j < n; j++) {
                    y[j] = c + x[j] * y[j];
                }
            }

            return y;
        }

        /// <summary>Determines whether two vectors are equal.</summary>
        public static bool operator ==(VectorHP vector1, VectorHP vector2) {
            if (ReferenceEquals(vector1, vector2)) {
                return true;
            }
            if (vector1 is null || vector2 is null) {
                return false;
            }

            return vector1.v.SequenceEqual(vector2.v);
        }

        /// <summary>Determines whether two vectors are unequal.</summary>
        public static bool operator !=(VectorHP vector1, VectorHP vector2) {
            return !(vector1 == vector2);
        }
    }
}
