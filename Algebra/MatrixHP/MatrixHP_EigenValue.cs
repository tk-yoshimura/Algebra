using DoubleDouble;
using System;
using System.Linq;

namespace Algebra {
    /// <summary>Represents a matrix.</summary>
    public partial class MatrixHP {
        /// <summary>Computes the eigenvalues.</summary>
        /// <param name="m">The square matrix.</param>
        /// <param name="precision_level">The iteration limit for convergence.</param>
        public static qdouble[] EigenValues(MatrixHP m, int precision_level = -1) {
            return Eigenpairs(m, precision_level, computeVectors: false).eigen_values;
        }

        /// <summary>Computes the eigenvalues and eigenvectors.</summary>
        /// <param name="m">The square matrix.</param>
        /// <param name="precision_level">The iteration limit for convergence.</param>
        /// <returns>The eigenvalues and corresponding eigenvectors, ordered by descending eigenvalue magnitude.</returns>
        public static (qdouble[] eigen_values, VectorHP[] eigen_vectors) EigenValueVectorHPs(MatrixHP m, int precision_level = -1) {
            return Eigenpairs(m, precision_level, computeVectors: true);
        }

        private static (qdouble[] eigen_values, VectorHP[] eigen_vectors) Eigenpairs(MatrixHP m, int precisionLevel, bool computeVectors) {
            if (!IsSquare(m) || m.Size < 1) {
                throw new ArgumentException("not square matrix", nameof(m));
            }

            int size = m.Size;
            qdouble[] values;
            VectorHP[] vectors;
            if (IsDiagonal(m)) {
                values = m.Diagonals;
                vectors = computeVectors ? Identity(size).Horizontals : [];
            }
            else if (!IsFinite(m)) {
                values = VectorHP.Invalid(size);
                vectors = computeVectors ? [.. Enumerable.Range(0, size).Select(_ => VectorHP.Invalid(size))] : [];
            }
            else {
                int exponent = m.MaxExponent;
                MatrixHP scaled = ScaleB(m, -exponent);
                int iterations = precisionLevel >= 0 ? precisionLevel : 8 * size;
                var (scaledValues, columns) = EigenDecomposition.Compute(scaled.e, iterations,
                    deflationTolerance: (qdouble)double.ScaleB(1d, -203),
                    residualTolerance: (qdouble)double.ScaleB(1d, -196),
                    epsilon: qdouble.Epsilon,
                    invert: computeVectors ? static matrix => Invert(new MatrixHP(matrix, cloning: false)).e : null);
                values = Array.ConvertAll(scaledValues, value => qdouble.Ldexp(value, exponent));
                vectors = Array.ConvertAll(columns, column => new VectorHP(column, cloning: false));
            }

            int[] order = EigenDecomposition.DescendingMagnitude(values);
            return (Array.ConvertAll(order, index => values[index]),
                computeVectors ? Array.ConvertAll(order, index => vectors[index]) : []);
        }
    }
}
