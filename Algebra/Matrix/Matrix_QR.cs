using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        /// <summary>Computes the QR decomposition.</summary>
        public static (Matrix q, Matrix r) QR(Matrix m) {
            if (!IsSquare(m)) {
                throw new ArgumentException("invalid size", nameof(m));
            }

            int n = m.Size;
            if (!IsFinite(m)) {
                return (Invalid(n), Invalid(n));
            }
            if (IsZero(m)) {
                return (Zero(n), Zero(n));
            }

            int exponent = m.MaxExponent;
            Matrix r = ScaleB(m, -exponent);
            Matrix q = new(HouseholderQr.Factor(r.e), cloning: false);
            return (q, ScaleB(r, exponent));
        }
    }
}
