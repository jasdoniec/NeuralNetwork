using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using NeuralNetwork.LinearAlgebra;

namespace NeuralNetwork
{
    public class DrawingPanel : Panel
    {
        private float perDistance = .6f;

        public bool isDrawing = false;

        public bool training = false;

        double[][] panel = new double[28][];

        private SizeF size;

        Window _parent;

        public DrawingPanel(Window parent)
        {
            _parent = parent;

            for (int i = 0; i < 28; i++)
            {
                panel[i] = new double[28];
            }

            this.MouseMove += new MouseEventHandler(Window_OnMouseMove);

            this.MouseDown += new MouseEventHandler(Window_OnMouseDown);

            this.MouseUp += new MouseEventHandler(Window_OnMouseUp);

            this.DoubleBuffered = true;
        }

        private void Window_OnMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !training)
            {
                isDrawing = true;
            }
        }

        private void Window_OnMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = false;
            }
        }

        private void Window_OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing)
                return;

            int distance = (int)(this.Width * perDistance);

            int start = 0;
            int end = 28;

            for (int i = 0; i <  panel.Length; i++)
            {
                if (size.Height * i < e.Y - distance)
                    continue;
                if (size.Height * i > e.Y + distance)
                    break;
                for (int j = start; j < end; j++)
                {
                    if (size.Width * j < e.X - distance)
                        start = j+1;
                    if (size.Width * j > e.X + distance)
                        end = j;

                    double dist = getDistance(i,j, e.Location);

                    if (dist > distance)
                        continue;

                    if (dist < distance * .5f)
                    {
                        panel[i][j] = 1;
                        continue;
                    }

                    double value = 1 / (Math.Exp(-0.01f * (dist - .5f * distance)) + 1);

                    if (value > panel[i][j])
                        panel[i][j] = value;

                }
            }

            _parent.showData(panel);

            this.Invalidate();
        }

        public void drawImage(TrainingPoint point)
        {
            for (int i = 0; i < panel.Length;i++)
            {
                
                for(int j = 0; j < panel[0].Length; j++)
                {
                    panel[i][j] = point._image[i*panel.Length+j];
                }
            }
            this.Invalidate();
        }

        public void clear()
        {
            for (int i = 0; i < panel.Length;i++)
                for (int j = 0; j < panel[0].Length; j++)
                {
                    panel[i][j] = 0;
                }
        }

        private double getDistance(int i, int j, Point e)
        {
            return (size.Width * j - e.X) * (size.Width * j - e.X) + (size.Height * i - e.Y) * (size.Height * i - e.Y);
        }

        public void resize()
        {
            size.Width = this.Width / 28.0f;
            size.Height = this.Height / 28.0f;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            for (int i = 0; i < 28; i++)
            {
                for (int j = 0; j < 28; j++)
                {
                    int value = (int)(panel[i][j] * 255);
                    //int value = 0;
                    using (Brush brush = new SolidBrush(Color.FromArgb(value, value, value)))
                    {
                        g.FillRectangle(brush,new RectangleF(new PointF(size.Width * j, size.Height * i), size));
                    }
                }
            }
            using (Pen pen = new Pen(Color.White, 2f))
            {

                g.DrawRectangle(pen, new Rectangle(new Point(0, 0), this.Size));
            }
        }
    }
}
