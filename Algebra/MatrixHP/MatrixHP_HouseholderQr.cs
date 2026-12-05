using DoubleDouble;

namespace Algebra {
    public partial class MatrixHP {
        private static class HouseholderQr {
            // The caller supplies a working copy of R. Q is initialized to the identity.
            internal static qdouble[,] Factor(qdouble[,] r) {
                int size = r.GetLength(0);
                qdouble[,] q = MatrixBuffer.Identity(size);
                qdouble[] reflector = new qdouble[size];

                for (int k = 0; k < size - 1; k++) {
                    qdouble scale = qdouble.Zero;
                    for (int i = k; i < size; i++) {
                        scale = qdouble.Max(scale, qdouble.Abs(r[i, k]));
                    }
                    if (qdouble.IsZero(scale)) {
                        continue;
                    }

                    qdouble square = qdouble.Zero;
                    for (int i = k; i < size; i++) {
                        reflector[i] = r[i, k] / scale;
                        square += qdouble.Square(reflector[i]);
                    }
                    reflector[k] += qdouble.CopySign(qdouble.Sqrt(square), reflector[k]);

                    square = qdouble.Zero;
                    for (int i = k; i < size; i++) {
                        square += qdouble.Square(reflector[i]);
                    }
                    qdouble coefficient = 2d / square;

                    for (int j = k; j < size; j++) {
                        qdouble dot = qdouble.Zero;
                        for (int i = k; i < size; i++) {
                            dot += reflector[i] * r[i, j];
                        }
                        qdouble projection = coefficient * dot;
                        for (int i = k; i < size; i++) {
                            r[i, j] -= projection * reflector[i];
                        }
                    }
                    for (int i = 0; i < size; i++) {
                        qdouble dot = qdouble.Zero;
                        for (int j = k; j < size; j++) {
                            dot += q[i, j] * reflector[j];
                        }
                        qdouble projection = coefficient * dot;
                        for (int j = k; j < size; j++) {
                            q[i, j] -= projection * reflector[j];
                        }
                    }
                    for (int i = k + 1; i < size; i++) {
                        r[i, k] = qdouble.Zero;
                    }
                }

                for (int i = 0; i < size; i++) {
                    if (qdouble.IsNegative(r[i, i])) {
                        for (int j = 0; j < size; j++) {
                            q[j, i] = -q[j, i];
                        }
                        for (int j = i; j < size; j++) {
                            r[i, j] = -r[i, j];
                        }
                    }
                    for (int j = i + 1; j < size; j++) {
                        if (qdouble.IsZero(r[i, j])) {
                            r[i, j] = qdouble.Zero;
                        }
                    }
                }
                return q;
            }
        }
    }
}
