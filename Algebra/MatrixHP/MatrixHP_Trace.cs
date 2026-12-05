using DoubleDouble;
using System.Diagnostics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>The trace of the matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Trace {
            get {
                qdouble sum = 0d;
                foreach (var diagonal in Diagonals) {
                    sum += diagonal;
                }

                return sum;
            }
        }
    }
}
