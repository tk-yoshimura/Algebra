using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Computes the QR decomposition.</summary>
        public static (MatrixHP q, MatrixHP r) QR(MatrixHP m) {
            if (!IsSquare(m)) {
                throw new ArgumentException("invalid size", nameof(m));
            }

            int n = m.Size;

            if (!IsFinite(m)) {
                return (Invalid(n), Invalid(n));
            }
            if (IsZero(m)) {
                return (Identity(n), Zero(n));
            }

            int exponent = m.MaxExponent;
            m = ScaleB(m, -exponent);

            MatrixHP r = m, q = Identity(n);
            VectorHP u = VectorHP.Zero(n);

            for (int k = 0; k < n - 1; k++) {
                qdouble vsum = 0d;
                for (int i = k; i < n; i++) {
                    vsum += r.e[i, k] * r.e[i, k];
                }
                qdouble vnorm = qdouble.Sqrt(vsum);

                if (vnorm == 0d) {
                    continue;
                }

                qdouble x = r.e[k, k];
                u.v[k] = qdouble.IsPositive(x) ? (x + vnorm) : (x - vnorm);
                qdouble usum = u.v[k] * u.v[k];

                for (int i = k + 1; i < n; i++) {
                    u.v[i] = r.e[i, k];
                    usum += u.v[i] * u.v[i];
                }
                qdouble c = 2d / usum;

                MatrixHP h = Identity(n);
                for (int i = k; i < n; i++) {
                    for (int j = k; j < n; j++) {
                        h.e[i, j] -= c * u[i] * u[j];
                    }
                }

                r = h * r;
                q *= h;
            }

            for (int i = 0; i < n; i++) {
                if (qdouble.IsNegative(r.e[i, i])) {
                    q[.., i] = -q[.., i];
                    r[i, ..] = -r[i, ..];
                }

                for (int k = 0; k < i; k++) {
                    r.e[i, k] = 0d;
                }

                for (int k = i + 1; k < n; k++) {
                    if (qdouble.IsMinusZero(r.e[i, k])) {
                        r.e[i, k] = 0d;
                    }
                }
            }

            r = ScaleB(r, exponent);

            return (q, r);
        }
    }
}
