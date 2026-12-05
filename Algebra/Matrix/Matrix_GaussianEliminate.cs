using DoubleDouble;
using System;
using System.Diagnostics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        private static Matrix Invert2x2(Matrix m) {
            Debug.Assert(m.Shape == (2, 2));

            int exponent = m.MaxExponent;
            m = ScaleB(m, -exponent);

            return new Matrix(
                new ddouble[,] {
                    { m.e[1, 1], -m.e[0, 1] },
                    { -m.e[1, 0], m.e[0, 0] }
                }, cloning: false
            ) / ddouble.Ldexp(Det2x2(m), exponent);
        }

        private static Matrix Invert3x3(Matrix m) {
            Debug.Assert(m.Shape == (3, 3));

            int exponent = m.MaxExponent;
            m = ScaleB(m, -exponent);

            return new Matrix(
                new ddouble[,] {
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
            ) / ddouble.Ldexp(Det3x3(m), exponent);
        }

        /// <summary>Inverts the matrix using Gaussian elimination.</summary>
        private static Matrix GaussianEliminate(Matrix m) {
            if (!IsSquare(m)) {
                throw new ArgumentException("not square matrix", nameof(m));
            }

            int n = m.Size;

            if (!IsFinite(m)) {
                return Invalid(n, n);
            }

            int exponent = m.MaxExponent;
            Matrix v = Identity(n), u = ScaleB(m, -exponent);

            for (int i = 0; i < n; i++) {
                ddouble pivot = ddouble.Abs(u.e[i, i]);
                int p = i;

                // Select the pivot.
                for (int j = i + 1; j < n; j++) {
                    if (ddouble.Abs(u.e[j, i]) > pivot) {
                        pivot = ddouble.Abs(u.e[j, i]);
                        p = j;
                    }
                }

                // Treat M as singular if the pivot is at or below the threshold.
                if (ddouble.ILogB(pivot) <= -100) {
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
                ddouble inv_mii = 1d / u.e[i, i];
                u.e[i, i] = 1d;
                for (int j = i + 1; j < n; j++) {
                    u.e[i, j] *= inv_mii;
                }
                for (int j = 0; j < n; j++) {
                    v.e[i, j] *= inv_mii;
                }

                for (int j = i + 1; j < n; j++) {
                    ddouble mul = u.e[j, i];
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
                    ddouble mul = u.e[j, i];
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
        public static Vector Solve(Matrix m, Vector v) {
            if (!IsSquare(m) || m.Size != v.Dim) {
                throw new ArgumentException("invalid size", $"{nameof(m)}, {nameof(v)}");
            }

            int n = m.Size;

            if (!IsFinite(m)) {
                return Vector.Invalid(n);
            }

            int exponent = m.MaxExponent;
            Matrix u = ScaleB(m, -exponent);
            v = v.Copy();

            for (int i = 0; i < n; i++) {
                ddouble pivot = ddouble.Abs(u.e[i, i]);
                int p = i;

                // Select the pivot.
                for (int j = i + 1; j < n; j++) {
                    if (ddouble.Abs(u.e[j, i]) > pivot) {
                        pivot = ddouble.Abs(u.e[j, i]);
                        p = j;
                    }
                }

                // Treat the system as having no unique solution if the pivot is at or below the threshold.
                if (ddouble.ILogB(pivot) <= -100) {
                    return Vector.Invalid(v.Dim);
                }

                // Swap rows.
                if (p != i) {
                    for (int j = 0; j < n; j++) {
                        (u.e[p, j], u.e[i, j]) = (u.e[i, j], u.e[p, j]);
                    }

                    (v[p], v[i]) = (v[i], v[p]);
                }

                // Forward elimination
                ddouble inv_mii = 1d / u.e[i, i];
                u.e[i, i] = 1d;
                for (int j = i + 1; j < n; j++) {
                    u.e[i, j] *= inv_mii;
                }
                v[i] *= inv_mii;

                for (int j = i + 1; j < n; j++) {
                    ddouble mul = u.e[j, i];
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
                    ddouble mul = u.e[j, i];
                    for (int k = i; k < n; k++) {
                        u.e[j, k] = 0d;
                    }
                    v[j] -= v[i] * mul;
                }
            }

            v = Vector.ScaleB(v, -exponent);

            return v;
        }
    }
}
