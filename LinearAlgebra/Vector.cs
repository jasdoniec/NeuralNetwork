using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetwork.LinearAlgebra
{
    public class Vector
    {
        public int size;

        private double[] values;

        public double this[int index]
        {
            get
            {
                // Add bounds checking or other logic here
                if (index >= 0 && index < values.Length)
                {
                    return values[index];
                }
                else
                {
                    throw new IndexOutOfRangeException("Index is out of bounds.");
                }
            }
            set
            {
                // Add validation or other logic here
                if (index >= 0 && index < values.Length)
                {
                    values[index] = value;
                }
                else
                {
                    throw new IndexOutOfRangeException("Index is out of bounds.");
                }
            }
        }

        public Vector(double[] vec)
        {
            values = vec;
            size = vec.Length;
        }

        public Vector(int length)
        {
            values = new double[length];
            size = length;
        }

        public Vector(Vector other) : this(other.size)
        {
            for (int i = 0; i < other.size; i++)
            {
                values[i] = other[i];
            }
        }

        public static Vector operator +(Vector a, Vector b)
        {
            if (a.size != b.size)
            {
                throw new ArgumentException("Vectors have to be the same length");
            }
            double[] values = new double[a.size];
            for (int i = 0; i < a.size; i++)
            {
                values[i] = a[i] + b[i];
            }
            return new Vector(values);
        }

        public static Vector operator *(Vector a, Vector b)
        {
            double[] values = new double[a.size + b.size];
            int size = 0;
            while (size < a.size)
            {
                values[size] = a[size];
                size++;
            }
            for (int i = 0; i < b.size; i++)
            {
                values[size+ i] = b[i];
            }

            return new Vector(values);
        }

        public void sigmoid()
        {
            for (int i = 0; i < size; i++)
            {
                this[i] = 1 / (1 + Math.Exp(-this[i]));
            }
        }

        public double Max()
        {
            return values.Max();
        }

        public void softmax()
        {
            double max = this.Max();
            double sum = 0;

            for (int i = 0; i < size; i++)
            {
                this[i] = Math.Exp(this[i] - max);
                sum += this[i];
            }

            for (int i = 0; i < size; i++)
            {
                this[i] = this[i] / sum;
            }
        }

        public double[] toArray()
        {
            return this.values;
        }

        public override string ToString()
        {
            string output = "[";
            for (int i = 0; i < size; i++)
            {
                output += this[i].ToString();
                if (i != size -1) output += ", ";
            }
            output += "]";
            return output;
        }
    }
}
