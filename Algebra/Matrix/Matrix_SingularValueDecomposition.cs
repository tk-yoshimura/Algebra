using DoubleDouble;
using System.Linq;

namespace Algebra {
    public partial class Matrix {
        private static class SingularValueDecomposition {
            // The caller supplies scaled columns that can be rotated in place.
            internal static (ddouble[][] u, ddouble[] s, ddouble[][] v) Compute(
                ddouble[][] columns, int rows, double tolerance, long max_sweep) {
                int count = columns.Length;
                ddouble[][] right = new ddouble[count][];
                ddouble[] squares = new ddouble[count], norms = new ddouble[count];

                for (int i = 0; i < count; i++) {
                    right[i] = UnitColumn(count, i);
                    squares[i] = Dot(columns[i], columns[i]);
                    norms[i] = ddouble.Sqrt(squares[i]);
                }

                // One-sided Jacobi rotations orthogonalize the columns.
                for (long sweep = 0; sweep < max_sweep; sweep++) {
                    bool converged = true;
                    for (int i = 0; i < count - 1; i++) {
                        for (int j = i + 1; j < count; j++) {
                            ddouble[] a = columns[i], b = columns[j];
                            ddouble product = Dot(a, b);
                            if (ddouble.Abs(product) <= tolerance * norms[i] * norms[j]) {
                                continue;
                            }

                            ddouble difference = ddouble.ScaleB(squares[j] - squares[i], -1);
                            ddouble t = product / (ddouble.Abs(difference) + ddouble.Hypot(difference, product));
                            if (difference < ddouble.Zero) {
                                t = -t;
                            }

                            // The Jacobi rotation bounds the magnitude of t by one.
                            ddouble cosine = 1d / ddouble.Sqrt(1d + ddouble.Square(t)), sine = t * cosine;
                            (squares[i], squares[j]) = RotateAndMeasure(a, b, cosine, sine);
                            Rotate(right[i], right[j], cosine, sine);
                            norms[i] = ddouble.Sqrt(squares[i]);
                            norms[j] = ddouble.Sqrt(squares[j]);
                            converged = false;
                        }
                    }
                    if (converged) {
                        break;
                    }
                }

                int[] order = [.. Enumerable.Range(0, count).OrderByDescending(i => norms[i])];
                ddouble[] singularValues = new ddouble[count];
                ddouble[][] left = new ddouble[rows][], sortedRight = new ddouble[count][];
                ddouble rankThreshold = tolerance * norms[order[0]];
                int rank = 0;
                for (int i = 0; i < count; i++) {
                    int index = order[i];
                    sortedRight[i] = right[index];
                    ddouble sigma = norms[index];
                    if (sigma <= rankThreshold) {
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

            private static void CompleteOrthonormalBasis(ddouble[][] basis, int rank) {
                int size = basis.Length;
                if (rank == size) {
                    return;
                }

                ddouble[] projectionWeights = new ddouble[size], squareNorms = new ddouble[size - 1];
                for (int i = 0; i < rank; i++) {
                    squareNorms[i] = AccumulateProjectionWeights(basis[i], projectionWeights);
                }
                for (int i = rank; i < size; i++) {
                    int axis = 0;
                    for (int k = 1; k < size; k++) {
                        if (projectionWeights[k] < projectionWeights[axis]) {
                            axis = k;
                        }
                    }

                    ddouble[] column = UnitColumn(size, axis);
                    for (int j = 0; j < i; j++) {
                        ddouble[] previous = basis[j];
                        ddouble projection = Dot(column, previous) / squareNorms[j];
                        for (int k = 0; k < size; k++) {
                            column[k] -= projection * previous[k];
                        }
                    }
                    Divide(column, ddouble.Sqrt(Dot(column, column)));
                    basis[i] = column;
                    if (i < squareNorms.Length) {
                        squareNorms[i] = AccumulateProjectionWeights(column, projectionWeights);
                    }
                }
            }

            private static ddouble AccumulateProjectionWeights(ddouble[] column, ddouble[] projectionWeights) {
                ddouble norm = ddouble.Zero;
                for (int i = 0; i < column.Length; i++) {
                    ddouble square = ddouble.Square(column[i]);
                    projectionWeights[i] += square;
                    norm += square;
                }
                return norm;
            }

            private static ddouble[] UnitColumn(int size, int axis) {
                ddouble[] column = new ddouble[size];
                column[axis] = ddouble.One;
                return column;
            }

            private static ddouble Dot(ddouble[] a, ddouble[] b) {
                ddouble sum = ddouble.Zero;
                for (int i = 0; i < a.Length; i++) {
                    sum += a[i] * b[i];
                }
                return sum;
            }

            private static (ddouble left, ddouble right) RotateAndMeasure(ddouble[] a, ddouble[] b, ddouble cosine, ddouble sine) {
                ddouble left = ddouble.Zero, right = ddouble.Zero;
                for (int i = 0; i < a.Length; i++) {
                    ddouble x = a[i], y = b[i];
                    ddouble rotatedA = cosine * x - sine * y;
                    ddouble rotatedB = sine * x + cosine * y;
                    a[i] = rotatedA;
                    b[i] = rotatedB;
                    left += ddouble.Square(rotatedA);
                    right += ddouble.Square(rotatedB);
                }
                return (left, right);
            }

            private static void Rotate(ddouble[] a, ddouble[] b, ddouble cosine, ddouble sine) {
                for (int i = 0; i < a.Length; i++) {
                    ddouble x = a[i], y = b[i];
                    a[i] = cosine * x - sine * y;
                    b[i] = sine * x + cosine * y;
                }
            }

            private static void Divide(ddouble[] column, ddouble divisor) {
                for (int i = 0; i < column.Length; i++) {
                    column[i] /= divisor;
                }
            }
        }
    }
}
