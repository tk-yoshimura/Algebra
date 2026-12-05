using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Computes the singular value decomposition.</summary>
        public static (MatrixHP u, VectorHP s, MatrixHP v) SVD(MatrixHP m) {
            if (m.Rows < m.Columns) {
                (MatrixHP ut, VectorHP st, MatrixHP vt) = SVD(m.T);
                return (vt, st, ut);
            }

            int rows = m.Rows, columns = m.Columns;
            if (!IsFinite(m)) {
                return (Invalid(rows), VectorHP.Invalid(columns), Invalid(columns));
            }
            if (IsZero(m)) {
                return (Identity(rows), VectorHP.Zero(columns), Identity(columns));
            }

            int exponent = m.MaxExponent;
            qdouble[][] scaledColumns = Array.ConvertAll(ScaleB(m, -exponent).Verticals, column => column.v);
            var (left, singularValues, right) = SingularValueDecomposition.Compute(
                scaledColumns, rows, (qdouble)double.ScaleB(1d, -200), max_sweep: 8L * columns);

            MatrixHP u = HConcat(Array.ConvertAll(left, column => new VectorHP(column, cloning: false)));
            MatrixHP v = HConcat(Array.ConvertAll(right, column => new VectorHP(column, cloning: false)));
            VectorHP s = VectorHP.ScaleB(singularValues, exponent);
            return (u, s, v);
        }
    }
}
