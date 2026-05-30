using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using NeuralNetwork;
using NeuralNetwork.LinearAlgebra;

namespace NeuralNetwork
{
    public partial class Window : Form
    {

        private float aspectRatio = 2;

        NodesVis visPanel = new NodesVis();

        private DrawingPanel drawingPanel;

        NeuralNetwork network;

        private Button trainButton;

        private Button resetButton;

        private bool training = false;

        public Window()
        {
            this.Name = "NeuralNetwork";
            drawingPanel = new DrawingPanel(this);
            makeButtons();
            network = new NeuralNetwork();
            InitializeComponent();
            this.Resize += new EventHandler(Window_Resize);
            this.FormClosing += new FormClosingEventHandler(Window_Closing);
            this.DoubleBuffered = true;
            ChangeSize();
        }

        private void makeButtons()
        {
            trainButton = new Button();
            trainButton.Text = "Train";
            trainButton.BackColor = Color.White;
            trainButton.Click += new EventHandler(TrainButton_Click);

            resetButton = new Button();
            resetButton.Text = "Reset";
            resetButton.BackColor = Color.White;
            resetButton.Click += new EventHandler(ResetButton_Click);
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            drawingPanel.clear();
            drawingPanel.Invalidate();
            visPanel.reset();
        }

        private void TrainButton_Click(object sender, EventArgs e)
        {
            click();
        }

        private async void click()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => click()));
                return;
            }
            if (training)
            {
                training = false;
                drawingPanel.training = false;
                trainButton.Text = "Train";
                network.endTraining();
                drawingPanel.clear();
            }
            else
            {
                training = true;
                drawingPanel.training = true;
                trainButton.Text = "Stop";
                drawingPanel.isDrawing = false;
                drawingPanel.clear();
                Invalidate();
                await Task.Run(() =>train());
            }
            
        }

        public void showData(double[][] list)
        {
            double[] image = new double[784];
            for (int i = 0; i < list.Length; i++)
            {
                for (int j = 0; j < list[i].Length; j++)
                {
                    image[i * list[i].Length + j] = list[i][j];
                }
            }
            visPanel.colors = network.calculate(image);
            visPanel.Invalidate();
        }

        private void train()
        {
            if (App.trainingData.Count == 0)
                App.resetData();
            for  (int i = 0; i < 10 && training; )
            {
                if (App.trainingData.Count == 0)
                {
                    App.resetData();
                    i++;
                }
                var batch = App.trainingData[0];
                App.trainingData.RemoveAt(0);
                
                foreach( var point in batch)
                {
                    network.train(point);
                }

                network.endTraining();

                network.calculate(App.trainingPoints[0]._image);
                
            }
            if (training)
            {
                click();
            }
        }

        public void Window_Load(object sender, EventArgs e)
        {
            this.Controls.Add(visPanel);
            this.Controls.Add(drawingPanel);
            this.Controls.Add(trainButton);
            this.Controls.Add(resetButton);
            drawingPanel.Invalidate();
            visPanel.Location = new Point(0, 0);
        }

        private void Window_Resize(object sender, EventArgs e)
        {
            ChangeSize();
        }

        public void DrawData()
        {
            int index = new Random().Next(App.trainingPoints.Count);
            drawingPanel.drawImage(App.trainingPoints[index]);
            visPanel.colors = network.calculate(App.trainingPoints[index]._image);
            Invalidate();
            visPanel.Refresh();
        }

        public void DrawData(TrainingPoint point)
        {
            drawingPanel.drawImage(point);
            visPanel.colors = network.calculate(point._image);
        }

        private void ChangeSize()
        {
            this.Resize -= Window_Resize;

            if (this.Width / (double)this.Height >= aspectRatio)
            {
                this.Width = (int)(this.Height * aspectRatio);
            }
            else
            {
                this.Height = (int)(this.Width / aspectRatio);
            }

            visPanel.Size = new Size(this.Width/2, this.Height);

            visPanel.resize();

            drawingPanel.Size = new Size((int)(this.Height * 0.7f), (int)(this.Height * 0.7f));

            drawingPanel.Location = new Point(this.Width/2 + (int)(this.Height * .15f), (int)(this.Height * .12f));

            drawingPanel.resize();

            trainButton.Location = new Point((int)(this.Width * .64f), (int)(this.Height*.83f));
            trainButton.Size = new Size((int)(this.Width * .1f), (int)(this.Height * .08f));

            resetButton.Location = new Point((int)(this.Width * .76f), (int)(this.Height * .83f));
            resetButton.Size = new Size((int)(this.Width * .1f), (int)(this.Height * .08f));

            this.Refresh();

            this.Resize += Window_Resize;
        }

        private void Window_Closing(object sender, FormClosingEventArgs e)
        {
            if (network != null)
                network.save();
            //Close();
        }
        
    }
}
