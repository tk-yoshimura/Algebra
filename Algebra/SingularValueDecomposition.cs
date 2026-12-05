using System;
using System.Linq;
using System.Numerics;

namespace Algebra {
    internal static class SingularValueDecomposition {
        // The caller supplies scaled columns that can be rotated in place.
        internal static (T[][] u, T[] s, T[][] v) Compute<T>(T[][] columns, int rows, T tolerance, long max_sweep)
            where T : INumber<T>, IRootFunctions<T> {
            int count = columns.Length;
            T[][] right = new T[count][];
            T[] squares = new T[count], norms = new T[count];

            for (int i = 0; i < count; i++) {
                right[i] = UnitColumn<T>(count, i);
                squares[i] = Dot(columns[i], columns[i]);
                norms[i] = T.Sqrt(squares[i]);
            }
            T half = T.One / (T.One + T.One);

            // One-sided Jacobi rotations orthogonalize the columns.
            for (long sweep = 0; sweep < max_sweep; sweep++) {
                bool converged = true;
                for (int i = 0; i < count - 1; i++) {
                    for (int j = i + 1; j < count; j++) {
                        T[] a = columns[i], b = columns[j];
                        T product = Dot(a, b);
                        if (T.Abs(product) <= tolerance * norms[i] * norms[j]) {
                            continue;
                        }

                        T difference = (squares[j] - squares[i]) * half;
                        T t = product / (T.Abs(difference) + T.Hypot(difference, product));
                        if (difference < T.Zero) {
                            t = -t;
                        }
                        T cosine = T.One / T.Hypot(T.One, t), sine = t * cosine;

                        Rotate(a, b, cosine, sine);
                        Rotate(right[i], right[j], cosine, sine);
                        squares[i] = Dot(a, a);
                        squares[j] = Dot(b, b);
                        norms[i] = T.Sqrt(squares[i]);
                        norms[j] = T.Sqrt(squares[j]);
                        converged = false;
                    }
                }
                if (converged) {
                    break;
                }
            }

            int[] order = [.. Enumerable.Range(0, count).OrderByDescending(i => norms[i])];
            T[] singularValues = new T[count];
            T[][] left = new T[rows][], sortedRight = new T[count][];
            T rankThreshold = tolerance * norms[order[0]];
            int rank = 0;
            for (int i = 0; i < count; i++) {
                int index = order[i];
                sortedRight[i] = right[index];
                T sigma = norms[index];
                if (sigma <= rankThreshold) {
                    singularValues[i] = T.Zero;
                    continue;
                }

                singularValues[i] = sigma;
                left[i] = columns[index];
                Divide(left[i], sigma);
                rank++;
            }

            CompleteOrthonormalBasis(left, rank);
            return (left, singularValues, sortedRight);
        }

        private static void CompleteOrthonormalBasis<T>(T[][] basis, int rank)
            where T : INumber<T>, IRootFunctions<T> {
            int size = basis.Length;
            for (int i = rank; i < size; i++) {
                int axis = Enumerable.Range(0, size).MinBy(k => {
                    T projection = T.Zero;
                    for (int j = 0; j < i; j++) {
                        T component = basis[j][k];
                        projection += component * component;
                    }
                    return projection;
                });

                T[] column = UnitColumn<T>(size, axis);
                for (int j = 0; j < i; j++) {
                    T[] previous = basis[j];
                    T projection = Dot(column, previous) / Dot(previous, previous);
                    for (int k = 0; k < size; k++) {
                        column[k] -= projection * previous[k];
                    }
                }
                Divide(column, T.Sqrt(Dot(column, column)));
                basis[i] = column;
            }
        }

        private static T[] UnitColumn<T>(int size, int axis) where T : INumber<T> {
            T[] column = new T[size];
            Array.Fill(column, T.Zero);
            column[axis] = T.One;
            return column;
        }

        private static T Dot<T>(T[] a, T[] b) where T : INumber<T> {
            T sum = T.Zero;
            for (int i = 0; i < a.Length; i++) {
                sum += a[i] * b[i];
            }
            return sum;
        }

        private static void Rotate<T>(T[] a, T[] b, T cosine, T sine) where T : INumber<T> {
            for (int i = 0; i < a.Length; i++) {
                T x = a[i], y = b[i];
                a[i] = cosine * x - sine * y;
                b[i] = sine * x + cosine * y;
            }
        }

        private static void Divide<T>(T[] column, T divisor) where T : INumber<T> {
            for (int i = 0; i < column.Length; i++) {
                column[i] /= divisor;
            }
        }
    }
}
