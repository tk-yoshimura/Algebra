using DoubleDouble;

namespace Algebra {
    public partial class MatrixHP {
        private static class MatrixProducts {
            internal static qdouble[,] MultiplyTransposed(qdouble[,] left, qdouble[,] rightTransposed) {
                int rows = left.GetLength(0), columns = rightTransposed.GetLength(0), shared = left.GetLength(1);
                qdouble[,] result = new qdouble[rows, columns];
                for (int i = 0; i < rows; i++) {
                    for (int j = 0; j < columns; j++) {
                        qdouble sum = qdouble.Zero;
                        for (int k = 0; k < shared; k++) {
                            sum += left[i, k] * rightTransposed[j, k];
                        }
                        result[i, j] = sum;
                    }
                }
                return result;
            }

            internal static qdouble[] Multiply(qdouble[,] matrix, qdouble[] vector) {
                int rows = matrix.GetLength(0), columns = matrix.GetLength(1);
                qdouble[] result = new qdouble[rows];
                for (int i = 0; i < rows; i++) {
                    qdouble sum = qdouble.Zero;
                    for (int j = 0; j < columns; j++) {
                        sum += matrix[i, j] * vector[j];
                    }
                    result[i] = sum;
                }
                return result;
            }
        }
    }
}
