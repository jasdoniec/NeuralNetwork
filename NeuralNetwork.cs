using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using NeuralNetwork.LinearAlgebra;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Globalization;

namespace NeuralNetwork
{
    public class NeuralNetwork
    {
        private int trainingTimes = 0;

        private Random random = new Random();

        private NeuralLayer[] layers = new NeuralLayer[3];

        public NeuralNetwork()
        {
            if (File.Exists("save.json"))
            {
                readFile();
            }
            else
            {
                randomVals();
            }
        }

        public void save()
        {
            if (layers[2] == null)
                return;
            
            Vector saveVector = layers[0].weights.toVector();
            saveVector *= layers[0].bias;
            saveVector *= layers[1].weights.toVector();
            saveVector *= layers[1].bias;
            saveVector *= layers[2].weights.toVector();
            saveVector *= layers[2].bias;

            App.save(saveVector);
        }

        private void readFile()
        {
            string jsonContent = File.ReadAllText("save.json");
            List<double> values = JsonSerializer.Deserialize<List<double>>(jsonContent);
            int currentIndex = 0;
            double[][] mat1 = new double[16][];
            for (int i = 0; i < mat1.Length; i++)
            {
                mat1[i] = values.GetRange(currentIndex, 784).ToArray();
                currentIndex += 784;
            }
            double[] vec1 = values.GetRange(currentIndex, 16).ToArray();
            currentIndex += 16;

            layers[0] = new NeuralLayer(new Vector(vec1), new Matrix(mat1));

            mat1 = new double[16][];

            for (int i = 0; i < mat1.Length; i++)
            {
                mat1[i] = values.GetRange(currentIndex, 16).ToArray();
                currentIndex += 16;
            }
            vec1 = values.GetRange(currentIndex, 16).ToArray();
            currentIndex += 16;

            layers[1] = new NeuralLayer(new Vector(vec1), new Matrix(mat1));

            mat1 = new double[10][];

            for (int i = 0; i < mat1.Length; i++)
            {
                mat1[i] = values.GetRange(currentIndex, 16).ToArray();
                currentIndex += 16;
            }

            vec1 = values.GetRange(currentIndex, 10).ToArray();
            currentIndex += 10;

            layers[2] = new NeuralLayer(new Vector(vec1), new Matrix(mat1));
        }

        private void randomVals()
        {
            double[][] mat1 = new double[16][];
            for (int i = 0; i < mat1.Length; i++)
            {
                mat1[i] = new double[784];
                for (int j = 0; j < 784; j++)
                {
                    mat1[i][j] = random.NextDouble() * 2 - 1;
                    mat1[i][j] *= Math.Sqrt(1.0/784);
                }
            }

            layers[0] = new NeuralLayer(new Vector(16), new Matrix(mat1));

            mat1 = new double[16][];

            for (int i = 0; i < mat1.Length; i++)
            {
                mat1[i] = new double[16];
                for (int j = 0; j < 16; j++)
                {
                    mat1[i][j] = random.NextDouble() * 2 - 1;
                    mat1[i][j] *= Math.Sqrt(1.0 / 16);
                }
            }

            layers[1] = new NeuralLayer(new Vector(16), new Matrix(mat1));

            mat1 = new double[10][];

            for (int i = 0; i < mat1.Length; i++)
            {
                mat1[i] = new double[16];
                for (int j = 0; j < 16; j++)
                {
                    mat1[i][j] = random.NextDouble() * 2 - 1;
                    mat1[i][j] *= Math.Sqrt(1.0 / 16);
                }
            }

            layers[2] = new NeuralLayer(new Vector(10), new Matrix(mat1));
        }

        public double[] calculate(double[] dVec)
        {
            Vector input = new Vector(dVec); 
            double[] temp = new double[16];
            int count = 0;
            for (int i = 0; i < 8; i ++)
            {
                temp[count++] = input[i];
            }
            for (int i = 8; i > 0; i--)
            {
                temp[count++] = input[input.size - i];
            }
            Vector numbers = new Vector(temp);
            Vector currOut = layers[0].output(input);
            numbers *= currOut;
            currOut = layers[1].output(currOut);
            numbers *= currOut;
            currOut = layers[2].output(currOut);
            numbers *= currOut;

            return numbers.toArray();
        }

        public double[] calculate(Vector input)
        {
            Vector currOut = layers[0].output(input);
            currOut = layers[1].output(currOut);
            currOut = layers[2].output(currOut);
            return currOut.toArray();
        }

        public void train(TrainingPoint point)
        {
            double[] output = calculate(new Vector(point._image));

            // ---- OUTPUT LAYER DELTA ----
            for (int i = 0; i < 10; i++)
            {
                layers[2].outputGradient[i] = layers[2].activations[i]-point.expOutput[i]; // delta
            }

            // ---- BACKPROP THROUGH LAYERS ----
            for (int i = 2; i >= 0; i--)
            {
                NeuralLayer currLayer = layers[i];

                double[] prevActivation;
                if (i != 0)
                    prevActivation = layers[i - 1].activations.toArray();
                else
                    prevActivation = point._image;

                // ---- HIDDEN LAYER DELTA ----
                if (i != 2)
                {
                    NeuralLayer nextLayer = layers[i + 1];

                    for (int j = 0; j < currLayer.activations.size; j++)
                    {
                        double sum = 0;

                        for (int k = 0; k < nextLayer.weights.height; k++)
                        {
                            sum += nextLayer.weights[k][j] * nextLayer.outputGradient[k];
                        }

                        double a = currLayer.activations[j];
                        currLayer.outputGradient[j] = sum * a * (1 - a); // delta
                    }
                }

                // ---- GRADIENTS ----
                for (int j = 0; j < currLayer.weights.height; j++)
                {
                    for (int k = 0; k < currLayer.weights.width; k++)
                    {
                        currLayer.weightsGradient[j][k] +=
                            currLayer.outputGradient[j] * prevActivation[k];
                    }
                }

                for (int j = 0; j < currLayer.bias.size; j++)
                {
                    currLayer.biasGradient[j] += currLayer.outputGradient[j];
                }
            }

            // Reset delta vectors
            foreach (NeuralLayer layer in layers)
                layer.outputGradient = new Vector(layer.bias.size);

            trainingTimes++;
        }

        public Vector getOutput()
        {
            return new Vector(layers[2].activations);
        }

        public void endTraining()
        {
            if (trainingTimes ==0)
            {
                foreach (NeuralLayer layer in layers)
                {
                    layer.resetGradients();
                }
                trainingTimes = 0;
                return;
            }
            double learningRate = 0.1;
            foreach (NeuralLayer layer in layers)
            {
                for (int j = 0; j < layer.weights.height; j++)
                {
                    for (int k = 0; k < layer.weights.width; k++)
                    {
                        layer.weights[j][k] -= learningRate*layer.weightsGradient[j][k] / trainingTimes;
                    }
                }
                for (int i = 0; i < layer.biasGradient.size; i++)
                {
                    layer.bias[i] -= learningRate*layer.biasGradient[i] / trainingTimes;
                }
                layer.resetGradients();
            }
            trainingTimes = 0;
        }
    }
}
