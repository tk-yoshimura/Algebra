using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        /// <summary>Determines whether any element satisfies a condition.</summary>
        public static bool Any(Matrix matrix, Func<ddouble, bool> cond) {
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (cond(matrix.e[i, j])) {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>Determines whether all elements satisfy a condition.</summary>
        public static bool All(Matrix matrix, Func<ddouble, bool> cond) {
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (!cond(matrix.e[i, j])) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Counts the elements that satisfy a condition.</summary>
        public static long Count(Matrix matrix, Func<ddouble, bool> cond) {
            long cnt = 0;

            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    if (cond(matrix.e[i, j])) {
                        cnt++;
                    }
                }
            }

            return cnt;
        }
    }
}
