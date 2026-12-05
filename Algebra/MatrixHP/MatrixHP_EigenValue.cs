using DoubleDouble;
using System;
using System.Diagnostics;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Computes the eigenvalues.</summary>
        /// <param name="precision_level">The iteration limit for convergence.</param>
        public static qdouble[] EigenValues(MatrixHP m, int precision_level = -1) {
            if (!IsSquare(m) || m.Size < 1) {
                throw new ArgumentException("not square Matrix", nameof(m));
            }

            if (m.Size <= 1) {
                return [m[0, 0]];
            }
            if (IsDiagonal(m)) {
                return SortEigenByNorm(m.Diagonals);
            }
            if (m.Size == 2) {
                return SortEigenByNorm(EigenValues2x2(m));
            }
            if (!IsFinite(m)) {
                return VectorHP.Invalid(m.Size);
            }

            precision_level = precision_level >= 0 ? precision_level : 8 * m.Size;
            int exponent = m.MaxExponent;
            (MatrixHP u, _, _) = PermutateDiagonal(ScaleB(m, -exponent));
            return SortEigenByNorm(VectorHP.ScaleB(EigenValuesByQR(u, precision_level), exponent));
        }

        /// <summary>Computes the eigenvalues and eigenvectors.</summary>
        /// <param name="m">The square matrix.</param>
        /// <param name="precision_level">The iteration limit for convergence.</param>
        public static (qdouble[] eigen_values, VectorHP[] eigen_vectors) EigenValueVectorHPs(MatrixHP m, int precision_level = -1) {
            if (!IsSquare(m) || m.Size < 1) {
                throw new ArgumentException("not square MatrixHP", nameof(m));
            }

            if (m.Size <= 1 || IsDiagonal(m)) {
                return SortEigenByNorm((m.Diagonals, Identity(m.Size).Horizontals));
            }
            if (m.Size == 2) {
                return SortEigenByNorm(EigenPairs2x2(m, compute_vectors: true));
            }
            if (!IsFinite(m)) {
                return (VectorHP.Invalid(m.Size), [.. Enumerable.Range(0, m.Size).Select(_ => VectorHP.Invalid(m.Size))]);
            }

            precision_level = precision_level >= 0 ? precision_level : 8 * m.Size;
            int n = m.Size, exponent = m.MaxExponent;
            (MatrixHP u, _, int[] perm_indexes) = PermutateDiagonal(ScaleB(m, -exponent));
            qdouble[] eigen_values = EigenValuesByQR(u, precision_level);
            VectorHP[] eigen_vectors = new VectorHP[n];

            for (int i = 0; i < n; i++) {
                qdouble eigen_val = eigen_values[i];
                qdouble nondiagonal_absmax = qdouble.Zero;
                for (int k = 0; k < n; k++) {
                    if (k != i) {
                        nondiagonal_absmax = qdouble.Max(nondiagonal_absmax, qdouble.Abs(u[k, i]), qdouble.Abs(u[i, k]));
                    }
                }

                qdouble eps = qdouble.Ldexp(nondiagonal_absmax, -74);
                MatrixHP g = DiagonalAdd(u, -eigen_val + eps).Inverse;
                VectorHP x;
                if (IsFinite(g)) {
                    x = VectorHP.Fill(n, 0.125);
                    x[i] = qdouble.One;
                    x = x.Normal;

                    qdouble residual = (u * x - eigen_val * x).Norm;
                    for (int iter = 0; iter < precision_level; iter++) {
                        VectorHP next = (g * x).Normal;
                        qdouble next_residual = (u * next - eigen_val * next).Norm;
                        if (qdouble.ILogB(residual) < -196 && next_residual >= residual) {
                            break;
                        }
                        x = next;
                        residual = next_residual;
                    }
                }
                else {
                    x = VectorHP.Zero(n);
                    x[i] = qdouble.One;
                }

                eigen_vectors[i] = x[perm_indexes];
            }

            return SortEigenByNorm((VectorHP.ScaleB(eigen_values, exponent), eigen_vectors));
        }

        private static qdouble[] EigenValuesByQR(MatrixHP m, int precision_level) {
            qdouble[] values = new qdouble[m.Size];
            MatrixHP d = m;
            int iterations = 0;

            while (d.Size > 2) {
                // A negligible last row below the diagonal decouples the last eigenvalue.
                if (d[^1, ..^1].MaxExponent <= -204) {
                    values[d.Size - 1] = d[^1, ^1];
                    d = d[..^1, ..^1];
                    continue;
                }
                if (iterations > precision_level) {
                    d.Diagonals.CopyTo(values, 0);
                    return values;
                }

                qdouble shift = EigenValues2x2(d[^2.., ^2..])[1];
                if (qdouble.IsFinite(shift)) {
                    (MatrixHP q, MatrixHP r) = QR(DiagonalAdd(d, -shift));
                    d = DiagonalAdd(r * q, shift);
                }
                else {
                    (MatrixHP q, MatrixHP r) = QR(d);
                    d = r * q;
                }
                iterations++;
            }

            EigenValues2x2(d).CopyTo(values, 0);
            return values;
        }

        private static qdouble[] EigenValues2x2(MatrixHP m) {
            return EigenPairs2x2(m, compute_vectors: false).eigen_values;
        }

        private static (qdouble[] eigen_values, VectorHP[] eigen_vectors) EigenPairs2x2(MatrixHP m, bool compute_vectors) {
            Debug.Assert(m.Size == 2);

            if (!IsFinite(m)) {
                return ([qdouble.NaN, qdouble.NaN], compute_vectors ? [VectorHP.Invalid(2), VectorHP.Invalid(2)] : []);
            }
            if (IsDiagonal(m)) {
                return (m.Diagonals, compute_vectors ? [(1, 0), (0, 1)] : []);
            }

            int exponent = m.MaxExponent;
            MatrixHP scaled = ScaleB(m, -exponent);
            qdouble a = scaled[0, 0], d = scaled[1, 1];
            qdouble b = scaled[0, 1], c = scaled[1, 0];
            qdouble half_diff = qdouble.Ldexp(a - d, -1);
            qdouble product = b * c;
            qdouble root = qdouble.Sqrt(half_diff * half_diff + product);

            // Form the larger offset first so the smaller one avoids cancellation.
            qdouble offset = half_diff + qdouble.CopySign(root, half_diff);
            qdouble correction = qdouble.IsZero(offset) ? qdouble.Zero : product / offset;
            qdouble[] eigenvalues = [qdouble.Ldexp(a + correction, exponent), qdouble.Ldexp(d - correction, exponent)];
            if (!compute_vectors) {
                return (eigenvalues, []);
            }

            VectorHP VectorForOffsets(qdouble from_a, qdouble from_d) {
                VectorHP upper = new(b, from_a), lower = new(from_d, c);
                return (upper.MaxExponent >= lower.MaxExponent ? upper : lower).Normal;
            }

            return (eigenvalues, [VectorForOffsets(correction, offset), VectorForOffsets(-offset, -correction)]);
        }

        private static qdouble[] SortEigenByNorm(qdouble[] eigen_values) {
            qdouble[] eigen_values_sorted = [.. eigen_values.OrderByDescending(qdouble.Abs)];

            return eigen_values_sorted;
        }

        private static (qdouble[] eigen_values, VectorHP[] eigen_vectors) SortEigenByNorm((qdouble[] eigen_values, VectorHP[] eigen_vectors) eigens) {
            Debug.Assert(eigens.eigen_values.Length == eigens.eigen_vectors.Length);

            IOrderedEnumerable<(qdouble val, VectorHP vec)> eigens_sorted =
                eigens.eigen_values.Zip(eigens.eigen_vectors).OrderByDescending(item => qdouble.Abs(item.First));

            qdouble[] eigen_values_sorted = [.. eigens_sorted.Select(item => item.val)];
            VectorHP[] eigen_vectors_sorted = [.. eigens_sorted.Select(item => item.vec)];

            return (eigen_values_sorted, eigen_vectors_sorted);
        }

        private static (MatrixHP matrix, int[] indexes, int[] indexes_invert) PermutateDiagonal(MatrixHP m) {
            Debug.Assert(IsSquare(m));

            int n = m.Size;

            VectorHP rates = VectorHP.Zero(n);

            for (int i = 0; i < n; i++) {
                qdouble diagonal = m[i, i];

                VectorHP nondigonal = VectorHP.Concat(m[i, ..i], m[i, (i + 1)..]);

                qdouble nondigonal_norm = nondigonal.Norm;

                qdouble rate = qdouble.Abs(diagonal) / (nondigonal_norm + qdouble.Epsilon);

                rates[i] = rate;
            }

            int[] indexes = [.. rates.Select(item => (item.index, item.val)).OrderBy(item => item.val).Select(item => item.index)];

            MatrixHP m_perm = m[indexes, indexes];

            int[] indexes_invert = new int[n];

            for (int i = 0; i < n; i++) {
                indexes_invert[indexes[i]] = i;
            }

            return (m_perm, indexes, indexes_invert);
        }
    }
}
