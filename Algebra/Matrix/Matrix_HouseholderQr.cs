using DoubleDouble;

namespace Algebra {
    public partial class Matrix {
        private static class HouseholderQr {
            // The caller supplies a working copy of R. Q is initialized to the identity.
            internal static ddouble[,] Factor(ddouble[,] r) {
                int size = r.GetLength(0);
                ddouble[,] q = MatrixBuffer.Identity(size);
                ddouble[] reflector = new ddouble[size];

                for (int k = 0; k < size - 1; k++) {
                    ddouble scale = ddouble.Zero;
                    for (int i = k; i < size; i++) {
                        scale = ddouble.Max(scale, ddouble.Abs(r[i, k]));
                    }
                    if (ddouble.IsZero(scale)) {
                        continue;
                    }

                    ddouble square = ddouble.Zero;
                    for (int i = k; i < size; i++) {
                        reflector[i] = r[i, k] / scale;
                        square += reflector[i] * reflector[i];
                    }
                    reflector[k] += ddouble.CopySign(ddouble.Sqrt(square), reflector[k]);

                    square = ddouble.Zero;
                    for (int i = k; i < size; i++) {
                        square += reflector[i] * reflector[i];
                    }
                    ddouble coefficient = 2d / square;

                    for (int j = k; j < size; j++) {
                        ddouble dot = ddouble.Zero;
                        for (int i = k; i < size; i++) {
                            dot += reflector[i] * r[i, j];
                        }
                        ddouble projection = coefficient * dot;
                        for (int i = k; i < size; i++) {
                            r[i, j] -= projection * reflector[i];
                        }
                    }
                    for (int i = 0; i < size; i++) {
                        ddouble dot = ddouble.Zero;
                        for (int j = k; j < size; j++) {
                            dot += q[i, j] * reflector[j];
                        }
                        ddouble projection = coefficient * dot;
                        for (int j = k; j < size; j++) {
                            q[i, j] -= projection * reflector[j];
                        }
                    }
                    for (int i = k + 1; i < size; i++) {
                        r[i, k] = ddouble.Zero;
                    }
                }

                for (int i = 0; i < size; i++) {
                    if (ddouble.IsNegative(r[i, i])) {
                        for (int j = 0; j < size; j++) {
                            q[j, i] = -q[j, i];
                        }
                        for (int j = i; j < size; j++) {
                            r[i, j] = -r[i, j];
                        }
                    }
                    for (int j = i + 1; j < size; j++) {
                        if (ddouble.IsZero(r[i, j])) {
                            r[i, j] = ddouble.Zero;
                        }
                    }
                }
                return q;
            }
        }
    }
}
