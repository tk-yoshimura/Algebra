using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    ///<summary>ベクトルクラス</summary>
    public partial class VectorHP {
        /// <summary>単項プラス</summary>
        public static VectorHP operator +(VectorHP vector) {
            return (VectorHP)vector.Clone();
        }

        /// <summary>単項マイナス</summary>
        public static VectorHP operator -(VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = -v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>ベクトル加算</summary>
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

        /// <summary>ベクトル減算</summary>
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

        /// <summary>ベクトル乗算</summary>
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

        /// <summary>ベクトル除算</summary>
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

        /// <summary>スカラー加算</summary>
        public static VectorHP operator +(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r + v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>スカラー加算</summary>
        public static VectorHP operator +(VectorHP vector, qdouble r) {
            return r + vector;
        }

        /// <summary>スカラー減算</summary>
        public static VectorHP operator -(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r - v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>スカラー減算</summary>
        public static VectorHP operator -(VectorHP vector, qdouble r) {
            return (-r) + vector;
        }

        /// <summary>スカラー倍</summary>
        public static VectorHP operator *(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r * v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>スカラー倍</summary>
        public static VectorHP operator *(VectorHP vector, qdouble r) {
            return r * vector;
        }

        /// <summary>スカラー除算</summary>
        public static VectorHP operator /(qdouble r, VectorHP vector) {
            qdouble[] ret = new qdouble[vector.Dim], v = vector.v;

            for (int i = 0; i < ret.Length; i++) {
                ret[i] = r / v[i];
            }

            return new VectorHP(ret, cloning: false);
        }

        /// <summary>スカラー除算</summary>
        public static VectorHP operator /(VectorHP vector, qdouble r) {
            return (1d / r) * vector;
        }

        /// <summary>内積</summary>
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

        /// <summary>クロス積</summary>
        public static VectorHP Cross(VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != 3 || vector1.Dim != 3) {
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

        /// <summary>多項式</summary>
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

        /// <summary>多項式</summary>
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

        /// <summary>ベクトルが等しいか</summary>
        public static bool operator ==(VectorHP vector1, VectorHP vector2) {
            if (ReferenceEquals(vector1, vector2)) {
                return true;
            }
            if (vector1 is null || vector2 is null) {
                return false;
            }

            return vector1.v.SequenceEqual(vector2.v);
        }

        /// <summary>ベクトルが異なるか判定</summary>
        public static bool operator !=(VectorHP vector1, VectorHP vector2) {
            return !(vector1 == vector2);
        }
    }
}
