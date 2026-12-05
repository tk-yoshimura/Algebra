using DoubleDouble;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
    public partial class VectorHP {
        /// <summary>Creates a mesh grid.</summary>
        public static (VectorHP x, VectorHP y) MeshGrid(VectorHP x, VectorHP y) {
            int n = checked(x.Dim * y.Dim);

            qdouble[] rx = x.v, ry = y.v;
            qdouble[] vx = new qdouble[n], vy = new qdouble[n];

            for (int i = 0, idx = 0; i < y.Dim; i++) {
                for (int j = 0; j < x.Dim; j++, idx++) {
                    vx[idx] = rx[j];
                    vy[idx] = ry[i];
                }
            }

            return (
                new VectorHP(vx, cloning: false),
                new VectorHP(vy, cloning: false)
            );
        }

        /// <summary>Creates a mesh grid.</summary>
        public static (VectorHP x, VectorHP y, VectorHP z) MeshGrid(VectorHP x, VectorHP y, VectorHP z) {
            int n = checked(x.Dim * y.Dim * z.Dim);

            qdouble[] rx = x.v, ry = y.v, rz = z.v;
            qdouble[] vx = new qdouble[n], vy = new qdouble[n], vz = new qdouble[n];

            for (int i = 0, idx = 0; i < z.Dim; i++) {
                for (int j = 0; j < y.Dim; j++) {
                    for (int k = 0; k < x.Dim; k++, idx++) {
                        vx[idx] = rx[k];
                        vy[idx] = ry[j];
                        vz[idx] = rz[i];
                    }
                }
            }

            return (
                new VectorHP(vx, cloning: false),
                new VectorHP(vy, cloning: false),
                new VectorHP(vz, cloning: false)
            );
        }

        /// <summary>Creates a mesh grid.</summary>
        public static (VectorHP x, VectorHP y, VectorHP z, VectorHP w) MeshGrid(VectorHP x, VectorHP y, VectorHP z, VectorHP w) {
            int n = checked(x.Dim * y.Dim * z.Dim * w.Dim);

            qdouble[] rx = x.v, ry = y.v, rz = z.v, rw = w.v;
            qdouble[] vx = new qdouble[n], vy = new qdouble[n], vz = new qdouble[n], vw = new qdouble[n];

            for (int i = 0, idx = 0; i < w.Dim; i++) {
                for (int j = 0; j < z.Dim; j++) {
                    for (int k = 0; k < y.Dim; k++) {
                        for (int m = 0; m < x.Dim; m++, idx++) {
                            vx[idx] = rx[m];
                            vy[idx] = ry[k];
                            vz[idx] = rz[j];
                            vw[idx] = rw[i];
                        }
                    }
                }
            }

            return (
                new VectorHP(vx, cloning: false),
                new VectorHP(vy, cloning: false),
                new VectorHP(vz, cloning: false),
                new VectorHP(vw, cloning: false)
            );
        }
    }
}
