using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        private static (int[] pivot, int pivot_det, MatrixHP l, MatrixHP u) LUKernel(MatrixHP m) {
            if (!IsSquare(m)) {
                throw new ArgumentException("not square matrix", nameof(m));
            }

            int n = m.Size;

            int[] ps = [.. (new int[n]).Select((_, idx) => idx)];
            int pivot_det = 1;

            if (!IsFinite(m)) {
                return (ps, 1, Invalid(n), Invalid(n));
            }
            if (IsZero(m)) {
                return (ps, 1, Invalid(n), Zero(n));
            }

            int exponent = m.MaxExponent;
            m = ScaleB(m, -exponent);

            MatrixHP l = Zero(n), u = Zero(n);

            // Compute the LU decomposition.
            for (int i = 0; i < n; i++) {
                qdouble pivot = qdouble.Abs(m.e[i, i]);
                int r = i;

                for (int j = i + 1; j < n; j++) {
                    if (qdouble.Abs(m.e[j, i]) > pivot) {
                        pivot = qdouble.Abs(m.e[j, i]);
                        r = j;
                    }
                }

                // Treat M as singular if the pivot is at or below the threshold.
                if (qdouble.ILogB(pivot) <= -200) {
                    return (ps, 0, Invalid(n), Zero(n));
                }

                if (r != i) {
                    for (int j = 0; j < n; j++) {
                        (m.e[r, j], m.e[i, j]) = (m.e[i, j], m.e[r, j]);
                    }

                    (ps[r], ps[i]) = (ps[i], ps[r]);

                    pivot_det = -pivot_det;
                }

                for (int j = i + 1; j < n; j++) {
                    qdouble mul = m.e[j, i] / m.e[i, i];
                    m.e[j, i] = mul;

                    for (int k = i + 1; k < n; k++) {
                        m.e[j, k] -= m.e[i, k] * mul;
                    }
                }
            }

            // Store the triangular factors.
            for (int i = 0; i < n; i++) {
                l.e[i, i] = 1d;

                int j = 0;
                for (; j < i; j++) {
                    l.e[i, j] = m.e[i, j];
                }
                for (; j < n; j++) {
                    u.e[i, j] = m.e[i, j];
                }
            }

            u = ScaleB(u, exponent);

            return (ps, pivot_det, l, u);
        }

        /// <summary>Computes the LU decomposition.</summary>
        public static (MatrixHP p, MatrixHP l, MatrixHP u) LU(MatrixHP m) {
            (int[] ps, int pivot_det, MatrixHP l, MatrixHP u) = LUKernel(m);

            int n = m.Size;

            if (pivot_det == 0) {
                return (Identity(n), l, u);
            }

            MatrixHP p = Zero(n, n);

            // Build the permutation matrix.
            for (int i = 0; i < n; i++) {
                p[i, ps[i]] = 1d;
            }

            return (p, l, u);
        }
    }
}
