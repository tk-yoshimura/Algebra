using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
    public partial class Vector {
        /// <summary>Applies unary plus.</summary>
        public static Vector operator +(Vector vector) {
            return (Vector)vector.Clone();
        }

        /// <summary>Negates each element.</summary>
        public static Vector operator -(Vector vector) {
            ddouble[] ret = new ddouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = -v[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Adds two vectors.</summary>
        public static Vector operator +(Vector vector1, Vector vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            ddouble[] ret = new ddouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] + v2[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Subtracts one vector from another.</summary>
        public static Vector operator -(Vector vector1, Vector vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            ddouble[] ret = new ddouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] - v2[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Multiplies two vectors element by element.</summary>
        public static Vector operator *(Vector vector1, Vector vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            ddouble[] ret = new ddouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] * v2[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Divides two vectors element by element.</summary>
        public static Vector operator /(Vector vector1, Vector vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            ddouble[] ret = new ddouble[vector1.Dim], v1 = vector1.v, v2 = vector2.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = v1[i] / v2[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each vector element.</summary>
        public static Vector operator +(ddouble r, Vector vector) {
            ddouble[] ret = new ddouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r + v[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each vector element.</summary>
        public static Vector operator +(Vector vector, ddouble r) {
            return r + vector;
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static Vector operator -(ddouble r, Vector vector) {
            ddouble[] ret = new ddouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r - v[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static Vector operator -(Vector vector, ddouble r) {
            return (-r) + vector;
        }

        /// <summary>Multiplies each vector element by a scalar.</summary>
        public static Vector operator *(ddouble r, Vector vector) {
            ddouble[] ret = new ddouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r * v[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Multiplies each vector element by a scalar.</summary>
        public static Vector operator *(Vector vector, ddouble r) {
            return r * vector;
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static Vector operator /(ddouble r, Vector vector) {
            ddouble[] ret = new ddouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r / v[i];
            }

            return new Vector(ret, cloning: false);
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static Vector operator /(Vector vector, ddouble r) {
            return (1d / r) * vector;
        }

        /// <summary>Computes the dot product.</summary>
        public static ddouble Dot(Vector vector1, Vector vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            ddouble sum = 0d;

            for (int i = 0, dim = vector1.Dim; i < dim; i++) {
                sum += vector1.v[i] * vector2.v[i];
            }

            return sum;
        }

        /// <summary>Computes the cross product.</summary>
        public static Vector Cross(Vector vector1, Vector vector2) {
            if (vector1.Dim != 3 || vector1.Dim != 3) {
                throw new ArgumentException("invalid size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            ddouble x1 = vector1.X, x2 = vector2.X, y1 = vector1.Y, y2 = vector2.Y, z1 = vector1.Z, z2 = vector2.Z;

            ddouble[] v = [
                y1 * z2 - z1 * y2,
                z1 * x2 - x1 * z2,
                x1 * y2 - y1 * x2,
            ];

            return new Vector(v, cloning: false);
        }

        /// <summary>Evaluates a polynomial.</summary>
        public static ddouble Polynomial(ddouble x, Vector coef) {
            if (coef.Dim < 1) {
                return 0d;
            }

            ddouble y = coef[^1];

            for (int i = coef.Dim - 2; i >= 0; i--) {
                y = coef[i] + x * y;
            }

            return y;
        }

        /// <summary>Evaluates a polynomial.</summary>
        public static Vector Polynomial(Vector x, Vector coef) {
            if (coef.Dim < 1) {
                return Zero(x.Dim);
            }

            Vector y = Fill(x.Dim, coef[^1]);

            for (int i = coef.Dim - 2; i >= 0; i--) {
                ddouble c = coef[i];

                for (int j = 0, n = x.Dim; j < n; j++) {
                    y[j] = c + x[j] * y[j];
                }
            }

            return y;
        }

        /// <summary>Determines whether two vectors are equal.</summary>
        public static bool operator ==(Vector vector1, Vector vector2) {
            if (ReferenceEquals(vector1, vector2)) {
                return true;
            }
            if (vector1 is null || vector2 is null) {
                return false;
            }

            return vector1.v.SequenceEqual(vector2.v);
        }

        /// <summary>Determines whether two vectors are unequal.</summary>
        public static bool operator !=(Vector vector1, Vector vector2) {
            return !(vector1 == vector2);
        }
    }
}
