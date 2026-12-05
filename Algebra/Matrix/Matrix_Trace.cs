using DoubleDouble;
using System.Diagnostics;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        /// <summary>The trace of the matrix.</summary>
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ddouble Trace {
            get {
                ddouble sum = 0d;
                foreach (var diagonal in Diagonals) {
                    sum += diagonal;
                }

                return sum;
            }
        }
    }
}
