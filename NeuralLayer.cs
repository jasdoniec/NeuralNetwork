using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Hosting;
using System.Text;
using System.Threading.Tasks;
using NeuralNetwork.LinearAlgebra;

namespace NeuralNetwork
{
    public class NeuralLayer
    {
        //public Vector input;
        public Vector bias;
        public Matrix weights;
        public Vector activations;

        public Vector biasGradient;
        public Matrix weightsGradient;
        public Vector outputGradient;

        public NeuralLayer (Vector bias, Matrix weights)
        {
            this.bias = bias;
            this.weights = weights;

            biasGradient = new Vector(bias.size);
            outputGradient = new Vector(biasGradient.size);
            weightsGradient = new Matrix(weights.width, weights.height);
        }

        public Vector output(Vector input)
        {
            Vector output = weights * input;
            output += bias;

            if(output.size != 10)
                output.sigmoid();
            else
                output.softmax();
            activations = new Vector(output);
            return output;
        }

        public void resetGradients()
        {
            biasGradient = new Vector(bias.size);
            outputGradient = new Vector(biasGradient.size);
            weightsGradient = new Matrix(weights.width, weights.height);
        }
    }
}
