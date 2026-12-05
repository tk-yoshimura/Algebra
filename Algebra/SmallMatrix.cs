using System.Numerics;

namespace Algebra {
    internal static class SmallMatrix {
        internal static T Det2x2<T>(T[,] m) where T : INumber<T> {
            return m[0, 0] * m[1, 1] - m[0, 1] * m[1, 0];
        }

        internal static T Det3x3<T>(T[,] m) where T : INumber<T> {
            return m[0, 0] * (m[1, 1] * m[2, 2] - m[2, 1] * m[1, 2])
                 + m[1, 0] * (m[2, 1] * m[0, 2] - m[0, 1] * m[2, 2])
                 + m[2, 0] * (m[0, 1] * m[1, 2] - m[1, 1] * m[0, 2]);
        }

        internal static T[,] Adjugate2x2<T>(T[,] m) where T : INumber<T> {
            return new T[,] { { m[1, 1], -m[0, 1] }, { -m[1, 0], m[0, 0] } };
        }

        internal static T[,] Adjugate3x3<T>(T[,] m) where T : INumber<T> {
            return new T[,] {
                { m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1], m[0, 2] * m[2, 1] - m[0, 1] * m[2, 2], m[0, 1] * m[1, 2] - m[0, 2] * m[1, 1] },
                { m[1, 2] * m[2, 0] - m[1, 0] * m[2, 2], m[0, 0] * m[2, 2] - m[0, 2] * m[2, 0], m[0, 2] * m[1, 0] - m[0, 0] * m[1, 2] },
                { m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0], m[0, 1] * m[2, 0] - m[0, 0] * m[2, 1], m[0, 0] * m[1, 1] - m[0, 1] * m[1, 0] },
            };
        }
    }
}
