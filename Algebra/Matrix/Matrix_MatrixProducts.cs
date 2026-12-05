using DoubleDouble;

namespace Algebra {
    public partial class Matrix {
        private static class MatrixProducts {
            internal static ddouble[,] MultiplyTransposed(ddouble[,] left, ddouble[,] rightTransposed) {
                int rows = left.GetLength(0), columns = rightTransposed.GetLength(0), shared = left.GetLength(1);
                ddouble[,] result = new ddouble[rows, columns];
                for (int i = 0; i < rows; i++) {
                    for (int j = 0; j < columns; j++) {
                        ddouble sum = ddouble.Zero;
                        for (int k = 0; k < shared; k++) {
                            sum += left[i, k] * rightTransposed[j, k];
                        }
                        result[i, j] = sum;
                    }
                }
                return result;
            }

            internal static ddouble[] Multiply(ddouble[,] matrix, ddouble[] vector) {
                int rows = matrix.GetLength(0), columns = matrix.GetLength(1);
                ddouble[] result = new ddouble[rows];
                for (int i = 0; i < rows; i++) {
                    ddouble sum = ddouble.Zero;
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
