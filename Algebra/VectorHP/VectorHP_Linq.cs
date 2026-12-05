using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
    public partial class VectorHP {
        /// <summary>Determines whether any element satisfies a condition.</summary>
        public static bool Any(VectorHP vector, Func<qdouble, bool> cond) {
            for (int i = 0; i < vector.Dim; i++) {
                if (cond(vector.v[i])) {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Determines whether all elements satisfy a condition.</summary>
        public static bool All(VectorHP vector, Func<qdouble, bool> cond) {
            for (int i = 0; i < vector.Dim; i++) {
                if (!cond(vector.v[i])) {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Counts the elements that satisfy a condition.</summary>
        public static long Count(VectorHP vector, Func<qdouble, bool> cond) {
            long cnt = 0;

            for (int i = 0; i < vector.Dim; i++) {
                if (cond(vector.v[i])) {
                    cnt++;
                }
            }

            return cnt;
        }
    }
}
