using DoubleDouble;

namespace Algebra {
    public partial class Matrix {
        private static class MatrixBuffer {
            internal static ddouble[,] Transpose(ddouble[,] matrix) {
                int rows = matrix.GetLength(0), columns = matrix.GetLength(1);
                ddouble[,] result = new ddouble[columns, rows];
                for (int i = 0; i < rows; i++) {
                    for (int j = 0; j < columns; j++) {
                        result[j, i] = matrix[i, j];
                    }
                }
                return result;
            }

            internal static ddouble[,] Identity(int size) {
                ddouble[,] result = new ddouble[size, size];
                for (int i = 0; i < size; i++) {
                    result[i, i] = ddouble.One;
                }
                return result;
            }
        }
    }
}
