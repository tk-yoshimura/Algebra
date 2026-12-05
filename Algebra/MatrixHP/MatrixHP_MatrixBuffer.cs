using DoubleDouble;

namespace Algebra {
    public partial class MatrixHP {
        private static class MatrixBuffer {
            internal static qdouble[,] Transpose(qdouble[,] matrix) {
                int rows = matrix.GetLength(0), columns = matrix.GetLength(1);
                qdouble[,] result = new qdouble[columns, rows];
                for (int i = 0; i < rows; i++) {
                    for (int j = 0; j < columns; j++) {
                        result[j, i] = matrix[i, j];
                    }
                }
                return result;
            }

            internal static qdouble[,] Identity(int size) {
                qdouble[,] result = new qdouble[size, size];
                for (int i = 0; i < size; i++) {
                    for (int j = 0; j < size; j++) {
                        result[i, j] = i == j ? qdouble.One : qdouble.Zero;
                    }
                }
                return result;
            }
        }
    }
}
