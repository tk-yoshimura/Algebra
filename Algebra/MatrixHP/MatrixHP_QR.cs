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
            MatrixHP r = ScaleB(m, -exponent);
            MatrixHP q = new(HouseholderQr.Factor(r.e), cloning: false);
            return (q, ScaleB(r, exponent));
        }
    }
}
