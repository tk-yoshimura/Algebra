using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator MatrixHP((Func<qdouble, qdouble> func, MatrixHP arg) sel) {
            return Func(sel.func, sel.arg);
        }

        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator MatrixHP((Func<qdouble, qdouble, qdouble> func, (MatrixHP matrix1, MatrixHP matrix2) args) sel) {
            return Func(sel.func, sel.args.matrix1, sel.args.matrix2);
        }

        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator MatrixHP((Func<qdouble, qdouble, qdouble, qdouble> func, (MatrixHP matrix1, MatrixHP matrix2, MatrixHP matrix3) args) sel) {
            return Func(sel.func, sel.args.matrix1, sel.args.matrix2, sel.args.matrix3);
        }

        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator MatrixHP((Func<qdouble, qdouble, qdouble, qdouble, qdouble> func, (MatrixHP matrix1, MatrixHP matrix2, MatrixHP matrix3, MatrixHP matrix4) args) sel) {
            return Func(sel.func, sel.args.matrix1, sel.args.matrix2, sel.args.matrix3, sel.args.matrix4);
        }

        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator MatrixHP((Func<qdouble, qdouble, qdouble> func, VectorHP vector_row, VectorHP vector_column) sel) {
            return Map(sel.func, sel.vector_row, sel.vector_column);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static MatrixHP Func(Func<qdouble, qdouble> f, MatrixHP matrix) {
            qdouble[,] x = matrix.e, v = new qdouble[matrix.Rows, matrix.Columns];

            for (int i = 0; i < v.GetLength(0); i++) {
                for (int j = 0; j < v.GetLength(1); j++) {
                    v[i, j] = f(x[i, j]);
                }
            }

            return new MatrixHP(v, cloning: false);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static MatrixHP Func(Func<qdouble, qdouble, qdouble> f, MatrixHP matrix1, MatrixHP matrix2) {
            if (matrix1.Shape != matrix2.Shape) {
                throw new ArgumentException("mismatch size", $"{nameof(matrix1)},{nameof(matrix2)}");
            }

            qdouble[,] x = matrix1.e, y = matrix2.e, v = new qdouble[matrix1.Rows, matrix1.Columns];

            for (int i = 0; i < v.GetLength(0); i++) {
                for (int j = 0; j < v.GetLength(1); j++) {
                    v[i, j] = f(x[i, j], y[i, j]);
                }
            }

            return new MatrixHP(v, cloning: false);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static MatrixHP Func(Func<qdouble, qdouble, qdouble, qdouble> f, MatrixHP matrix1, MatrixHP matrix2, MatrixHP matrix3) {
            if (matrix1.Shape != matrix2.Shape || matrix1.Shape != matrix3.Shape) {
                throw new ArgumentException("mismatch size", $"{nameof(matrix1)},{nameof(matrix2)},{nameof(matrix3)}");
            }

            qdouble[,] x = matrix1.e, y = matrix2.e, z = matrix3.e, v = new qdouble[matrix1.Rows, matrix1.Columns];

            for (int i = 0; i < v.GetLength(0); i++) {
                for (int j = 0; j < v.GetLength(1); j++) {
                    v[i, j] = f(x[i, j], y[i, j], z[i, j]);
                }
            }

            return new MatrixHP(v, cloning: false);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static MatrixHP Func(Func<qdouble, qdouble, qdouble, qdouble, qdouble> f, MatrixHP matrix1, MatrixHP matrix2, MatrixHP matrix3, MatrixHP matrix4) {
            if (matrix1.Shape != matrix2.Shape || matrix1.Shape != matrix3.Shape || matrix1.Shape != matrix4.Shape) {
                throw new ArgumentException("mismatch size", $"{nameof(matrix1)},{nameof(matrix2)},{nameof(matrix3)},{nameof(matrix4)}");
            }

            qdouble[,] x = matrix1.e, y = matrix2.e, z = matrix3.e, w = matrix4.e, v = new qdouble[matrix1.Rows, matrix1.Columns];

            for (int i = 0; i < v.GetLength(0); i++) {
                for (int j = 0; j < v.GetLength(1); j++) {
                    v[i, j] = f(x[i, j], y[i, j], z[i, j], w[i, j]);
                }
            }

            return new MatrixHP(v, cloning: false);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static MatrixHP Map(Func<qdouble, qdouble, qdouble> f, VectorHP vector_row, VectorHP vector_column) {
            qdouble[] row = vector_row.v, col = vector_column.v;
            qdouble[,] v = new qdouble[row.Length, col.Length];

            for (int i = 0; i < v.GetLength(0); i++) {
                for (int j = 0; j < v.GetLength(1); j++) {
                    v[i, j] = f(row[i], col[j]);
                }
            }

            return new MatrixHP(v, cloning: false);
        }
    }
}
