using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    public partial class MatrixHP {
        private static class SingularValueDecomposition {
            // The caller supplies scaled columns that can be rotated in place.
            internal static (qdouble[][] u, qdouble[] s, qdouble[][] v) Compute(
                qdouble[][] columns, int rows, int toleranceExponent, long max_sweep) {
                int count = columns.Length;
                qdouble[][] right = new qdouble[count][];
                qdouble[] squares = new qdouble[count], norms = new qdouble[count];

                for (int i = 0; i < count; i++) {
                    right[i] = UnitColumn(count, i);
                    squares[i] = SquareNorm(columns[i]);
                    norms[i] = qdouble.Sqrt(squares[i]);
                }

                // One-sided Jacobi rotations orthogonalize the columns.
                for (long sweep = 0; sweep < max_sweep; sweep++) {
                    bool converged = true;
                    for (int i = 0; i < count - 1; i++) {
                        for (int j = i + 1; j < count; j++) {
                            qdouble[] a = columns[i], b = columns[j];
                            qdouble product = Dot(a, b);
                            if (qdouble.Abs(product) <= qdouble.ScaleB(norms[i], toleranceExponent) * norms[j]) {
                                continue;
                            }

                            qdouble difference = qdouble.ScaleB(squares[j] - squares[i], -1);
                            qdouble t = product / (qdouble.Abs(difference) + qdouble.Hypot(difference, product));
                            if (difference < qdouble.Zero) {
                                t = -t;
                            }
                            qdouble cosine = 1d / qdouble.Hypot(qdouble.One, t), sine = t * cosine;

                            Rotate(a, b, cosine, sine);
                            Rotate(right[i], right[j], cosine, sine);
                            squares[i] = SquareNorm(a);
                            squares[j] = SquareNorm(b);
                            norms[i] = qdouble.Sqrt(squares[i]);
                            norms[j] = qdouble.Sqrt(squares[j]);
                            converged = false;
                        }
                    }
                    if (converged) {
                        break;
                    }
                }

                int[] order = [.. Enumerable.Range(0, count).OrderByDescending(i => norms[i])];
                qdouble[] singularValues = new qdouble[count];
                qdouble[][] left = new qdouble[rows][], sortedRight = new qdouble[count][];
                qdouble rankThreshold = qdouble.ScaleB(norms[order[0]], toleranceExponent);
                int rank = 0;
                for (int i = 0; i < count; i++) {
                    int index = order[i];
                    sortedRight[i] = right[index];
                    qdouble sigma = norms[index];
                    if (sigma <= rankThreshold) {
                        singularValues[i] = qdouble.Zero;
                        continue;
                    }

                    singularValues[i] = sigma;
                    left[i] = columns[index];
                    Divide(left[i], sigma);
                    rank++;
                }

                CompleteOrthonormalBasis(left, rank);
                return (left, singularValues, sortedRight);
            }

            private static void CompleteOrthonormalBasis(qdouble[][] basis, int rank) {
                int size = basis.Length;
                for (int i = rank; i < size; i++) {
                    int axis = Enumerable.Range(0, size).MinBy(k => {
                        qdouble projection = qdouble.Zero;
                        for (int j = 0; j < i; j++) {
                            projection += qdouble.Square(basis[j][k]);
                        }
                        return projection;
                    });

                    qdouble[] column = UnitColumn(size, axis);
                    for (int j = 0; j < i; j++) {
                        qdouble[] previous = basis[j];
                        qdouble projection = Dot(column, previous) / SquareNorm(previous);
                        for (int k = 0; k < size; k++) {
                            column[k] -= projection * previous[k];
                        }
                    }
                    Divide(column, qdouble.Sqrt(SquareNorm(column)));
                    basis[i] = column;
                }
            }

            private static qdouble[] UnitColumn(int size, int axis) {
                qdouble[] column = new qdouble[size];
                Array.Fill(column, qdouble.Zero);
                column[axis] = qdouble.One;
                return column;
            }

            private static qdouble Dot(qdouble[] a, qdouble[] b) {
                qdouble sum = qdouble.Zero;
                for (int i = 0; i < a.Length; i++) {
                    sum += a[i] * b[i];
                }
                return sum;
            }

            private static qdouble SquareNorm(qdouble[] column) {
                qdouble sum = qdouble.Zero;
                foreach (qdouble value in column) {
                    sum += qdouble.Square(value);
                }
                return sum;
            }

            private static void Rotate(qdouble[] a, qdouble[] b, qdouble cosine, qdouble sine) {
                for (int i = 0; i < a.Length; i++) {
                    qdouble x = a[i], y = b[i];
                    a[i] = cosine * x - sine * y;
                    b[i] = sine * x + cosine * y;
                }
            }

            private static void Divide(qdouble[] column, qdouble divisor) {
                for (int i = 0; i < column.Length; i++) {
                    column[i] /= divisor;
                }
            }
        }
    }
}
