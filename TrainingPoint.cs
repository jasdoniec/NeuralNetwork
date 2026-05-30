using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetwork
{
    public class TrainingPoint
    {
        public double[] _image;
        public double[] expOutput;

        public TrainingPoint(double[] image, double[] output) 
        {
            _image = image;
            expOutput = output;
        }
    }
}
