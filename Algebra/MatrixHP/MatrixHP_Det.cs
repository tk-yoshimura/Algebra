using DoubleDouble;
using System.Diagnostics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>The determinant of the matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Det {
            get {
                if (Shape == (1, 1)) {
                    return e[0, 0];
                }
                if (Shape == (2, 2)) {
                    return SmallMatrix.Det2x2(e);
                }
                if (Shape == (3, 3)) {
                    return SmallMatrix.Det3x3(e);
                }

                (_, int sign, _, MatrixHP u) = LUKernel(this);
                qdouble determinant = sign;
                for (int i = 0; i < u.Rows; i++) {
                    determinant *= u.e[i, i];
                }
                return determinant;
            }
        }
    }
}
