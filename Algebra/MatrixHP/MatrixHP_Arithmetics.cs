using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Applies unary plus.</summary>
        public static MatrixHP operator +(MatrixHP matrix) {
            return matrix.Copy();
        }

        /// <summary>Negates each element.</summary>
        public static MatrixHP operator -(MatrixHP matrix) {
            qdouble[,] ret = new qdouble[matrix.Rows, matrix.Columns], e = matrix.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = -e[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Adds two matrices.</summary>
        public static MatrixHP operator +(MatrixHP matrix1, MatrixHP matrix2) {
            if (matrix1.Shape != matrix2.Shape) {
                throw new ArgumentException("mismatch size", $"{nameof(matrix1)},{nameof(matrix2)}");
            }

            qdouble[,] ret = new qdouble[matrix1.Rows, matrix1.Columns], e1 = matrix1.e, e2 = matrix2.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = e1[i, j] + e2[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Subtracts one matrix from another.</summary>
        public static MatrixHP operator -(MatrixHP matrix1, MatrixHP matrix2) {
            if (matrix1.Shape != matrix2.Shape) {
                throw new ArgumentException("mismatch size", $"{nameof(matrix1)},{nameof(matrix2)}");
            }

            qdouble[,] ret = new qdouble[matrix1.Rows, matrix1.Columns], e1 = matrix1.e, e2 = matrix2.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = e1[i, j] - e2[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Multiplies two matrices element by element.</summary>
        public static MatrixHP ElementwiseMul(MatrixHP matrix1, MatrixHP matrix2) {
            if (matrix1.Shape != matrix2.Shape) {
                throw new ArgumentException("mismatch size", $"{nameof(matrix1)},{nameof(matrix2)}");
            }

            qdouble[,] ret = new qdouble[matrix1.Rows, matrix1.Columns], e1 = matrix1.e, e2 = matrix2.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = e1[i, j] * e2[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Divides two matrices element by element.</summary>
        public static MatrixHP ElementwiseDiv(MatrixHP matrix1, MatrixHP matrix2) {
            if (matrix1.Shape != matrix2.Shape) {
                throw new ArgumentException("mismatch size", $"{nameof(matrix1)},{nameof(matrix2)}");
            }

            qdouble[,] ret = new qdouble[matrix1.Rows, matrix1.Columns], e1 = matrix1.e, e2 = matrix2.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = e1[i, j] / e2[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Multiplies two matrices.</summary>
        public static MatrixHP operator *(MatrixHP matrix1, MatrixHP matrix2) {
            if (matrix1.Columns != matrix2.Rows) {
                throw new ArgumentException($"mismatch {nameof(matrix1.Columns)} {nameof(matrix2.Rows)}", $"{nameof(matrix1)},{nameof(matrix2)}");
            }

            return new MatrixHP(MatrixProducts.MultiplyTransposed(matrix1.e, matrix2.T.e), cloning: false);
        }

        /// <summary>Multiplies a matrix by a column vector.</summary>
        public static VectorHP operator *(MatrixHP matrix, VectorHP vector) {
            if (matrix.Columns != vector.Dim) {
                throw new ArgumentException($"mismatch {nameof(matrix.Columns)} {nameof(vector.Dim)}", $"{nameof(matrix)},{nameof(vector)}");
            }

            return new VectorHP(MatrixProducts.Multiply(matrix.e, vector.v), cloning: false);
        }

        /// <summary>Multiplies a row vector by a matrix.</summary>
        public static VectorHP operator *(VectorHP vector, MatrixHP matrix) {
            if (vector.Dim != matrix.Rows) {
                throw new ArgumentException($"mismatch {nameof(vector.Dim)} {nameof(matrix.Rows)}", $"{nameof(vector)},{nameof(matrix)}");
            }

            return new VectorHP(MatrixProducts.Multiply(matrix.T.e, vector.v), cloning: false);
        }

        /// <summary>Adds a scalar to each matrix element.</summary>
        public static MatrixHP operator +(qdouble r, MatrixHP matrix) {
            qdouble[,] ret = new qdouble[matrix.Rows, matrix.Columns], e = matrix.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = r + e[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each matrix element.</summary>
        public static MatrixHP operator +(MatrixHP matrix, qdouble r) {
            return r + matrix;
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(qdouble r, MatrixHP matrix) {
            qdouble[,] ret = new qdouble[matrix.Rows, matrix.Columns], e = matrix.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = r - e[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(MatrixHP matrix, qdouble r) {
            return (-r) + matrix;
        }

        /// <summary>Multiplies each matrix element by a scalar.</summary>
        public static MatrixHP operator *(qdouble r, MatrixHP matrix) {
            qdouble[,] ret = new qdouble[matrix.Rows, matrix.Columns], e = matrix.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = r * e[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Multiplies each matrix element by a scalar.</summary>
        public static MatrixHP operator *(MatrixHP matrix, qdouble r) {
            return r * matrix;
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(qdouble r, MatrixHP matrix) {
            qdouble[,] ret = new qdouble[matrix.Rows, matrix.Columns], e = matrix.e;

            for (int i = 0; i < ret.GetLength(0); i++) {
                for (int j = 0; j < ret.GetLength(1); j++) {
                    ret[i, j] = r / e[i, j];
                }
            }

            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(MatrixHP matrix, qdouble r) {
            qdouble[,] ret = new qdouble[matrix.Rows, matrix.Columns];
            for (int i = 0; i < matrix.Rows; i++) {
                for (int j = 0; j < matrix.Columns; j++) {
                    ret[i, j] = matrix.e[i, j] / r;
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(ddouble r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r + e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(MatrixHP matrix, ddouble r) => r + matrix;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(ddouble r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r - e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(MatrixHP matrix, ddouble r) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = e[i, j] - r;
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(ddouble r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r * e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(MatrixHP matrix, ddouble r) => r * matrix;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(ddouble r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r / e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(MatrixHP matrix, ddouble r) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = e[i, j] / r;
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(double r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r + e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(MatrixHP matrix, double r) => r + matrix;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(double r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r - e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(MatrixHP matrix, double r) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = e[i, j] - r;
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(double r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r * e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(MatrixHP matrix, double r) => r * matrix;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(double r, MatrixHP matrix) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = r / e[i, j];
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(MatrixHP matrix, double r) {
            int rows = matrix.Rows, columns = matrix.Columns;
            qdouble[,] ret = new qdouble[rows, columns], e = matrix.e;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < columns; j++) {
                    ret[i, j] = e[i, j] / r;
                }
            }
            return new MatrixHP(ret, cloning: false);
        }

        // Route 64-bit integers through an exact conversion, including values beyond the precision of double.
        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(long r, MatrixHP matrix) => (ddouble)r + matrix;

        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(MatrixHP matrix, long r) => matrix + (ddouble)r;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(long r, MatrixHP matrix) => (ddouble)r - matrix;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(MatrixHP matrix, long r) => matrix - (ddouble)r;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(long r, MatrixHP matrix) => (ddouble)r * matrix;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(MatrixHP matrix, long r) => matrix * (ddouble)r;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(long r, MatrixHP matrix) => (ddouble)r / matrix;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(MatrixHP matrix, long r) => matrix / (ddouble)r;

        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(ulong r, MatrixHP matrix) => (ddouble)r + matrix;

        /// <summary>Adds a scalar to each element.</summary>
        public static MatrixHP operator +(MatrixHP matrix, ulong r) => matrix + (ddouble)r;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(ulong r, MatrixHP matrix) => (ddouble)r - matrix;

        /// <summary>Computes an element-wise difference with a scalar.</summary>
        public static MatrixHP operator -(MatrixHP matrix, ulong r) => matrix - (ddouble)r;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(ulong r, MatrixHP matrix) => (ddouble)r * matrix;

        /// <summary>Multiplies each element by a scalar.</summary>
        public static MatrixHP operator *(MatrixHP matrix, ulong r) => matrix * (ddouble)r;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(ulong r, MatrixHP matrix) => (ddouble)r / matrix;

        /// <summary>Computes an element-wise quotient with a scalar.</summary>
        public static MatrixHP operator /(MatrixHP matrix, ulong r) => matrix / (ddouble)r;

        public static MatrixHP DiagonalAdd(MatrixHP matrix, qdouble r) {
            int n = int.Min(matrix.Rows, matrix.Columns);

            MatrixHP ret = matrix.Copy();

            for (int i = 0; i < n; i++) {
                ret[i, i] += r;
            }

            return ret;
        }

        /// <summary>Determines whether two matrices are equal.</summary>
        public static bool operator ==(MatrixHP matrix1, MatrixHP matrix2) {
            if (ReferenceEquals(matrix1, matrix2)) {
                return true;
            }
            if (matrix1 is null || matrix2 is null) {
                return false;
            }

            if (matrix1.Shape != matrix2.Shape) {
                return false;
            }

            for (int i = 0; i < matrix1.Rows; i++) {
                for (int j = 0; j < matrix2.Columns; j++) {
                    if (matrix1.e[i, j] != matrix2.e[i, j]) {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Determines whether two matrices are unequal.</summary>
        public static bool operator !=(MatrixHP matrix1, MatrixHP matrix2) {
            return !(matrix1 == matrix2);
        }
    }
}
