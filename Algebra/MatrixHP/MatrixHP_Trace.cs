using DoubleDouble;
using System.Diagnostics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>The trace of the matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Trace => Diagonals.Sum();
    }
}
