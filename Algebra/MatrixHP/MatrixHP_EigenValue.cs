using DoubleDouble;
using System;
using System.Diagnostics;
using System.Linq;

namespace Algebra {
    /// <summary>行列クラス</summary>
    public partial class MatrixHP {
        /// <summary>固有値計算</summary>
        /// <param name="precision_level">精度(収束ループを回す回数)</param>
        public static qdouble[] EigenValues(MatrixHP m, int precision_level = -1) {
            if (!IsSquare(m) || m.Size < 1) {
                throw new ArgumentException("not square Matrix", nameof(m));
            }

            if (m.Size <= 1) {
                return [m[0, 0]];
            }
            if (m.Size == 2) {
                return SortEigenByNorm(EigenValues2x2(m));
            }

            precision_level = precision_level >= 0 ? precision_level : 8 * m.Size;

            int n = m.Size, notconverged = n;
            int exponent = m.MaxExponent;
            (MatrixHP u, _, _) = PermutateDiagonal(ScaleB(m, -exponent));

            VectorHP eigen_values = VectorHP.Fill(n, 1);
            VectorHP eigen_values_prev = eigen_values.Copy();

            VectorHP eigen_diffnorms = VectorHP.Fill(n, qdouble.PositiveInfinity);
            VectorHP eigen_diffnorms_prev = eigen_diffnorms.Copy();

            MatrixHP d = u;

            for (int iter_qr = 0; iter_qr <= precision_level; iter_qr++) {
                if (d.Size > 2) {
                    qdouble mu = EigenValues2x2(d[^2.., ^2..])[1];

                    if (qdouble.IsFinite(mu)) {
                        (MatrixHP q, MatrixHP r) = QR(DiagonalAdd(d, -mu));
                        d = DiagonalAdd(r * q, mu);
                    }
                    else {
                        (MatrixHP q, MatrixHP r) = QR(d);
                        d = r * q;
                    }

                    eigen_values[..d.Size] = d.Diagonals[..d.Size];
                }
                else {
                    eigen_values[..2] = EigenValues2x2(d);
                }

                for (int i = notconverged - 1; i >= 0; i--) {
                    qdouble eigen_diffnorm = qdouble.Abs(eigen_values[i] - eigen_values_prev[i]);
                    eigen_diffnorms[i] = eigen_diffnorm;
                }

                for (int i = notconverged - 1; i >= 0; i--) {
                    if (i >= 2 && iter_qr < precision_level) {
                        if (qdouble.ILogB(eigen_diffnorms[i]) > -196 || eigen_diffnorms_prev[i] > eigen_diffnorms[i]) {
                            break;
                        }
                    }

                    notconverged--;
                }

                if (notconverged <= 0) {
                    break;
                }

                if (d.Size > 2) {
                    VectorHP lower = d[^1, ..^1];
                    qdouble eigen = d[^1, ^1];

                    if (lower.MaxExponent < qdouble.ILogB(eigen) - 212L) {
                        d = d[..^1, ..^1];
                    }
                }

                eigen_values_prev[..notconverged] = eigen_values[..notconverged];
                eigen_diffnorms_prev[..notconverged] = eigen_diffnorms[..notconverged];
            }

            eigen_values = VectorHP.ScaleB(eigen_values, exponent);

            return SortEigenByNorm(eigen_values);
        }

        /// <summary>固有値・固有ベクトル</summary>
        /// <param name="eigen_values">固有値</param>
        /// <param name="eigen_vectors">固有ベクトル</param>
        /// <param name="precision_level">精度(収束ループを回す回数)</param>
        public static (qdouble[] eigen_values, VectorHP[] eigen_vectors) EigenValueVectorHPs(MatrixHP m, int precision_level = -1) {
            if (!IsSquare(m) || m.Size < 1) {
                throw new ArgumentException("not square MatrixHP", nameof(m));
            }

            if (IsZero(m)) {
                return (VectorHP.Zero(m.Size), Identity(m.Size).Horizontals);
            }
            if (m.Size <= 1) {
                return ([m[0, 0]], [new VectorHP(1)]);
            }
            if (m.Size == 2) {
                return SortEigenByNorm(EigenValueVectorHPs2x2(m));
            }

            precision_level = precision_level >= 0 ? precision_level : 8 * m.Size;

            int n = m.Size, notconverged = n;
            int exponent = m.MaxExponent;
            (MatrixHP u, _, int[] perm_indexes) = PermutateDiagonal(ScaleB(m, -exponent));

            VectorHP eigen_values = VectorHP.Fill(n, 1);
            VectorHP eigen_values_prev = eigen_values.Copy();

            VectorHP eigen_diffnorms = VectorHP.Fill(n, qdouble.PositiveInfinity);
            VectorHP eigen_diffnorms_prev = eigen_diffnorms.Copy();

            VectorHP[] eigen_vectors = Identity(n).Horizontals;

            MatrixHP d = u;

            for (int iter_qr = 0; iter_qr <= precision_level; iter_qr++) {
                if (d.Size > 2) {
                    qdouble mu = EigenValues2x2(d[^2.., ^2..])[1];

                    if (qdouble.IsFinite(mu)) {
                        (MatrixHP q, MatrixHP r) = QR(DiagonalAdd(d, -mu));
                        d = DiagonalAdd(r * q, mu);
                    }
                    else {
                        (MatrixHP q, MatrixHP r) = QR(d);
                        d = r * q;
                    }

                    eigen_values[..d.Size] = d.Diagonals[..d.Size];
                }
                else {
                    eigen_values[..2] = EigenValues2x2(d);
                }

                for (int i = notconverged - 1; i >= 0; i--) {
                    qdouble eigen_diffnorm = qdouble.Abs(eigen_values[i] - eigen_values_prev[i]);
                    eigen_diffnorms[i] = eigen_diffnorm;
                }

                for (int i = notconverged - 1; i >= 0; i--) {
                    if (i >= 2 && iter_qr < precision_level) {
                        if (qdouble.ILogB(eigen_diffnorms[i]) > -196 || eigen_diffnorms_prev[i] > eigen_diffnorms[i]) {
                            break;
                        }
                    }

                    qdouble eigen_val = eigen_values[i];

                    VectorHP v = u[.., i], h = u[i, ..];
                    qdouble nondiagonal_absmax = 0d;
                    for (int k = 0; k < v.Dim; k++) {
                        if (k == i) {
                            continue;
                        }

                        nondiagonal_absmax =
                            qdouble.Max(nondiagonal_absmax, qdouble.Abs(v[k]), qdouble.Abs(h[k]));
                    }

                    qdouble eps = qdouble.Ldexp(nondiagonal_absmax, -74);

                    MatrixHP g = DiagonalAdd(u, -eigen_val + eps).Inverse;

                    VectorHP x;

                    if (IsFinite(g)) {
                        qdouble norm, norm_prev = qdouble.NaN;
                        x = VectorHP.Fill(n, 0.125);
                        x[i] = qdouble.One;

                        for (int iter_vector = 0; iter_vector < precision_level; iter_vector++) {
                            x = (g * x).Normal;

                            norm = (u * x - eigen_val * x).Norm;

                            if (qdouble.ILogB(norm) < -53 && norm >= norm_prev) {
                                break;
                            }

                            norm_prev = norm;
                        }
                    }
                    else {
                        x = VectorHP.Zero(n);
                        x[i] = 1d;
                    }

                    eigen_vectors[i] = x[perm_indexes];
                    notconverged--;
                }

                if (notconverged <= 0) {
                    break;
                }

                if (d.Size > 2) {
                    VectorHP lower = d[^1, ..^1];
                    qdouble eigen = d[^1, ^1];

                    if (lower.MaxExponent < qdouble.ILogB(eigen) - 212L) {
                        d = d[..^1, ..^1];
                    }
                }

                eigen_values_prev[..notconverged] = eigen_values[..notconverged];
                eigen_diffnorms_prev[..notconverged] = eigen_diffnorms[..notconverged];
            }

            eigen_values = VectorHP.ScaleB(eigen_values, exponent);

            return SortEigenByNorm((eigen_values, eigen_vectors));
        }

        private static qdouble[] EigenValues2x2(MatrixHP m) {
            Debug.Assert(m.Size == 2);

            qdouble m00 = m[0, 0], m11 = m[1, 1];
            qdouble m01 = m[0, 1], m10 = m[1, 0];

            qdouble b = m00 + m11, c = m00 - m11;

            qdouble d = qdouble.Sqrt(c * c + 4d * m01 * m10);

            qdouble val0 = (b + d) * 0.5d;
            qdouble val1 = (b - d) * 0.5d;

            if (qdouble.Abs(val0 - m11) >= qdouble.Abs(val1 - m11)) {
                return [val0, val1];
            }
            else {
                return [val1, val0];
            }
        }

        private static (qdouble[] eigen_values, VectorHP[] eigen_vectors) EigenValueVectorHPs2x2(MatrixHP m) {
            Debug.Assert(m.Size == 2);

            qdouble m00 = m[0, 0], m11 = m[1, 1];
            qdouble m01 = m[0, 1], m10 = m[1, 0];

            long diagonal_scale = long.Max(qdouble.ILogB(m00), qdouble.ILogB(m11));
            long nondiagonal_scale = long.Max(qdouble.ILogB(m01), qdouble.ILogB(m10));

            if (diagonal_scale - nondiagonal_scale < 106L) {
                qdouble b = m00 + m11, c = m00 - m11;

                qdouble d = qdouble.Sqrt(c * c + 4d * m01 * m10);

                qdouble val0 = (b + d) * 0.5d;
                qdouble val1 = (b - d) * 0.5d;

                VectorHP vec0, vec1;
                if (qdouble.Abs(m10) > qdouble.Abs(m01)) {
                    vec0 = new VectorHP((c + d) / (2d * m10), 1d).Normal;
                    vec1 = new VectorHP((c - d) / (2d * m10), 1d).Normal;
                }
                else {
                    vec0 = new VectorHP(1d, (-c + d) / (2d * m01)).Normal;
                    vec1 = new VectorHP(1d, (-c - d) / (2d * m01)).Normal;
                }

                if (qdouble.Abs(val0 - m11) >= qdouble.Abs(val1 - m11)) {
                    return (new qdouble[] { val0, val1 }, new VectorHP[] { vec0, vec1 });
                }
                else {
                    return (new qdouble[] { val1, val0 }, new VectorHP[] { vec1, vec0 });
                }
            }
            else {
                if (m00 != m11) {
                    VectorHP vec0 = (1, 0);
                    VectorHP vec1 = new VectorHP(m01 / (m11 - m00), 1).Normal;

                    return (new qdouble[] { m00, m11 }, new VectorHP[] { vec0, vec1 });
                }
                else {
                    return (new qdouble[] { m00, m11 }, new VectorHP[] { (1, 0), (0, 1) });
                }
            }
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
