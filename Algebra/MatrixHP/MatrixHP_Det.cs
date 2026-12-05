using DoubleDouble;
using System.Diagnostics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        private static qdouble Det2x2(MatrixHP m) {
            Debug.Assert(m.Shape == (2, 2));

            qdouble det = m.e[0, 0] * m.e[1, 1] - m.e[0, 1] * m.e[1, 0];

            return det;
        }

        private static qdouble Det3x3(MatrixHP m) {
            Debug.Assert(m.Shape == (3, 3));

            qdouble det =
                m.e[0, 0] * (m.e[1, 1] * m.e[2, 2] - m.e[2, 1] * m.e[1, 2]) +
                m.e[1, 0] * (m.e[2, 1] * m.e[0, 2] - m.e[0, 1] * m.e[2, 2]) +
                m.e[2, 0] * (m.e[0, 1] * m.e[1, 2] - m.e[1, 1] * m.e[0, 2]);

            return det;
        }

        /// <summary>The determinant of the matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Det {
            get {
                if (Shape == (1, 1)) {
                    return e[0, 0];
                }
                if (Shape == (2, 2)) {
                    return Det2x2(this);
                }
                if (Shape == (3, 3)) {
                    return Det3x3(this);
                }

                (_, int pivot_det, _, MatrixHP u) = LUKernel(this);

                qdouble prod = pivot_det;
                foreach (var diagonal in u.Diagonals) {
                    prod *= diagonal;
                }

                return prod;
            }
        }
    }
}
