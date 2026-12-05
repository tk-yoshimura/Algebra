using DoubleDouble;
using System.Numerics;

namespace Algebra {
    internal static class CholeskyDecomposition {
        internal static T[,] Factor<T>(T[,] matrix) where T : INumber<T>, IRootFunctions<T> {
            int size = matrix.GetLength(0);
            T[,] lower = new T[size, size];

            for (int i = 0; i < size; i++) {
                T diagonal = matrix[i, i];
                for (int j = 0; j < i; j++) {
                    T value = matrix[i, j];
                    for (int k = 0; k < j; k++) {
                        value -= lower[i, k] * lower[j, k];
                    }
                    lower[i, j] = value / lower[j, j];
                    diagonal -= lower[i, j] * lower[i, j];
                }
                lower[i, i] = T.Sqrt(diagonal);
                for (int j = i + 1; j < size; j++) {
                    lower[i, j] = T.Zero;
                }
            }
            return lower;
        }

        internal static ddouble[] Solve(ddouble[,] lower, ddouble[] rhs) {
            ddouble[] result = (ddouble[])rhs.Clone();
            int size = result.Length;

            for (int i = 0; i < size; i++) {
                result[i] *= 1d / lower[i, i];
                for (int j = i + 1; j < size; j++) {
                    result[j] -= result[i] * lower[j, i];
                }
            }
            for (int i = size - 1; i >= 0; i--) {
                result[i] *= 1d / lower[i, i];
                for (int j = 0; j < i; j++) {
                    result[j] -= result[i] * lower[i, j];
                }
            }
            return result;
        }
    }
}
