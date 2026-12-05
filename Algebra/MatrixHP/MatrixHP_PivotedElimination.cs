using DoubleDouble;
using System.Linq;

namespace Algebra {
    public partial class MatrixHP {
        private static class PivotedElimination {
            // Stores L below the diagonal and U on and above it.
            internal static (int[] permutation, int sign) Factor(qdouble[,] factors, int singularPivotExponent) {
                int size = factors.GetLength(0);
                int[] permutation = [.. Enumerable.Range(0, size)];
                int sign = 1;

                for (int i = 0; i < size; i++) {
                    int row = i;
                    qdouble pivot = qdouble.Abs(factors[i, i]);
                    for (int j = i + 1; j < size; j++) {
                        qdouble candidate = qdouble.Abs(factors[j, i]);
                        if (candidate > pivot) {
                            pivot = candidate;
                            row = j;
                        }
                    }
                    if (qdouble.ILogB(pivot) <= singularPivotExponent) {
                        return (permutation, 0);
                    }

                    if (row != i) {
                        for (int j = 0; j < size; j++) {
                            (factors[row, j], factors[i, j]) = (factors[i, j], factors[row, j]);
                        }
                        (permutation[row], permutation[i]) = (permutation[i], permutation[row]);
                        sign = -sign;
                    }

                    for (int j = i + 1; j < size; j++) {
                        qdouble multiplier = factors[j, i] / factors[i, i];
                        factors[j, i] = multiplier;
                        for (int k = i + 1; k < size; k++) {
                            factors[j, k] -= factors[i, k] * multiplier;
                        }
                    }
                }
                return (permutation, sign);
            }

            internal static (qdouble[,] lower, qdouble[,] upper) Unpack(qdouble[,] factors) {
                int size = factors.GetLength(0);
                qdouble[,] lower = new qdouble[size, size], upper = new qdouble[size, size];
                for (int i = 0; i < size; i++) {
                    for (int j = 0; j < size; j++) {
                        lower[i, j] = j < i ? factors[i, j] : j == i ? qdouble.One : qdouble.Zero;
                        upper[i, j] = j >= i ? factors[i, j] : qdouble.Zero;
                    }
                }
                return (lower, upper);
            }

            internal static qdouble[,] PermutationMatrix(int[] permutation) {
                int size = permutation.Length;
                qdouble[,] result = new qdouble[size, size];
                for (int i = 0; i < size; i++) {
                    for (int j = 0; j < size; j++) {
                        result[i, j] = j == permutation[i] ? qdouble.One : qdouble.Zero;
                    }
                }
                return result;
            }

            internal static qdouble[,] Invert(qdouble[,] factors, int[] permutation) {
                qdouble[,] result = PermutationMatrix(permutation);
                Substitute(factors, result);
                return result;
            }

            internal static qdouble[] Solve(qdouble[,] factors, int[] permutation, qdouble[] rhs) {
                int size = permutation.Length;
                qdouble[,] work = new qdouble[size, 1];
                for (int i = 0; i < size; i++) {
                    work[i, 0] = rhs[permutation[i]];
                }
                Substitute(factors, work);
                qdouble[] result = new qdouble[size];
                for (int i = 0; i < size; i++) {
                    result[i] = work[i, 0];
                }
                return result;
            }

            private static void Substitute(qdouble[,] factors, qdouble[,] rhs) {
                int size = factors.GetLength(0), columns = rhs.GetLength(1);

                for (int i = 0; i < size; i++) {
                    for (int j = i + 1; j < size; j++) {
                        qdouble multiplier = factors[j, i];
                        for (int k = 0; k < columns; k++) {
                            rhs[j, k] -= rhs[i, k] * multiplier;
                        }
                    }
                }
                for (int i = size - 1; i >= 0; i--) {
                    qdouble reciprocal = 1d / factors[i, i];
                    for (int k = 0; k < columns; k++) {
                        rhs[i, k] *= reciprocal;
                    }
                    for (int j = 0; j < i; j++) {
                        qdouble multiplier = factors[j, i];
                        for (int k = 0; k < columns; k++) {
                            rhs[j, k] -= rhs[i, k] * multiplier;
                        }
                    }
                }
            }
        }
    }
}
