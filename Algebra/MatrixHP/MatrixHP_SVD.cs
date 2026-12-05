using DoubleDouble;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Computes the singular value decomposition.</summary>
        public static (MatrixHP u, VectorHP s, MatrixHP v) SVD(MatrixHP m) {
            double eps = double.ScaleB(1d, -200);

            if (m.Rows < m.Columns) {
                (MatrixHP ut, VectorHP st, MatrixHP vt) = SVD(m.T);
                return (vt, st, ut);
            }

            int row = m.Rows, col = m.Columns;
            if (!IsFinite(m)) {
                return (Invalid(row), VectorHP.Invalid(col), Invalid(col));
            }
            if (IsZero(m)) {
                return (Identity(row), VectorHP.Zero(col), Identity(col));
            }

            int exponent = m.MaxExponent;
            List<VectorHP> us = [.. ScaleB(m, -exponent).Verticals], vs = [.. Identity(col).Verticals];
            qdouble[] sqnorms = [.. us.Select(u => u.SquareNorm)];

            // One-sided Jacobi rotations orthogonalize the columns.
            for (long iter = 0, max_iter = 8L * col; iter < max_iter; iter++) {
                bool converged = true;

                for (int i = 0; i < col - 1; i++) {
                    for (int j = i + 1; j < col; j++) {
                        VectorHP ui = us[i], uj = us[j];
                        qdouble dot_ii = sqnorms[i], dot_jj = sqnorms[j], dot_ij = VectorHP.Dot(ui, uj);

                        if (qdouble.Abs(dot_ij) <= eps * qdouble.Sqrt(dot_ii) * qdouble.Sqrt(dot_jj)) {
                            continue;
                        }

                        qdouble diff = qdouble.Ldexp(dot_jj - dot_ii, -1);
                        qdouble t = dot_ij / (qdouble.Abs(diff) + qdouble.Hypot(diff, dot_ij));
                        if (diff < 0d) {
                            t = -t;
                        }
                        qdouble cos = 1d / qdouble.Hypot(1d, t), sin = t * cos;

                        us[i] = cos * ui - sin * uj;
                        us[j] = sin * ui + cos * uj;
                        sqnorms[i] = us[i].SquareNorm;
                        sqnorms[j] = us[j].SquareNorm;

                        VectorHP vi = vs[i], vj = vs[j];
                        vs[i] = cos * vi - sin * vj;
                        vs[j] = sin * vi + cos * vj;
                        converged = false;
                    }
                }

                if (converged) {
                    break;
                }
            }

            qdouble[] sigmas = [.. us.Select(u => u.Norm)];
            int[] order = [.. Enumerable.Range(0, col).OrderByDescending(index => sigmas[index])];
            sigmas = [.. order.Select(index => sigmas[index])];
            us = [.. order.Select(index => us[index])];
            vs = [.. order.Select(index => vs[index])];

            // Discard singular values below the numerical rank threshold.
            qdouble rank_threshold = eps * sigmas[0];
            int rank = 0;
            for (; rank < col && sigmas[rank] > rank_threshold; rank++) {
                us[rank] /= sigmas[rank];
            }
            Array.Fill(sigmas, qdouble.Zero, rank, col - rank);
            us.RemoveRange(rank, col - rank);

            GramSchmidtMethod(us, row);

            MatrixHP u = HConcat(us.ToArray()), v = HConcat(vs.ToArray());
            VectorHP s = VectorHP.ScaleB(sigmas, exponent);
            return (u, s, v);
        }

        private static void GramSchmidtMethod(List<VectorHP> vs, int n) {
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
                VectorHP v = init_vecs.MinBy(u => {
                    qdouble sum = qdouble.Zero;
                    foreach (VectorHP basis in vs) {
                        qdouble t = VectorHP.Dot(u, basis);
                        sum += t * t;
                    }
                    return sum;
                });

                foreach (VectorHP basis in vs) {
                    v -= basis * VectorHP.Dot(v, basis) / basis.SquareNorm;
                }

                vs.Add(v.Normal);
            }
        }
    }
}
