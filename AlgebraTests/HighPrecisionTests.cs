using Algebra;
using DoubleDouble;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AlgebraTests {
    [TestClass]
    public class HighPrecisionTests {
        [TestMethod]
        [DataRow("op_Addition")]
        [DataRow("op_Subtraction")]
        [DataRow("op_Multiply")]
        [DataRow("op_Division")]
        public void MixedScalarOverloadsHaveExactParameterTypes(string operation) {
            foreach (Type type in new[] { typeof(VectorHP), typeof(MatrixHP) }) {
                foreach (Type scalar in new[] { typeof(ddouble), typeof(double) }) {
                    Assert.AreEqual(type, type.GetMethod(operation, [type, scalar])?.ReturnType);
                    Assert.AreEqual(type, type.GetMethod(operation, [scalar, type])?.ReturnType);
                }
            }
        }

        [TestMethod]
        [DataRow(1.1d)]
        [DataRow(-3.75d)]
        public void DoubleScalarArithmeticPreservesLowBitsInBothOperandOrders(double scalar) {
            qdouble delta = qdouble.Ldexp(qdouble.One, -160);
            qdouble high = scalar + delta;
            VectorHP vector = (high, -high);
            MatrixHP matrix = new qdouble[,] { { high, -high } };

            VectorHP sum = (high + scalar, -delta);
            VectorHP difference = (delta, -high - scalar);
            VectorHP product = (high * scalar, -high * scalar);
            VectorHP quotient = (high / scalar, -high / scalar);
            VectorHP scalarQuotient = (scalar / high, scalar / -high);

            Assert.AreEqual(sum, vector + scalar);
            Assert.AreEqual(sum, scalar + vector);
            Assert.AreEqual(difference, vector - scalar);
            Assert.AreEqual(-difference, scalar - vector);
            Assert.AreEqual(product, vector * scalar);
            Assert.AreEqual(product, scalar * vector);
            Assert.AreEqual(quotient, vector / scalar);
            Assert.AreEqual(scalarQuotient, scalar / vector);

            Assert.AreEqual(sum, (matrix + scalar)[0, ..]);
            Assert.AreEqual(sum, (scalar + matrix)[0, ..]);
            Assert.AreEqual(difference, (matrix - scalar)[0, ..]);
            Assert.AreEqual(-difference, (scalar - matrix)[0, ..]);
            Assert.AreEqual(product, (matrix * scalar)[0, ..]);
            Assert.AreEqual(product, (scalar * matrix)[0, ..]);
            Assert.AreEqual(quotient, (matrix / scalar)[0, ..]);
            Assert.AreEqual(scalarQuotient, (scalar / matrix)[0, ..]);
        }

        [TestMethod]
        public void DoubleScalarDivisionHandlesSubnormalOperands() {
            double small = double.ScaleB(1d, -1050);
            VectorHP vector = (small, 2d * small);
            MatrixHP matrix = new qdouble[,] { { small, 2d * small } };

            Assert.AreEqual((VectorHP)(1, 2), vector / small);
            Assert.AreEqual((VectorHP)(1, 0.5d), small / vector);
            Assert.AreEqual((VectorHP)(1, 2), (matrix / small)[0, ..]);
            Assert.AreEqual((VectorHP)(1, 0.5d), (small / matrix)[0, ..]);
        }

        [TestMethod]
        public void IntegerScalarArithmeticPreservesAllSixtyFourBits() {
            const long signed = long.MinValue + 1;
            const ulong unsigned = ulong.MaxValue;
            ddouble exactSigned = signed, exactUnsigned = unsigned;
            VectorHP vector = (2, -4);
            MatrixHP matrix = new qdouble[,] { { 2, -4 } };

            Assert.AreEqual(vector + exactSigned, vector + signed);
            Assert.AreEqual(exactSigned - vector, signed - vector);
            Assert.AreEqual(vector * exactSigned, vector * signed);
            Assert.AreEqual(exactSigned / vector, signed / vector);
            Assert.AreEqual(exactUnsigned + vector, unsigned + vector);
            Assert.AreEqual(vector - exactUnsigned, vector - unsigned);
            Assert.AreEqual(exactUnsigned * vector, unsigned * vector);
            Assert.AreEqual(vector / exactUnsigned, vector / unsigned);

            Assert.AreEqual(exactSigned + matrix, signed + matrix);
            Assert.AreEqual(matrix - exactSigned, matrix - signed);
            Assert.AreEqual(exactSigned * matrix, signed * matrix);
            Assert.AreEqual(matrix / exactSigned, matrix / signed);
            Assert.AreEqual(matrix + exactUnsigned, matrix + unsigned);
            Assert.AreEqual(exactUnsigned - matrix, unsigned - matrix);
            Assert.AreEqual(matrix * exactUnsigned, matrix * unsigned);
            Assert.AreEqual(exactUnsigned / matrix, unsigned / matrix);
        }

        [TestMethod]
        public void ZeroAndUnsetElements() {
            qdouble[,] elements = new qdouble[2, 2];
            elements[1, 1] = qdouble.One;
            MatrixHP matrix = elements;
            Assert.IsNull(elements[0, 1]);
            Assert.AreEqual(qdouble.Zero, matrix[0, 1]);
            Assert.IsTrue(MatrixHP.IsZero(MatrixHP.Zero(2)));
            Assert.IsTrue(VectorHP.IsZero(VectorHP.Zero(2)));
            Assert.IsTrue(MatrixHP.IsIdentity(MatrixHP.FromDiagonals([1, 1])));

            VectorHP vector = new qdouble[] { qdouble.One, null };
            vector.X = null;
            Assert.IsTrue(VectorHP.IsZero(vector));
            Assert.IsTrue(qdouble.IsNaN(VectorHP.Zero(0).Mean));
        }
    }
}
