using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>行列クラス</summary>
    public partial class MatrixHP {
        /// <summary>コレスキー分解</summary>
        public static MatrixHP Cholesky(MatrixHP m, bool enable_check_symmetric = true) {
            if (!IsSquare(m)) {
                throw new ArgumentException("not square matrix", nameof(m));
            }

            int n = m.Size;

            if ((enable_check_symmetric && !IsSymmetric(m)) || !IsFinite(m)) {
                return Invalid(n);
            }

            if (IsZero(m)) {
                return Zero(n);
            }

            int exponent = (m.MaxExponent / 2) * 2;

            MatrixHP u = ScaleB(m, -exponent);

            qdouble[,] v = new qdouble[n, n];

            for (int i = 0; i < n; i++) {
                for (int j = 0; j < i; j++) {
                    qdouble v_ij = u[i, j];
                    for (int k = 0; k < j; k++) {
                        v_ij -= v[i, k] * v[j, k];
                    }
                    v[i, j] = v_ij / v[j, j];
                }

                qdouble v_ii = u[i, i];
                for (int k = 0; k < i; k++) {
                    v_ii -= v[i, k] * v[i, k];
                }
                v[i, i] = qdouble.Sqrt(v_ii);
            }

            MatrixHP l = ScaleB(new MatrixHP(v, cloning: false), exponent / 2);

            return l;
        }

        /// <summary>正定値対称行列に対する逆行列</summary>
        public static MatrixHP InversePositiveSymmetric(MatrixHP m, bool enable_check_symmetric = true) {
            if (!IsSquare(m)) {
                throw new ArgumentException("not square matrix", nameof(m));
            }

            int n = m.Size;

            if (!IsFinite(m)) {
                return Invalid(n, n);
            }

            MatrixHP l = Cholesky(m, enable_check_symmetric);

            if (!IsFinite(l)) {
                return Invalid(n);
            }

            MatrixHP v = Identity(n);

            for (int i = 0; i < n; i++) {
                qdouble inv_mii = 1d / l.e[i, i];
                for (int j = 0; j < n; j++) {
                    v.e[i, j] *= inv_mii;
                }

                for (int j = i + 1; j < n; j++) {
                    qdouble mul = l.e[j, i];
                    for (int k = 0; k < n; k++) {
                        v.e[j, k] -= v.e[i, k] * mul;
                    }
                }
            }

            qdouble[,] ret = new qdouble[n, n];
            v = v.T;

            for (int i = 0; i < n; i++) {
                for (int j = 0; j <= i; j++) {
                    qdouble s = 0d;

                    for (int k = i; k < n; k++) {
                        s += v.e[i, k] * v.e[j, k];
                    }

                    ret[i, j] = ret[j, i] = s;
                }
            }

            MatrixHP w = new(ret, cloning: false);

            return w;
        }

        /// <summary>正定値対称行列に対する連立方程式の解</summary>
        public static VectorHP SolvePositiveSymmetric(MatrixHP m, VectorHP v, bool enable_check_symmetric = true) {
            if (!IsSquare(m) || m.Size != v.Dim) {
                throw new ArgumentException("invalid size", $"{nameof(m)}, {nameof(v)}");
            }

            int n = m.Size;

            if (!IsFinite(m)) {
                return VectorHP.Invalid(n);
            }

            MatrixHP l = Cholesky(m, enable_check_symmetric);

            if (!IsFinite(l)) {
                return VectorHP.Invalid(n);
            }

            v = v.Copy();

            // 前進消去
            for (int i = 0; i < n; i++) {
                qdouble inv_mii = 1d / l.e[i, i];
                v[i] *= inv_mii;

                for (int j = i + 1; j < n; j++) {
                    qdouble mul = l.e[j, i];
                    v[j] -= v[i] * mul;
                }
            }

            // 後退代入
            for (int i = n - 1; i >= 0; i--) {
                qdouble inv_mii = 1d / l.e[i, i];
                v[i] *= inv_mii;

                for (int j = i - 1; j >= 0; j--) {
                    qdouble mul = l.e[i, j];
                    v[j] -= v[i] * mul;
                }
            }

            return v;
        }
    }
}
