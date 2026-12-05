using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    public partial class Matrix {
        private static class EigenDecomposition {
            internal static (ddouble[] values, ddouble[][] vectors) Compute(
                ddouble[,] matrix, int iterationLimit, ddouble deflationTolerance, ddouble residualTolerance, ddouble epsilon, Func<ddouble[,], ddouble[,]> invert) {
                int size = matrix.GetLength(0);
                if (size == 2) {
                    return Eigenpairs2x2(matrix, computeVectors: invert is not null);
                }

                int[] order = DiagonalOrder(matrix, epsilon);
                ddouble[,] permuted = new ddouble[size, size];
                for (int i = 0; i < size; i++) {
                    for (int j = 0; j < size; j++) {
                        permuted[i, j] = matrix[order[i], order[j]];
                    }
                }

                ddouble[] values = IterateQr(permuted, iterationLimit, deflationTolerance);
                if (invert is null) {
                    return (values, []);
                }

                ddouble[][] vectors = new ddouble[size][];
                for (int i = 0; i < size; i++) {
                    ddouble[] vector = InverseIteration(permuted, i, values[i], iterationLimit, residualTolerance, invert);
                    ddouble[] restored = new ddouble[size];
                    for (int j = 0; j < size; j++) {
                        restored[order[j]] = vector[j];
                    }
                    vectors[i] = restored;
                }
                return (values, vectors);
            }

            internal static int[] DescendingMagnitude(ddouble[] values) {
                return [.. Enumerable.Range(0, values.Length).OrderByDescending(i => ddouble.Abs(values[i]))];
            }

            private static int[] DiagonalOrder(ddouble[,] matrix, ddouble epsilon) {
                int size = matrix.GetLength(0);
                ddouble[] rates = new ddouble[size];
                for (int i = 0; i < size; i++) {
                    ddouble norm = ddouble.Zero;
                    for (int j = 0; j < size; j++) {
                        if (j != i) {
                            norm = ddouble.Hypot(norm, matrix[i, j]);
                        }
                    }
                    rates[i] = ddouble.Abs(matrix[i, i]) / (norm + epsilon);
                }
                return [.. Enumerable.Range(0, size).OrderBy(i => rates[i])];
            }

            private static ddouble[] IterateQr(ddouble[,] matrix, int iterationLimit, ddouble tolerance) {
                ddouble[] values = new ddouble[matrix.GetLength(0)];
                ddouble[,] active = (ddouble[,])matrix.Clone();
                int size = active.GetLength(0);
                long iterations = 0;

                while (size > 2) {
                    int last = size - 1;
                    ddouble lower = ddouble.Zero;
                    for (int j = 0; j < last; j++) {
                        lower = ddouble.Max(lower, ddouble.Abs(active[last, j]));
                    }
                    // Deflate an eigenvalue once the last row decouples from the remaining matrix.
                    if (lower < tolerance) {
                        values[last] = active[last, last];
                        ddouble[,] block = new ddouble[last, last];
                        for (int i = 0; i < last; i++) {
                            for (int j = 0; j < last; j++) {
                                block[i, j] = active[i, j];
                            }
                        }
                        active = block;
                        size = last;
                        continue;
                    }
                    if (iterations > iterationLimit) {
                        for (int i = 0; i < size; i++) {
                            values[i] = active[i, i];
                        }
                        return values;
                    }

                    (_, ddouble shift, _, _) = Eigenvalues2x2(
                        active[last - 1, last - 1], active[last - 1, last], active[last, last - 1], active[last, last]);
                    if (!ddouble.IsFinite(shift)) {
                        shift = ddouble.Zero;
                    }

                    for (int i = 0; i < size; i++) {
                        active[i, i] -= shift;
                    }
                    ddouble[,] q = HouseholderQr.Factor(active);
                    active = MatrixProducts.MultiplyTransposed(active, MatrixBuffer.Transpose(q));
                    for (int i = 0; i < size; i++) {
                        active[i, i] += shift;
                    }
                    iterations++;
                }

                (values[0], values[1], _, _) = Eigenvalues2x2(active[0, 0], active[0, 1], active[1, 0], active[1, 1]);
                return values;
            }

            private static (ddouble[] values, ddouble[][] vectors) Eigenpairs2x2(ddouble[,] matrix, bool computeVectors) {
                ddouble b = matrix[0, 1], c = matrix[1, 0];
                var (first, second, offset, correction) = Eigenvalues2x2(matrix[0, 0], b, c, matrix[1, 1]);
                if (!computeVectors) {
                    return ([first, second], []);
                }

                ddouble[] VectorForOffsets(ddouble fromA, ddouble fromD) {
                    ddouble upper = ddouble.Max(ddouble.Abs(b), ddouble.Abs(fromA)), lower = ddouble.Max(ddouble.Abs(c), ddouble.Abs(fromD));
                    return Normalize(upper >= lower ? [b, fromA] : [fromD, c]);
                }

                return ([first, second], [VectorForOffsets(correction, offset), VectorForOffsets(-offset, -correction)]);
            }

            private static (ddouble first, ddouble second, ddouble offset, ddouble correction) Eigenvalues2x2(ddouble a, ddouble b, ddouble c, ddouble d) {
                if (ddouble.IsZero(b) || ddouble.IsZero(c)) {
                    return (a, d, a - d, ddouble.Zero);
                }

                if (a == d) {
                    // Split the exponent of b * c so the product stays in range before taking the root.
                    int upperExponent = ddouble.ILogB(b);
                    int rootExponent = (upperExponent + ddouble.ILogB(c)) >> 1;
                    ddouble radicand = ddouble.ScaleB(b, -upperExponent) * ddouble.ScaleB(c, upperExponent - 2 * rootExponent);
                    ddouble coupling = ddouble.ScaleB(ddouble.Sqrt(radicand), rootExponent);
                    return (a + coupling, d - coupling, coupling, coupling);
                }

                ddouble scale = ddouble.Max(ddouble.Max(ddouble.Abs(a), ddouble.Abs(d)), ddouble.Max(ddouble.Abs(b), ddouble.Abs(c)));
                ddouble halfDifference = ddouble.ScaleB(a / scale - d / scale, -1);
                ddouble product = (b / scale) * (c / scale);
                ddouble root = ddouble.Sqrt(halfDifference * halfDifference + product);

                // Derive the smaller offset from the product to avoid cancellation.
                ddouble offset = halfDifference + ddouble.CopySign(root, halfDifference);
                ddouble correction = ddouble.IsZero(offset) ? ddouble.Zero : (product / offset) * scale;
                return (a + correction, d - correction, offset * scale, correction);
            }

            private static ddouble[] InverseIteration(ddouble[,] matrix, int index, ddouble value, int iterationLimit, ddouble tolerance, Func<ddouble[,], ddouble[,]> invert) {
                int size = matrix.GetLength(0);
                ddouble largest = ddouble.Zero;
                for (int i = 0; i < size; i++) {
                    if (i != index) {
                        largest = ddouble.Max(largest, ddouble.Max(ddouble.Abs(matrix[i, index]), ddouble.Abs(matrix[index, i])));
                    }
                }
                ddouble shift = -value + ddouble.ScaleB(largest, -74);
                ddouble[,] shifted = (ddouble[,])matrix.Clone();
                for (int i = 0; i < size; i++) {
                    shifted[i, i] += shift;
                }

                ddouble[,] inverse = invert(shifted);
                ddouble[] vector = new ddouble[size];
                foreach (ddouble entry in inverse) {
                    if (!ddouble.IsFinite(entry)) {
                        Array.Fill(vector, ddouble.Zero);
                        vector[index] = ddouble.One;
                        return vector;
                    }
                }

                Array.Fill(vector, (ddouble)0.125d);
                vector[index] = ddouble.One;
                Normalize(vector);
                ddouble residual = Residual(matrix, vector, value);
                for (int i = 0; i < iterationLimit; i++) {
                    ddouble[] next = Normalize(MatrixProducts.Multiply(inverse, vector));
                    ddouble nextResidual = Residual(matrix, next, value);
                    if (!ddouble.IsFinite(nextResidual) || (residual < tolerance && nextResidual >= residual)) {
                        break;
                    }
                    vector = next;
                    residual = nextResidual;
                }
                return vector;
            }

            private static ddouble Residual(ddouble[,] matrix, ddouble[] vector, ddouble value) {
                ddouble[] product = MatrixProducts.Multiply(matrix, vector);
                ddouble norm = ddouble.Zero;
                for (int i = 0; i < product.Length; i++) {
                    norm = ddouble.Hypot(norm, product[i] - value * vector[i]);
                }
                return norm;
            }

            private static ddouble[] Normalize(ddouble[] vector) {
                ddouble scale = ddouble.Zero;
                foreach (ddouble value in vector) {
                    scale = ddouble.Max(scale, ddouble.Abs(value));
                }
                ddouble square = ddouble.Zero;
                for (int i = 0; i < vector.Length; i++) {
                    vector[i] /= scale;
                    square += vector[i] * vector[i];
                }
                ddouble norm = ddouble.Sqrt(square);
                for (int i = 0; i < vector.Length; i++) {
                    vector[i] /= norm;
                }
                return vector;
            }
        }
    }
}
