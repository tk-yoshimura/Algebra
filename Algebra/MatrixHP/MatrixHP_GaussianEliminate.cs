using DoubleDouble;
using System;
using System.Diagnostics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        private static MatrixHP Invert2x2(MatrixHP m) {
            Debug.Assert(m.Shape == (2, 2));

            int exponent = m.MaxExponent;
            m = ScaleB(m, -exponent);

            return new MatrixHP(
                new qdouble[,] {
                    { m.e[1, 1], -m.e[0, 1] },
                    { -m.e[1, 0], m.e[0, 0] }
                }, cloning: false
            ) / qdouble.Ldexp(Det2x2(m), exponent);
        }

        private static MatrixHP Invert3x3(MatrixHP m) {
            Debug.Assert(m.Shape == (3, 3));

            int exponent = m.MaxExponent;
            m = ScaleB(m, -exponent);

            return new MatrixHP(
                new qdouble[,] {
                    { m.e[1, 1] * m.e[2, 2] - m.e[1, 2] * m.e[2, 1],
                      m.e[0, 2] * m.e[2, 1] - m.e[0, 1] * m.e[2, 2],
                      m.e[0, 1] * m.e[1, 2] - m.e[0, 2] * m.e[1, 1] },
                    { m.e[1, 2] * m.e[2, 0] - m.e[1, 0] * m.e[2, 2],
                      m.e[0, 0] * m.e[2, 2] - m.e[0, 2] * m.e[2, 0],
                      m.e[0, 2] * m.e[1, 0] - m.e[0, 0] * m.e[1, 2] },
                    { m.e[1, 0] * m.e[2, 1] - m.e[1, 1] * m.e[2, 0],
                      m.e[0, 1] * m.e[2, 0] - m.e[0, 0] * m.e[2, 1],
                      m.e[0, 0] * m.e[1, 1] - m.e[0, 1] * m.e[1, 0] }
                }, cloning: false
            ) / qdouble.Ldexp(Det3x3(m), exponent);
        }

        /// <summary>Inverts the matrix using Gaussian elimination.</summary>
        private static MatrixHP GaussianEliminate(MatrixHP m) {
            if (!IsSquare(m)) {
                throw new ArgumentException("not square MatrixHP", nameof(m));
            }

            int n = m.Size;

            if (!IsFinite(m)) {
                return Invalid(n, n);
            }

            int exponent = m.MaxExponent;
            MatrixHP v = Identity(n), u = ScaleB(m, -exponent);

            for (int i = 0; i < n; i++) {
                qdouble pivot = qdouble.Abs(u.e[i, i]);
                int p = i;

                // Select the pivot.
                for (int j = i + 1; j < n; j++) {
                    if (qdouble.Abs(u.e[j, i]) > pivot) {
                        pivot = qdouble.Abs(u.e[j, i]);
                        p = j;
                    }
                }

                // Treat M as singular if the pivot is at or below the threshold.
                if (qdouble.ILogB(pivot) <= -200) {
                    return Invalid(v.Rows, v.Columns);
                }

                // Swap rows.
                if (p != i) {
                    for (int j = 0; j < n; j++) {
                        (u.e[p, j], u.e[i, j]) = (u.e[i, j], u.e[p, j]);
                    }

                    for (int j = 0; j < n; j++) {
                        (v.e[p, j], v.e[i, j]) = (v.e[i, j], v.e[p, j]);
                    }
                }

                // Forward elimination
                qdouble inv_mii = 1d / u.e[i, i];
                u.e[i, i] = 1d;
                for (int j = i + 1; j < n; j++) {
                    u.e[i, j] *= inv_mii;
                }
                for (int j = 0; j < n; j++) {
                    v.e[i, j] *= inv_mii;
                }

                for (int j = i + 1; j < n; j++) {
                    qdouble mul = u.e[j, i];
                    u.e[j, i] = 0d;
                    for (int k = i + 1; k < n; k++) {
                        u.e[j, k] -= u.e[i, k] * mul;
                    }
                    for (int k = 0; k < n; k++) {
                        v.e[j, k] -= v.e[i, k] * mul;
                    }
                }
            }

            // Backward substitution
            for (int i = n - 1; i >= 0; i--) {
                for (int j = i - 1; j >= 0; j--) {
                    qdouble mul = u.e[j, i];
                    for (int k = i; k < n; k++) {
                        u.e[j, k] = 0d;
                    }
                    for (int k = 0; k < n; k++) {
                        v.e[j, k] -= v.e[i, k] * mul;
                    }
                }
            }

            v = ScaleB(v, -exponent);

            return v;
        }

        /// <summary>Solves a system of linear equations.</summary>
        public static VectorHP Solve(MatrixHP m, VectorHP v) {
            if (!IsSquare(m) || m.Size != v.Dim) {
                throw new ArgumentException("invalid size", $"{nameof(m)}, {nameof(v)}");
            }

            int n = m.Size;

            if (!IsFinite(m)) {
                return VectorHP.Invalid(n);
            }

            int exponent = m.MaxExponent;
            MatrixHP u = ScaleB(m, -exponent);
            v = v.Copy();

            for (int i = 0; i < n; i++) {
                qdouble pivot = qdouble.Abs(u.e[i, i]);
                int p = i;

                // Select the pivot.
                for (int j = i + 1; j < n; j++) {
                    if (qdouble.Abs(u.e[j, i]) > pivot) {
                        pivot = qdouble.Abs(u.e[j, i]);
                        p = j;
                    }
                }

                // Treat the system as having no unique solution if the pivot is at or below the threshold.
                if (qdouble.ILogB(pivot) <= -200) {
                    return VectorHP.Invalid(v.Dim);
                }

                // Swap rows.
                if (p != i) {
                    for (int j = 0; j < n; j++) {
                        (u.e[p, j], u.e[i, j]) = (u.e[i, j], u.e[p, j]);
                    }

                    (v[p], v[i]) = (v[i], v[p]);
                }

                // Forward elimination
                qdouble inv_mii = 1d / u.e[i, i];
                u.e[i, i] = 1d;
                for (int j = i + 1; j < n; j++) {
                    u.e[i, j] *= inv_mii;
                }
                v[i] *= inv_mii;

                for (int j = i + 1; j < n; j++) {
                    qdouble mul = u.e[j, i];
                    u.e[j, i] = 0d;
                    for (int k = i + 1; k < n; k++) {
                        u.e[j, k] -= u.e[i, k] * mul;
                    }
                    v[j] -= v[i] * mul;
                }
            }

            // Backward substitution
            for (int i = n - 1; i >= 0; i--) {
                for (int j = i - 1; j >= 0; j--) {
                    qdouble mul = u.e[j, i];
                    for (int k = i; k < n; k++) {
                        u.e[j, k] = 0d;
                    }
                    v[j] -= v[i] * mul;
                }
            }

            v = VectorHP.ScaleB(v, -exponent);

            return v;
        }
    }
}
