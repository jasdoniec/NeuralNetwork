using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeuralNetwork
{
    internal class NodesVis : Panel
    {
        private SizeF size;

        private float row1Pos;
        private float row2Pos;
        private float row3Pos;
        private float outputPos;

        private float row1Pad;
        private float row2Pad;
        private float outPad;

        private float row1Dist;
        private float row2Dist;
        private float outDist;

        private float fontSize = 30;
        private float stringPos;

        public double[] colors = new double[58];

        private int buffer = 60;

        private bool res;

        public NodesVis()
        {
            this.DoubleBuffered = true;
        }

        public void drawVis(TrainingPoint point)
        {
            for (int i = 0; i < 10; i ++)
            {
                colors[48 + i] = (float)point.expOutput[i];
            }
            Invalidate();
        }

        public void reset()
        {
            for (int i = 0; i < colors.Length ; i++)
            {
                colors[i] = 0;
            }
            this.Invalidate();
        }

        public void resize()
        {
            res = true;
            size = new SizeF(this.Height / 25f, this.Height / 25f);

            row1Pos = size.Width * 2;
            row2Pos = size.Width * 8f;
            row3Pos = size.Width * 14f;
            outputPos = size.Width * 20;
            stringPos = size.Width * 26;

            row1Pad = this.Height / 20.0f;
            row2Pad = this.Height / 10.0f;
            outPad = this.Height / 5.0f;

            row1Dist = (this.Height - buffer - 2 * row1Pad - size.Width * 17) / 16 + size.Width;
            row2Dist = (this.Height - buffer - 2 * row2Pad - size.Width * 16) / 15 + size.Width;
            outDist = (this.Height - buffer - 2 * outPad - size.Width * 10) / 9 + size.Width;
            this.Refresh();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            RectangleF rect = new RectangleF(new PointF(row1Pos, row1Pad), size);

            using (Pen pen = new Pen(Color.White))
            {
                int count = 0;
                for (int i = 0; i < 8; i++)
                {

                    int value = (int)(225 * colors[count++]);
                    using (Brush brush = new SolidBrush(Color.FromArgb(value, value, value)))
                        g.FillEllipse(brush, rect);
                    g.DrawEllipse(pen, rect);
                    rect.Offset(0, row1Dist);
                }
                rect.Offset(0, rect.Width + row1Dist);
                for (int i = 0; i < 8; i++)
                {

                    int value = (int)(225 * colors[count++]);
                    using (Brush brush = new SolidBrush(Color.FromArgb(value, value, value)))
                        g.FillEllipse(brush, rect);
                    g.DrawEllipse(pen, rect);
                    rect.Offset(0, row1Dist);
                }
                rect = new RectangleF(new PointF(row2Pos, row2Pad), size);
                for (int i = 0; i < 16; i++)
                {

                    int value = (int)(225 * colors[count++]);
                    using (Brush brush = new SolidBrush(Color.FromArgb(value, value, value)))
                        g.FillEllipse(brush, rect);
                    g.DrawEllipse(pen, rect);
                    rect.Offset(0, row2Dist);
                }
                rect = new RectangleF(new PointF(row3Pos, row2Pad), size);
                for (int i = 0; i < 16; i++)
                {
                    int value = (int)(225 * colors[count++]);
                    using (Brush brush = new SolidBrush(Color.FromArgb(value, value, value)))
                        g.FillEllipse(brush, rect);
                    g.DrawEllipse(pen, rect);
                    rect.Offset(0, row2Dist);
                }
                rect = new RectangleF(new PointF(outputPos, outPad), size);
                for (int i = 0; i < 10; i++)
                {
                    int value = (int)(225 * colors[count++]);
                    using (Brush brush = new SolidBrush(Color.FromArgb(value, value, value)))
                        g.FillEllipse(brush, rect);
                    g.DrawEllipse(pen, rect);
                    rect.Offset(0, outDist);
                }
            }

            if (!res)
                return;

            PointF curr = new PointF(row1Pos + size.Width, row1Pad + size.Width/2);

            PointF next = new PointF(row2Pos, row2Pad + size.Width / 2);

            using (Pen pen = new Pen(Color.White))
            {
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 16; j++)
                    {
                        g.DrawLine(pen,curr, next);
                        next.Y += row2Dist;
                    }
                    next = new PointF(row2Pos, row2Pad + size.Width / 2);
                    curr.Y += row1Dist;
                }
                curr.Y += size.Width + row1Dist;
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 16; j++)
                    {
                        g.DrawLine(pen, curr, next);
                        next.Y += row2Dist;
                    }
                    next = new PointF(row2Pos, row2Pad + size.Width / 2);
                    curr.Y += row1Dist;
                }

                curr = new PointF(row2Pos + size.Width, row2Pad + size.Width / 2);
                next = new PointF(row3Pos, row2Pad + size.Width/2);
                for (int i = 0; i < 16; i++)
                {
                    for (int j = 0; j < 16; j++)
                    {
                        g.DrawLine(pen, curr, next);
                        next.Y += row2Dist;
                    }
                    next = new PointF(row3Pos, row2Pad + size.Width / 2);
                    curr.Y += row2Dist;
                }

                curr = new PointF(row3Pos + size.Width, row2Pad + size.Width / 2);
                next = new PointF(outputPos, outPad + size.Width/2);

                for (int i = 0; i < 16; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        g.DrawLine(pen, curr, next);
                        next.Y += outDist;
                    }
                    next = new PointF(outputPos, outPad + size.Width / 2);
                    curr.Y += row2Dist;
                }
            }

        }

    }
}
