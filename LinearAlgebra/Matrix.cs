using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.Remoting.Messaging;

namespace NeuralNetwork.LinearAlgebra
{
    public class Matrix
    {
        private double[][] values;

        public int width { get; } 
        public int height { get; }

        public Matrix(double[][] matrix)
        {
            values = matrix;
            width = matrix[0].Length;
            height = matrix.Length;
        }

        public Matrix(int width, int height)
        {
            this.width = width;
            this.height = height;
            values = new double[height][];
            for (int i = 0; i < height; i++)
            {
                values[i] = new double[width];
            }
        }

        public double[][] matrix
        {
            get { return values; }
        }

        public double[] this[int index]
        {
            get { return values[index]; }
        }

        public Vector toVector()
        {
            double[] doubles = new double[width * height];
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    double value = values[i][j];
                    doubles[i*width + j] = value;
                }
            }
            return new Vector(doubles);
        }

        public static Vector operator *(Matrix matrix, Vector vector)
        {
            if (matrix.width != vector.size)
            {
                throw new ArgumentException("Dimensionality Constraint");
            }

            double[] newVec = new double[matrix.height];

            int count = 0;
            foreach (double[] vals in matrix.matrix)
            {
                double newNum = 0;

                for (int i = 0; i < vector.size; i++)
                {
                    newNum += vals[i] * vector[i];
                }

                newVec[count] = newNum;
                count++;
            }

            return new Vector(newVec);
        }

        public static bool operator ==(Matrix matrix1, Matrix matrix2)
        {
            if (matrix1.height ==  matrix2.height && matrix1.width == matrix2.width)
                return true;
            return false;
        }

        public static bool operator !=(Matrix matrix1, Matrix matrix2)
        {
            if(matrix1 == matrix2) 
                return false;
            return true;
        }

        public static Matrix operator +(Matrix matrix1, Matrix matrix2)
        {
            if (matrix1 != matrix2)
            {
                throw new ArgumentException("Dimensionality constraint, not the same size");
            }
            double[][] output = new double[matrix1.height][];
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = new double[matrix1.width];
                for (int j = 0; j < output[i].Length; j++)
                {
                    output[i][j] = matrix1[i][j] + matrix2[i][j];
                }
            }

            return new Matrix(output);
        }
        
    }
}
