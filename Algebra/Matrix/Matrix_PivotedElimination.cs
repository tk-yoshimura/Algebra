using DoubleDouble;
using System.Linq;

namespace Algebra {
    public partial class Matrix {
        private static class PivotedElimination {
            // Stores L below the diagonal and U on and above it.
            internal static (int[] permutation, int sign) Factor(ddouble[,] factors, int singularPivotExponent) {
                int size = factors.GetLength(0);
                int[] permutation = [.. Enumerable.Range(0, size)];
                int sign = 1;

                for (int i = 0; i < size; i++) {
                    int row = i;
                    ddouble pivot = ddouble.Abs(factors[i, i]);
                    for (int j = i + 1; j < size; j++) {
                        ddouble candidate = ddouble.Abs(factors[j, i]);
                        if (candidate > pivot) {
                            pivot = candidate;
                            row = j;
                        }
                    }
                    if (ddouble.ILogB(pivot) <= singularPivotExponent) {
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
                        ddouble multiplier = factors[j, i] / factors[i, i];
                        factors[j, i] = multiplier;
                        for (int k = i + 1; k < size; k++) {
                            factors[j, k] -= factors[i, k] * multiplier;
                        }
                    }
                }
                return (permutation, sign);
            }

            internal static (ddouble[,] lower, ddouble[,] upper) Unpack(ddouble[,] factors) {
                int size = factors.GetLength(0);
                ddouble[,] lower = new ddouble[size, size], upper = new ddouble[size, size];
                for (int i = 0; i < size; i++) {
                    lower[i, i] = ddouble.One;
                    for (int j = 0; j < i; j++) {
                        lower[i, j] = factors[i, j];
                    }
                    for (int j = i; j < size; j++) {
                        upper[i, j] = factors[i, j];
                    }
                }
                return (lower, upper);
            }

            internal static ddouble[,] PermutationMatrix(int[] permutation) {
                int size = permutation.Length;
                ddouble[,] result = new ddouble[size, size];
                for (int i = 0; i < size; i++) {
                    result[i, permutation[i]] = ddouble.One;
                }
                return result;
            }

            internal static ddouble[,] Invert(ddouble[,] factors, int[] permutation) {
                ddouble[,] result = PermutationMatrix(permutation);
                Substitute(factors, result);
                return result;
            }

            internal static ddouble[] Solve(ddouble[,] factors, int[] permutation, ddouble[] rhs) {
                int size = permutation.Length;
                ddouble[,] work = new ddouble[size, 1];
                for (int i = 0; i < size; i++) {
                    work[i, 0] = rhs[permutation[i]];
                }
                Substitute(factors, work);
                ddouble[] result = new ddouble[size];
                for (int i = 0; i < size; i++) {
                    result[i] = work[i, 0];
                }
                return result;
            }

            private static void Substitute(ddouble[,] factors, ddouble[,] rhs) {
                int size = factors.GetLength(0), columns = rhs.GetLength(1);

                for (int i = 0; i < size; i++) {
                    for (int j = i + 1; j < size; j++) {
                        ddouble multiplier = factors[j, i];
                        for (int k = 0; k < columns; k++) {
                            rhs[j, k] -= rhs[i, k] * multiplier;
                        }
                    }
                }
                for (int i = size - 1; i >= 0; i--) {
                    ddouble reciprocal = 1d / factors[i, i];
                    for (int k = 0; k < columns; k++) {
                        rhs[i, k] *= reciprocal;
                    }
                    for (int j = 0; j < i; j++) {
                        ddouble multiplier = factors[j, i];
                        for (int k = 0; k < columns; k++) {
                            rhs[j, k] -= rhs[i, k] * multiplier;
                        }
                    }
                }
            }
        }
    }
}
