using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    public partial class MatrixHP {
        private static class EigenDecomposition {
            internal static (qdouble[] values, qdouble[][] vectors) Compute(
                qdouble[,] matrix, int iterationLimit, qdouble deflationTolerance, qdouble residualTolerance, qdouble epsilon, Func<qdouble[,], qdouble[,]> invert) {
                int size = matrix.GetLength(0);
                if (size == 2) {
                    return Eigenpairs2x2(matrix, computeVectors: invert is not null);
                }

                int[] order = DiagonalOrder(matrix, epsilon);
                qdouble[,] permuted = new qdouble[size, size];
                for (int i = 0; i < size; i++) {
                    for (int j = 0; j < size; j++) {
                        permuted[i, j] = matrix[order[i], order[j]];
                    }
                }

                qdouble[] values = IterateQr(permuted, iterationLimit, deflationTolerance);
                if (invert is null) {
                    return (values, []);
                }

                qdouble[][] vectors = new qdouble[size][];
                for (int i = 0; i < size; i++) {
                    qdouble[] vector = InverseIteration(permuted, i, values[i], iterationLimit, residualTolerance, invert);
                    qdouble[] restored = new qdouble[size];
                    for (int j = 0; j < size; j++) {
                        restored[order[j]] = vector[j];
                    }
                    vectors[i] = restored;
                }
                return (values, vectors);
            }

            internal static int[] DescendingMagnitude(qdouble[] values) {
                return [.. Enumerable.Range(0, values.Length).OrderByDescending(i => qdouble.Abs(values[i]))];
            }

            private static int[] DiagonalOrder(qdouble[,] matrix, qdouble epsilon) {
                int size = matrix.GetLength(0);
                qdouble[] rates = new qdouble[size];
                for (int i = 0; i < size; i++) {
                    qdouble norm = qdouble.Zero;
                    for (int j = 0; j < size; j++) {
                        if (j != i) {
                            norm = qdouble.Hypot(norm, matrix[i, j]);
                        }
                    }
                    rates[i] = qdouble.Abs(matrix[i, i]) / (norm + epsilon);
                }
                return [.. Enumerable.Range(0, size).OrderBy(i => rates[i])];
            }

            private static qdouble[] IterateQr(qdouble[,] matrix, int iterationLimit, qdouble tolerance) {
                qdouble[] values = new qdouble[matrix.GetLength(0)];
                qdouble[,] active = (qdouble[,])matrix.Clone();
                int size = active.GetLength(0);
                long iterations = 0;

                while (size > 2) {
                    int last = size - 1;
                    qdouble lower = qdouble.Zero;
                    for (int j = 0; j < last; j++) {
                        lower = qdouble.Max(lower, qdouble.Abs(active[last, j]));
                    }
                    // Deflate an eigenvalue once the last row decouples from the remaining matrix.
                    if (lower < tolerance) {
                        values[last] = active[last, last];
                        qdouble[,] block = new qdouble[last, last];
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

                    (_, qdouble shift, _, _) = Eigenvalues2x2(
                        active[last - 1, last - 1], active[last - 1, last], active[last, last - 1], active[last, last]);
                    if (!qdouble.IsFinite(shift)) {
                        shift = qdouble.Zero;
                    }

                    for (int i = 0; i < size; i++) {
                        active[i, i] -= shift;
                    }
                    qdouble[,] q = HouseholderQr.Factor(active);
                    active = MatrixProducts.MultiplyTransposed(active, MatrixBuffer.Transpose(q));
                    for (int i = 0; i < size; i++) {
                        active[i, i] += shift;
                    }
                    iterations++;
                }

                (values[0], values[1], _, _) = Eigenvalues2x2(active[0, 0], active[0, 1], active[1, 0], active[1, 1]);
                return values;
            }

            private static (qdouble[] values, qdouble[][] vectors) Eigenpairs2x2(qdouble[,] matrix, bool computeVectors) {
                qdouble b = matrix[0, 1], c = matrix[1, 0];
                var (first, second, offset, correction) = Eigenvalues2x2(matrix[0, 0], b, c, matrix[1, 1]);
                if (!computeVectors) {
                    return ([first, second], []);
                }

                qdouble[] VectorForOffsets(qdouble fromA, qdouble fromD) {
                    qdouble upper = qdouble.Max(qdouble.Abs(b), qdouble.Abs(fromA)), lower = qdouble.Max(qdouble.Abs(c), qdouble.Abs(fromD));
                    return Normalize(upper >= lower ? [b, fromA] : [fromD, c]);
                }

                return ([first, second], [VectorForOffsets(correction, offset), VectorForOffsets(-offset, -correction)]);
            }

            private static (qdouble first, qdouble second, qdouble offset, qdouble correction) Eigenvalues2x2(qdouble a, qdouble b, qdouble c, qdouble d) {
                if (qdouble.IsZero(b) || qdouble.IsZero(c)) {
                    return (a, d, a - d, qdouble.Zero);
                }

                if (a == d) {
                    // Split the exponent of b * c so the product stays in range before taking the root.
                    int upperExponent = qdouble.ILogB(b);
                    int rootExponent = (upperExponent + qdouble.ILogB(c)) >> 1;
                    qdouble radicand = qdouble.ScaleB(b, -upperExponent) * qdouble.ScaleB(c, upperExponent - 2 * rootExponent);
                    qdouble coupling = qdouble.ScaleB(qdouble.Sqrt(radicand), rootExponent);
                    return (a + coupling, d - coupling, coupling, coupling);
                }

                qdouble scale = qdouble.Max(qdouble.Max(qdouble.Abs(a), qdouble.Abs(d)), qdouble.Max(qdouble.Abs(b), qdouble.Abs(c)));
                qdouble halfDifference = qdouble.ScaleB(a / scale - d / scale, -1);
                qdouble product = (b / scale) * (c / scale);
                qdouble root = qdouble.Sqrt(qdouble.Square(halfDifference) + product);

                // Derive the smaller offset from the product to avoid cancellation.
                qdouble offset = halfDifference + qdouble.CopySign(root, halfDifference);
                qdouble correction = qdouble.IsZero(offset) ? qdouble.Zero : (product / offset) * scale;
                return (a + correction, d - correction, offset * scale, correction);
            }

            private static qdouble[] InverseIteration(qdouble[,] matrix, int index, qdouble value, int iterationLimit, qdouble tolerance, Func<qdouble[,], qdouble[,]> invert) {
                int size = matrix.GetLength(0);
                qdouble largest = qdouble.Zero;
                for (int i = 0; i < size; i++) {
                    if (i != index) {
                        largest = qdouble.Max(largest, qdouble.Max(qdouble.Abs(matrix[i, index]), qdouble.Abs(matrix[index, i])));
                    }
                }
                qdouble shift = -value + qdouble.ScaleB(largest, -74);
                qdouble[,] shifted = (qdouble[,])matrix.Clone();
                for (int i = 0; i < size; i++) {
                    shifted[i, i] += shift;
                }

                qdouble[,] inverse = invert(shifted);
                qdouble[] vector = new qdouble[size];
                foreach (qdouble entry in inverse) {
                    if (!qdouble.IsFinite(entry)) {
                        Array.Fill(vector, qdouble.Zero);
                        vector[index] = qdouble.One;
                        return vector;
                    }
                }

                Array.Fill(vector, (qdouble)0.125d);
                vector[index] = qdouble.One;
                Normalize(vector);
                qdouble residual = Residual(matrix, vector, value);
                for (int i = 0; i < iterationLimit; i++) {
                    qdouble[] next = Normalize(MatrixProducts.Multiply(inverse, vector));
                    qdouble nextResidual = Residual(matrix, next, value);
                    if (!qdouble.IsFinite(nextResidual) || (residual < tolerance && nextResidual >= residual)) {
                        break;
                    }
                    vector = next;
                    residual = nextResidual;
                }
                return vector;
            }

            private static qdouble Residual(qdouble[,] matrix, qdouble[] vector, qdouble value) {
                qdouble[] product = MatrixProducts.Multiply(matrix, vector);
                qdouble norm = qdouble.Zero;
                for (int i = 0; i < product.Length; i++) {
                    norm = qdouble.Hypot(norm, product[i] - value * vector[i]);
                }
                return norm;
            }

            private static qdouble[] Normalize(qdouble[] vector) {
                qdouble scale = qdouble.Zero;
                foreach (qdouble value in vector) {
                    scale = qdouble.Max(scale, qdouble.Abs(value));
                }
                qdouble square = qdouble.Zero;
                for (int i = 0; i < vector.Length; i++) {
                    vector[i] /= scale;
                    square += qdouble.Square(vector[i]);
                }
                qdouble norm = qdouble.Sqrt(square);
                for (int i = 0; i < vector.Length; i++) {
                    vector[i] /= norm;
                }
                return vector;
            }
        }
    }
}
