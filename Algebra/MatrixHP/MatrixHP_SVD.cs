using DoubleDouble;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Algebra {
    /// <summary>行列クラス</summary>
    public partial class MatrixHP {
        /// <summary>特異値分解</summary>
        public static (MatrixHP u, VectorHP s, MatrixHP v) SVD(MatrixHP m) {
            const double eps = 1e-28d;

            if (m.Rows < m.Columns) {
                (MatrixHP ut, VectorHP st, MatrixHP vt) = SVD(m.T);

                return (vt, st, ut);
            }

            int row = m.Rows, col = m.Columns;

            Debug.Assert(row >= col);

            if (!IsFinite(m)) {
                return (Invalid(row), VectorHP.Invalid(col), Invalid(col));
            }
            if (IsZero(m)) {
                return (Identity(row), VectorHP.Zero(col), Identity(col));
            }

            int exponent = m.MaxExponent;

            List<VectorHP> us = [.. ScaleB(m, -exponent).Verticals], vs = [.. Identity(col).Verticals];
            qdouble[] sqnorms = [.. us.Select(u => u.SquareNorm)];

            // jacobi rotate cos, sin
            static (qdouble c, qdouble s) jacobi_coef(qdouble dot_ii, qdouble dot_ij, qdouble dot_jj) {
                (_, (dot_ii, dot_ij, dot_jj)) = qdouble.AdjustScale(0, (dot_ii, dot_ij, dot_jj));

                qdouble v = (dot_jj - dot_ii) / dot_ij;

                if (qdouble.Abs(v) < 1e6d) {
                    qdouble tau = qdouble.Ldexp(v, -1);
                    qdouble t = (tau >= 0d)
                        ? (+1d / (qdouble.Hypot(1d, tau) + tau))
                        : (-1d / (qdouble.Hypot(1d, tau) - tau));

                    qdouble c = 1d / qdouble.Hypot(1d, t);
                    qdouble s = t * c;

                    return (c, s);
                }
                else if (qdouble.Abs(v) < 1e32d) {
                    qdouble u = 1d / v, u2 = u * u;

                    qdouble c = 1d + u2 * (-0.5d + u2 * (1.375d + u2 * -4.3125d));
                    qdouble s = u * (1d + u2 * (-1.5d + u2 * (3.875d + u2 * -11.6875d)));

                    return (c, s);
                }
                else {
                    return (1d, 0d);
                }
            }

            qdouble error_sum_prev = qdouble.NaN;

            // one-side jacobi method
            for (long iter = 0, max_iter = 8L * col; iter < max_iter; iter++) {
                bool convergenced = true;

                qdouble error_sum = 0d;

                for (int i = 0; i < col - 1; i++) {
                    for (int j = i + 1; j < col; j++) {
                        VectorHP ui = us[i], uj = us[j];

                        qdouble dot_ii = sqnorms[i], dot_jj = sqnorms[j], dot_ij = VectorHP.Dot(ui, uj);

                        (qdouble cos, qdouble sin) = jacobi_coef(dot_ii, dot_ij, dot_jj);

                        qdouble error = qdouble.Abs(sin);
                        error_sum += error;

                        if (error < eps) {
                            continue;
                        }

                        us[i] = cos * ui - sin * uj;
                        us[j] = sin * ui + cos * uj;

                        sqnorms[i] = us[i].SquareNorm;
                        sqnorms[j] = us[j].SquareNorm;

                        VectorHP vi = vs[i], vj = vs[j];
                        vs[i] = cos * vi - sin * vj;
                        vs[j] = sin * vi + cos * vj;

                        convergenced = false;
                    }
                }

                if (convergenced || !qdouble.IsFinite(error_sum) || (iter > col && error_sum_prev <= error_sum)) {
                    break;
                }

                error_sum_prev = error_sum;
            }

            // determine eigen value
            qdouble[] sigmas = new qdouble[col];

            for (int i = 0; i < col; i++) {
                qdouble sigma = us[i].Norm;

                sigmas[i] = sigma;

                us[i] /= sigma;
            }

            // reorder by eigen value
            int[] order = [.. sigmas.Select((d, idx) => (d, idx))
                .OrderByDescending(item => qdouble.Abs(item.d))
                .Select(item => item.idx)];

            sigmas = [.. order.Select(idx => sigmas[idx])];
            us = [.. order.Select(idx => us[idx])];
            vs = [.. order.Select(idx => vs[idx])];

            // truncate near zero eigen
            for (int i = 0; i < sigmas.Length; i++) {
                if (qdouble.Abs(sigmas[i]) < eps) {
                    sigmas[i] = 0d;
                    us = us[..i];
                    break;
                }
            }

            // generate ortho vector
            GramSchmidtMethod(us);

            MatrixHP u = HConcat(us.ToArray()), v = HConcat(vs.ToArray());
            VectorHP s = VectorHP.ScaleB(sigmas, exponent);

            return (u, s, v);
        }

        private static void GramSchmidtMethod(List<VectorHP> vs) {
            int n = vs[0].Dim;

            for (int k = vs.Count - 1; k >= 0; k--) {
                if (VectorHP.IsFinite(vs[k]) && vs[k].Norm >= 0.75) {
                    break;
                }
                vs.RemoveAt(k);
            }

            if (vs.Count < 1) {
                vs.AddRange(Identity(n).Verticals);
                return;
            }

            List<VectorHP> init_vecs = [];
            for (int i = 0; i < n; i++) {
                VectorHP v = VectorHP.Zero(n);
                v[i] = 1;
                init_vecs.Add(v);
            }

            while (vs.Count < n) {
                VectorHP g = init_vecs.OrderBy(u => vs.Select(v => { qdouble t = VectorHP.Dot(u, v); return t * t; }).Sum()).First();

                VectorHP v = g;

                for (int i = 0; i < vs.Count; i++) {
                    v -= vs[i] * VectorHP.Dot(g, vs[i]) / vs[i].SquareNorm;
                }

                v = v.Normal;

                vs.Add(v);
            }
        }
    }
}
