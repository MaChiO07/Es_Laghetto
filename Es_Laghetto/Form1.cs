namespace Es_Laghetto
{
    public partial class Form1 : Form
    {

        public void FloodFill(int x, int y, Color targetColor, Color fillColor)
        {
            Stack<Point> pixels = new Stack<Point>();
            pixels.Push(new Point(x, y));

            while (pixels.Count > 0)
            {
                Point p = pixels.Pop();

                if (p.X < 0 || p.X >= canvas.Width || p.Y < 0 || p.Y >= canvas.Height)
                    continue;

                if (canvas.GetPixel(p.X, p.Y) == targetColor)
                {
                    canvas.SetPixel(p.X, p.Y, fillColor);

                    pixels.Push(new Point(p.X + 1, p.Y));
                    pixels.Push(new Point(p.X - 1, p.Y));
                    pixels.Push(new Point(p.X, p.Y + 1));
                    pixels.Push(new Point(p.X, p.Y - 1));
                }
            }
        }

        Bitmap canvas;
        bool drawingMode = true;
        public Form1()
        {
            InitializeComponent();
            canvas = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            pictureBox1.Image = canvas;
        }

        Point lastPoint;
        bool isDrawing = false;
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (drawingMode)
            {
                isDrawing = true;
                lastPoint = e.Location;
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing && drawingMode)
            {
                using (Graphics g = Graphics.FromImage(canvas))
                {
                    g.DrawLine(Pens.Black, lastPoint, e.Location);
                }
                lastPoint = e.Location;
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
        }

        private void BtnModalitaRiempi_Click(object sender, EventArgs e)
        {
            drawingMode = !drawingMode;

            if (drawingMode)
                BtnModalitaRiempi.Text = "Modalità Riempimento";
            else
                BtnModalitaRiempi.Text = "Modalità Disegno";
        }


        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!drawingMode)
            {
                Color targetColor = canvas.GetPixel(e.X, e.Y);
                Color fillColor = Color.LightBlue;

                if (targetColor.ToArgb() != fillColor.ToArgb())
                {
                    FloodFill(e.X, e.Y, targetColor, fillColor);
                    pictureBox1.Invalidate();
                }
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            canvas = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            pictureBox1.Image = canvas;
            pictureBox1.Invalidate();
        }
    }
}
