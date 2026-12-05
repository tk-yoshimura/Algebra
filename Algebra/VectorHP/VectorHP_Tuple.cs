using DoubleDouble;
using System;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
    public partial class VectorHP {
        public static implicit operator VectorHP((qdouble x, qdouble y) v) {
            return new VectorHP([v.x, v.y], cloning: false);
        }

        public void Deconstruct(out qdouble x, out qdouble y) {
            if (Dim != 2) {
                throw new InvalidOperationException($"vector dim={Dim}");
            }

            (x, y) = (v[0], v[1]);
        }

        public static implicit operator VectorHP((qdouble x, qdouble y, qdouble z) v) {
            return new VectorHP([v.x, v.y, v.z], cloning: false);
        }

        public void Deconstruct(out qdouble x, out qdouble y, out qdouble z) {
            if (Dim != 3) {
                throw new InvalidOperationException($"vector dim={Dim}");
            }

            (x, y, z) = (v[0], v[1], v[2]);
        }

        public static implicit operator VectorHP((qdouble x, qdouble y, qdouble z, qdouble w) v) {
            return new VectorHP([v.x, v.y, v.z, v.w], cloning: false);
        }

        public void Deconstruct(out qdouble x, out qdouble y, out qdouble z, out qdouble w) {
            if (Dim != 4) {
                throw new InvalidOperationException($"vector dim={Dim}");
            }

            (x, y, z, w) = (v[0], v[1], v[2], v[3]);
        }

        public static implicit operator VectorHP((qdouble e0, qdouble e1, qdouble e2, qdouble e3, qdouble e4) v) {
            return new VectorHP([v.e0, v.e1, v.e2, v.e3, v.e4], cloning: false);
        }

        public void Deconstruct(out qdouble e0, out qdouble e1, out qdouble e2, out qdouble e3, out qdouble e4) {
            if (Dim != 5) {
                throw new InvalidOperationException($"vector dim={Dim}");
            }

            (e0, e1, e2, e3, e4) = (v[0], v[1], v[2], v[3], v[4]);
        }

        public static implicit operator VectorHP((qdouble e0, qdouble e1, qdouble e2, qdouble e3, qdouble e4, qdouble e5) v) {
            return new VectorHP([v.e0, v.e1, v.e2, v.e3, v.e4, v.e5], cloning: false);
        }

        public void Deconstruct(out qdouble e0, out qdouble e1, out qdouble e2, out qdouble e3, out qdouble e4, out qdouble e5) {
            if (Dim != 6) {
                throw new InvalidOperationException($"vector dim={Dim}");
            }

            (e0, e1, e2, e3, e4, e5) = (v[0], v[1], v[2], v[3], v[4], v[5]);
        }

        public static implicit operator VectorHP((qdouble e0, qdouble e1, qdouble e2, qdouble e3, qdouble e4, qdouble e5, qdouble e6) v) {
            return new VectorHP([v.e0, v.e1, v.e2, v.e3, v.e4, v.e5, v.e6], cloning: false);
        }

        public void Deconstruct(out qdouble e0, out qdouble e1, out qdouble e2, out qdouble e3, out qdouble e4, out qdouble e5, out qdouble e6) {
            if (Dim != 7) {
                throw new InvalidOperationException($"vector dim={Dim}");
            }

            (e0, e1, e2, e3, e4, e5, e6) = (v[0], v[1], v[2], v[3], v[4], v[5], v[6]);
        }

        public static implicit operator VectorHP((qdouble e0, qdouble e1, qdouble e2, qdouble e3, qdouble e4, qdouble e5, qdouble e6, qdouble e7) v) {
            return new VectorHP([v.e0, v.e1, v.e2, v.e3, v.e4, v.e5, v.e6, v.e7], cloning: false);
        }

        public void Deconstruct(out qdouble e0, out qdouble e1, out qdouble e2, out qdouble e3, out qdouble e4, out qdouble e5, out qdouble e6, out qdouble e7) {
            if (Dim != 8) {
                throw new InvalidOperationException($"vector dim={Dim}");
            }

            (e0, e1, e2, e3, e4, e5, e6, e7) = (v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7]);
        }
    }
}
