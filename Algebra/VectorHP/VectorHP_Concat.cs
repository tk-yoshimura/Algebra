using DoubleDouble;
using System;
using System.Collections.Generic;

namespace Algebra {
    /// <summary>Represents a vector.</summary>
    public partial class VectorHP {
        /// <summary>Concatenates the inputs.</summary>
        public static VectorHP Concat(params object[] blocks) {
            List<qdouble> v = [];

            foreach (object obj in blocks) {
                if (obj is VectorHP vector) {
                    v.AddRange(vector.v);
                }
                else if (obj is Vector standardVector) {
                    foreach (ddouble value in standardVector.v) {
                        v.Add(value);
                    }
                }
                else if (obj is qdouble vqd) {
                    v.Add(vqd);
                }
                else if (obj is ddouble vdd) {
                    v.Add(vdd);
                }
                else if (obj is double vd) {
                    v.Add(vd);
                }
                else if (obj is int vi) {
                    v.Add(vi);
                }
                else if (obj is long vl) {
                    v.Add(vl);
                }
                else if (obj is float vf) {
                    v.Add(vf);
                }
                else if (obj is string vs) {
                    v.Add(vs);
                }
                else {
                    throw new ArgumentException($"unsupported type '{obj.GetType().Name}'", nameof(blocks));
                }
            }

            return new VectorHP(v);
        }

        /// <summary>Concatenates the inputs.</summary>
        public static VectorHP Concat(params VectorHP[] blocks) {
            List<qdouble> v = [];

            foreach (VectorHP vector in blocks) {
                v.AddRange(vector.v);
            }

            return new VectorHP(v);
        }
    }
}
