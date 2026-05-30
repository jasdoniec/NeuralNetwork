using NeuralNetwork.LinearAlgebra;
using System;
using System.Text.Json;
using System.IO;
using System.Diagnostics;
//using System.Windows.Forms;

namespace NeuralNetwork
{
    internal class App
    {
        
        private static Random rnd = new Random();

        public static List<List<TrainingPoint>> trainingData = new List<List<TrainingPoint>>();

        public static List<TrainingPoint> trainingPoints = new List<TrainingPoint>();

        [STAThread]
        static void Main()
        {
            //readData();

            //File.Delete("save.json");

            readData();

            resetData();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Window());
        }

        public static void save(Vector vals)
        {
            string json = JsonSerializer.Serialize(vals.toArray());

            File.WriteAllText("save.json", json);
        }

        static void readData()
        {
            string imagesLoc = "C:\\Users\\jasdo\\OneDrive\\Pulpit\\C#Projects\\NeuralNetwork\\Training\\train-images.idx3-ubyte";
            string labelsLoc = "C:\\Users\\jasdo\\OneDrive\\Pulpit\\C#Projects\\NeuralNetwork\\Training\\train-labels.idx1-ubyte";

            using (BinaryReader imageReader = new BinaryReader(new FileStream(imagesLoc, FileMode.Open)))
            {
                using (BinaryReader labelReader = new BinaryReader(new FileStream(labelsLoc, FileMode.Open)))
                {
                    int magic1 = ReadBigInt32(imageReader);
                    int numImages = ReadBigInt32(imageReader);
                    int numRows = ReadBigInt32(imageReader);
                    int numCols = ReadBigInt32(imageReader);

                    int magic2 = ReadBigInt32(labelReader);
                    int numLabels = ReadBigInt32(labelReader);

                    double[] pixels;

                    for (int i = 0; i < numImages; i++)
                    {
                        pixels = new double[numRows * numCols];
                        double[] doubles = new double[10];

                        for (int j = 0; j < pixels.Length; j++)
                        {
                            byte b = imageReader.ReadByte();
                            pixels[j] = b/255.0d;
                        }

                        doubles[labelReader.ReadByte()] = 1;

                        trainingPoints.Add(new TrainingPoint(pixels, doubles));
                    }
                }
                
            }
        }

        static int ReadBigInt32(BinaryReader br)
        {
            var bytes = br.ReadBytes(sizeof(Int32));
            if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }

        public static void resetData()
        {

            trainingData.Clear();

            List<int> ind = new List<int>();
            for (int i = 0; i < trainingPoints.Count; i++)
            {
                ind.Add(i);
            }

            for(int i = 0; i < 1875; i++)
            {
                trainingData.Add(new List<TrainingPoint>());
                for (int j = 0; j < 32; j++)
                {
                    int index = (int)(rnd.NextDouble() * ind.Count);
                    trainingData[i].Add(trainingPoints[index]);
                    ind.Remove(index);
                }
            }
        }
    }
}
