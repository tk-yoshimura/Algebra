using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class Matrix {
        /// <summary>Computes the singular value decomposition.</summary>
        public static (Matrix u, Vector s, Matrix v) SVD(Matrix m) {
            if (m.Rows < m.Columns) {
                (Matrix ut, Vector st, Matrix vt) = SVD(m.T);
                return (vt, st, ut);
            }

            int rows = m.Rows, columns = m.Columns;
            if (!IsFinite(m)) {
                return (Invalid(rows), Vector.Invalid(columns), Invalid(columns));
            }
            if (IsZero(m)) {
                return (Identity(rows), Vector.Zero(columns), Identity(columns));
            }

            int exponent = m.MaxExponent;
            ddouble[][] scaledColumns = Array.ConvertAll(ScaleB(m, -exponent).Verticals, column => column.v);
            var (left, singularValues, right) = SingularValueDecomposition.Compute(
                scaledColumns, rows, (ddouble)1e-28d, max_sweep: 4L * columns);

            Matrix u = HConcat(Array.ConvertAll(left, column => new Vector(column, cloning: false)));
            Matrix v = HConcat(Array.ConvertAll(right, column => new Vector(column, cloning: false)));
            Vector s = Vector.ScaleB(singularValues, exponent);
            return (u, s, v);
        }
    }
}
