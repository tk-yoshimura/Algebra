using DoubleDouble;

namespace Algebra {
    public partial class MatrixHP {
        private static class CholeskyDecomposition {
            internal static qdouble[,] Factor(qdouble[,] matrix) {
                int size = matrix.GetLength(0);
                qdouble[,] lower = new qdouble[size, size];

                for (int i = 0; i < size; i++) {
                    qdouble diagonal = matrix[i, i];
                    for (int j = 0; j < i; j++) {
                        qdouble value = matrix[i, j];
                        for (int k = 0; k < j; k++) {
                            value -= lower[i, k] * lower[j, k];
                        }
                        lower[i, j] = value / lower[j, j];
                        diagonal -= qdouble.Square(lower[i, j]);
                    }
                    lower[i, i] = qdouble.Sqrt(diagonal);
                    for (int j = i + 1; j < size; j++) {
                        lower[i, j] = qdouble.Zero;
                    }
                }
                return lower;
            }

            internal static qdouble[,] Invert(qdouble[,] lower) {
                int size = lower.GetLength(0);
                qdouble[,] inverseLower = MatrixBuffer.Identity(size);
                for (int i = 0; i < size; i++) {
                    qdouble reciprocal = 1d / lower[i, i];
                    for (int j = 0; j < size; j++) {
                        inverseLower[i, j] *= reciprocal;
                    }
                    for (int j = i + 1; j < size; j++) {
                        qdouble multiplier = lower[j, i];
                        for (int k = 0; k < size; k++) {
                            inverseLower[j, k] -= inverseLower[i, k] * multiplier;
                        }
                    }
                }

                qdouble[,] result = new qdouble[size, size];
                for (int i = 0; i < size; i++) {
                    for (int j = 0; j <= i; j++) {
                        qdouble sum = qdouble.Zero;
                        for (int k = i; k < size; k++) {
                            sum += inverseLower[k, i] * inverseLower[k, j];
                        }
                        result[i, j] = result[j, i] = sum;
                    }
                }
                return result;
            }

            internal static qdouble[] Solve(qdouble[,] lower, qdouble[] rhs) {
                qdouble[] result = (qdouble[])rhs.Clone();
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
}
