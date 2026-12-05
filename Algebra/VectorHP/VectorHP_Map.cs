using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
    public partial class VectorHP {
        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator VectorHP((Func<qdouble, qdouble> func, VectorHP arg) sel) {
            return Func(sel.func, sel.arg);
        }

        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator VectorHP((Func<qdouble, qdouble, qdouble> func, (VectorHP vector1, VectorHP vector2) args) sel) {
            return Func(sel.func, sel.args.vector1, sel.args.vector2);
        }

        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator VectorHP((Func<qdouble, qdouble, qdouble, qdouble> func, (VectorHP vector1, VectorHP vector2, VectorHP vector3) args) sel) {
            return Func(sel.func, sel.args.vector1, sel.args.vector2, sel.args.vector3);
        }

        /// <summary>Converts the result of applying the supplied function to this type.</summary>
        public static implicit operator VectorHP((Func<qdouble, qdouble, qdouble, qdouble, qdouble> func, (VectorHP vector1, VectorHP vector2, VectorHP vector3, VectorHP vector4) args) sel) {
            return Func(sel.func, sel.args.vector1, sel.args.vector2, sel.args.vector3, sel.args.vector4);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static VectorHP Func(Func<qdouble, qdouble> f, VectorHP vector) {
            qdouble[] x = vector.v, v = new qdouble[vector.Dim];

            for (int i = 0; i < v.Length; i++) {
                v[i] = f(x[i]);
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static VectorHP Func(Func<qdouble, qdouble, qdouble> f, VectorHP vector1, VectorHP vector2) {
            if (vector1.Dim != vector2.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)}");
            }

            qdouble[] x = vector1.v, y = vector2.v, v = new qdouble[vector1.Dim];

            for (int i = 0; i < v.Length; i++) {
                v[i] = f(x[i], y[i]);
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static VectorHP Func(Func<qdouble, qdouble, qdouble, qdouble> f, VectorHP vector1, VectorHP vector2, VectorHP vector3) {
            if (vector1.Dim != vector2.Dim || vector1.Dim != vector3.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)},{nameof(vector3)}");
            }

            qdouble[] x = vector1.v, y = vector2.v, z = vector3.v, v = new qdouble[vector1.Dim];

            for (int i = 0; i < v.Length; i++) {
                v[i] = f(x[i], y[i], z[i]);
            }

            return new VectorHP(v, cloning: false);
        }

        /// <summary>Applies the supplied function element by element.</summary>
        public static VectorHP Func(Func<qdouble, qdouble, qdouble, qdouble, qdouble> f, VectorHP vector1, VectorHP vector2, VectorHP vector3, VectorHP vector4) {
            if (vector1.Dim != vector2.Dim || vector1.Dim != vector3.Dim || vector1.Dim != vector4.Dim) {
                throw new ArgumentException("mismatch size", $"{nameof(vector1)},{nameof(vector2)},{nameof(vector3)},{nameof(vector4)}");
            }

            qdouble[] x = vector1.v, y = vector2.v, z = vector3.v, w = vector4.v, v = new qdouble[vector1.Dim];

            for (int i = 0; i < v.Length; i++) {
                v[i] = f(x[i], y[i], z[i], w[i]);
            }

            return new VectorHP(v, cloning: false);
        }
    }
}
